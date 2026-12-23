using System.Security.Cryptography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Web;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace MBDEVpro.Common.Helper
{
    public static class NonceHelper
    {
        public static string Create()
        {
            var byteArray = new byte[20];

            using var rand = RandomNumberGenerator.Create();
            rand.GetBytes(byteArray);
            return Convert.ToBase64String(byteArray);
        }

        public static string GetNonce(this IHtmlHelper helper)
        {

            var session = helper.ViewContext.HttpContext.Session;

            var nonce = session.GetString("ScriptNonce");
            return nonce;
        }
    }
}
