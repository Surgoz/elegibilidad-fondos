namespace Elegibilidad;

/// <summary>Los enlaces que llegan desde una fuente externa solo se muestran si apuntan al sitio de la propia institución.</summary>
internal static class EnlaceOficial
{
    /// <summary>true si <paramref name="url"/> es https y su host es <paramref name="dominio"/> o un subdominio suyo. «evilsercotec.cl» no es «sercotec.cl».</summary>
    public static bool Es(string url, string dominio) =>
        Uri.TryCreate(url, UriKind.Absolute, out var u) && u.Scheme == Uri.UriSchemeHttps
        && (u.Host.Equals(dominio, StringComparison.OrdinalIgnoreCase) || u.Host.EndsWith("." + dominio, StringComparison.OrdinalIgnoreCase));
}
