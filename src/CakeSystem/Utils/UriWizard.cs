using Org.BouncyCastle.Asn1.Ocsp;

namespace CakeSystem.Application.Utils
{
    public static class UriWizard
    {
        public static string EncodePartOfUri(string path)
        {
            var encodedPath = string.Join("/",
                path.Split('/', StringSplitOptions.RemoveEmptyEntries)
                    .Select(Uri.EscapeDataString));

            return encodedPath;
        }

        public static string CreateUri(HttpRequest request, string path)
            => $"{request.Scheme}://{request.Host}/{path}";
    }
}
