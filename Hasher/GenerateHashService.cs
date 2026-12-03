using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Hasher
{
    public class GenerateHashService
    {
        public string GenerateMD5(string input)
        {
            if (input is null)
                throw new ArgumentNullException("input");
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = MD5.HashData(bytes);
            var hashString = Convert.ToHexString(hash).ToLower();
            return hashString;
        }
    }
}
