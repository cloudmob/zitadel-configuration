# Cloudmob.ZitadelConfiguration

Documentacao completa: https://cloudmob.github.io/zitadel-configuration/

Configuracao e utilitarios de integracao com o [ZITADEL](https://zitadel.com/) para .NET:

- `ZitadelOptions`: opcoes de configuracao (authority, audiences, project id, clock skew, HTTPS) com validacao.
- `ZitadelRoleClaims`: converte o claim de roles do ZITADEL em claims `ClaimTypes.Role`, permitindo usar `RequireRole` e `[Authorize(Roles = "...")]`.

## Instalacao

```bash
dotnet add package Cloudmob.ZitadelConfiguration
```

## Uso

```csharp
builder.Services.Configure<ZitadelOptions>(builder.Configuration.GetSection(ZitadelOptions.SectionName));
```

```json
{
  "Zitadel": {
    "Authority": "https://zitadel.seudominio.com",
    "Audiences": [ "seu-project-id" ],
    "ProjectId": "seu-project-id",
    "ClockSkewSeconds": 60,
    "RequireHttpsMetadata": true
  }
}
```

Preenchendo as roles na identidade apos a validacao do token:

```csharp
ZitadelRoleClaims.PopulateRoles(identity, securityToken, projectId);
```
