using System;
using System.Security.Cryptography;
using System.Text;

namespace BlockChainUtils 
{
    public class Utils 
    {
        // Generates both Private and Public keys and returns them via 'out' parameters
        public static void GenerateWalletKeys(out string privateKeyHex, out string publicKeyHex)
        {
            using (ECDsa algorithm = ECDsa.Create(ECCurve.NamedCurves.nistP256))
            {
                ECParameters p = algorithm.ExportParameters(true);
                byte[] privateKeyBytes = p.D; 
                privateKeyHex = BitConverter.ToString(privateKeyBytes).Replace("-", "").ToLower();

                byte[] publicKeyBytes = new byte[p.Q.X.Length + p.Q.Y.Length];
                Array.Copy(p.Q.X, 0, publicKeyBytes, 0, p.Q.X.Length);
                Array.Copy(p.Q.Y, 0, publicKeyBytes, p.Q.X.Length, p.Q.Y.Length);
                
                publicKeyHex = BitConverter.ToString(publicKeyBytes).Replace("-", "").ToLower();
            }
        }

        // NEW: Generic SHA-256 Hashing method
        // Input: Any string (like a public key or transaction data)
        // Output: A unique fixed-size hex string (the "fingerprint")
        public static string Hash(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                // Convert string to bytes
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                // Calculate hash
                byte[] hash = sha256.ComputeHash(bytes);
                // Convert back to hex string
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}