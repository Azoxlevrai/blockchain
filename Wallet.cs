using System.Numerics;
using BlockChainUtils;

namespace Wallet_
{
    class Wallet
    {
        public string private_key { get; set; } 
        public string public_key { get; set; } 
        public string adress { get; set; } // Now this will hold the hash
        public BigInteger balance { get; set; }

        public Wallet() 
        {
            string privKey, pubKey;

            // 1. Generate the Key Pair
            Utils.GenerateWalletKeys(out privKey, out pubKey);

            this.private_key = privKey;
            this.public_key = pubKey;
            
            // 2. Generate Address by hashing the Public Key
            // This creates a shorter, unique identifier for the wallet
            this.adress = Utils.Hash(pubKey);
            
            this.balance = 0;
        }
    }
}