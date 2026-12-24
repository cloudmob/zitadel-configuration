using System.Security.Claims;
using System.Text.Json;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Cloudmob.ZitadelConfiguration;

/// <summary>
/// Converte o claim de roles do ZITADEL (um objeto JSON indexado pelo role key)
/// em claims ClaimTypes.Role para que RequireRole / [Authorize(Roles = "...")] funcionem.
/// </summary>
public static class ZitadelRoleClaims
{
    private const string ProjectRolesClaim = "urn:zitadel:iam:org:project:roles";

    private static string ProjectRolesClaimFor(string projectId) =>
        $"urn:zitadel:iam:org:project:{projectId}:roles";

    /// <summary>
    /// Le o claim de roles do ZITADEL presente no payload do JWT e adiciona cada role
    /// como uma claim <see cref="ClaimTypes.Role"/> na <paramref name="identity"/>.
    /// </summary>
    /// <param name="identity">Identidade que recebera as claims de role.</param>
    /// <param name="securityToken">Token de seguranca validado; ignorado se nao for um <see cref="JsonWebToken"/>.</param>
    /// <param name="projectId">Project id opcional para ler tambem o claim <c>urn:zitadel:iam:org:project:{projectId}:roles</c>.</param>
    public static void PopulateRoles(ClaimsIdentity identity, SecurityToken securityToken, string? projectId = null)
    {
        if (securityToken is not JsonWebToken jwt)
        {
            return;
        }

        string payloadJson;
        try
        {
            payloadJson = Base64UrlEncoder.Decode(jwt.EncodedPayload);
        }
        catch (Exception)
        {
            return;
        }

        using var document = JsonDocument.Parse(payloadJson);

        var claimNames = new List<string> { ProjectRolesClaim };
        if (!string.IsNullOrWhiteSpace(projectId))
        {
            claimNames.Add(ProjectRolesClaimFor(projectId.Trim()));
        }

        var roles = new HashSet<string>(StringComparer.Ordinal);

        foreach (var claimName in claimNames)
        {
            if (!document.RootElement.TryGetProperty(claimName, out var rolesElement) ||
                rolesElement.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            foreach (var role in rolesElement.EnumerateObject().Where(role => !string.IsNullOrWhiteSpace(role.Name)))
            {
                roles.Add(role.Name);
            }
        }

        foreach (var role in roles.Where(role => !identity.HasClaim(ClaimTypes.Role, role)))
        {
            identity.AddClaim(new Claim(ClaimTypes.Role, role));
        }
    }
}