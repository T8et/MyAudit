using System;
using System.Collections.Generic;
using System.Text;
using Effortless.Net.Encryption;

namespace Common.Services
{
    public class SrvcToken
    {
        private readonly byte[] key;
        private readonly byte[] iv;

        public SrvcToken(byte[] key, byte[] iv)
        {
            this.key = key;
            this.iv = iv;
        }

        public string encryptData(string plainText)
        {
            return Strings.Encrypt(plainText, key, iv);
        }

        public string decryptData(string plainText)
        {
            return Strings.Decrypt(plainText, key, iv);
        }
    }
}
