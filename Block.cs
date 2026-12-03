using System;
using System.Collections.Generic;
using System.Text;
using Transac;

namespace BlockChainUtils 
{
    public class Block
    {
        public int Index { get; set; }
        public DateTime Timestamp { get; set; }
        public List<Transaction> Transactions { get; set; }
        public string PreviousHash { get; set; }
        public string Hash { get; set; }
        public int Nonce { get; set; }

        public Block(int index, string previousHash, List<Transaction> transactions)
        {
            this.Index = index;
            this.Timestamp = DateTime.Now;
            this.Transactions = transactions;
            this.PreviousHash = previousHash;
            this.Nonce = 0;
            // We calculate the hash immediately upon creation
            this.Hash = CalculateHash();
        }

        // NEW: This method creates the unique fingerprint of the block
        public string CalculateHash()
        {
            // We combine all the block's data into one long string
            string rawData = $"{Index}{Timestamp}{PreviousHash}{Nonce}";

            // We also add the data of all transactions
            if (Transactions != null)
            {
                foreach (var tx in Transactions)
                {
                    rawData += $"{tx.SenderAddress}{tx.ReceiverAddress}{tx.Amount}";
                }
            }

            // Then we ask Utils to hash this string
            return Utils.Hash(rawData);
        }
    }
}