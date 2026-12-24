namespace Cloudmob.ZitadelConfiguration;

/// <summary>
/// Opcoes de configuracao da integracao com o ZITADEL.
/// </summary>
public sealed class ZitadelOptions
{
    /// <summary>
    /// Nome da secao de configuracao usada para vincular <see cref="ZitadelOptions"/>.
    /// </summary>
    public const string SectionName = "Zitadel";

    /// <summary>
    /// Issuer/Authority do ZITADEL, por exemplo https://zitadel.cloudmob.dev.
    /// O endpoint {Authority}/.well-known/openid-configuration eh usado para baixar as chaves (JWKS).
    /// </summary>
    public string Authority { get; set; } = string.Empty;

    /// <summary>
    /// Audiences aceitos no claim "aud" (project id e/ou client id da aplicacao).
    /// </summary>
    public string[] Audiences { get; set; } = [];

    /// <summary>
    /// Opcional: project id usado para ler tambem o claim
    /// urn:zitadel:iam:org:project:{ProjectId}:roles.
    /// </summary>
    public string? ProjectId { get; set; }

    /// <summary>
    /// Tolerancia de relogio na validacao de exp/nbf.
    /// </summary>
    public int ClockSkewSeconds { get; set; } = 60;

    /// <summary>
    /// Exige HTTPS para buscar o discovery/JWKS. Mantenha true fora de testes locais.
    /// </summary>
    public bool RequireHttpsMetadata { get; set; } = true;

    /// <summary>
    /// Retorna <see cref="Authority"/> normalizada (sem espacos nas pontas e sem barra final).
    /// </summary>
    public string NormalizedAuthority => Authority.Trim().TrimEnd('/');

    /// <summary>
    /// Valida as opcoes e lanca <see cref="InvalidOperationException"/> quando alguma configuracao e invalida.
    /// </summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Authority) ||
            !Uri.TryCreate(NormalizedAuthority, UriKind.Absolute, out var authorityUri))
        {
            throw new InvalidOperationException(
                "Configure Zitadel:Authority com uma URL absoluta valida, por exemplo https://zitadel.cloudmob.dev.");
        }

        if (RequireHttpsMetadata && authorityUri.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException(
                "Zitadel:Authority deve usar HTTPS quando Zitadel:RequireHttpsMetadata estiver true.");
        }

        if (Audiences is null || Audiences.Length == 0 || Audiences.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidOperationException(
                "Configure Zitadel:Audiences com pelo menos um audience valido (project id e/ou client id).");
        }

        if (ClockSkewSeconds < 0)
        {
            throw new InvalidOperationException("Zitadel:ClockSkewSeconds nao pode ser negativo.");
        }
    }
}