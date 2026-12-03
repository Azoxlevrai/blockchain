using BlockChainUtils;
using System;
using System.Collections.Generic;
using Wallet_;
using System.Text.Json; // Optional: To print nice JSON output if available
using Transac;
namespace blockchain 
{
    class Starter
    {
        public static void Main()
        {
            Console.WriteLine("--- Blockchain Demo ---");

            // 1. Initialize the Blockchain (creates Genesis block)
            Blockchain myCoin = new Blockchain();
            Console.WriteLine($"Blockchain started. Total blocks: {myCoin.Chain.Count}");

            // 2. Setup Wallets
            Wallet walletA = new Wallet();
            Wallet walletB = new Wallet();

            // 3. Create a Transaction
            Transaction tx1 = new Transaction(walletA.adress, walletB.adress, 10);
            
            // 4. Create a Block with this transaction
            List<Transaction> pendingTransactions = new List<Transaction>();
            pendingTransactions.Add(tx1);

            Block block1 = new Block(0, "", pendingTransactions); // Index/PrevHash will be fixed by AddBlock

            // 5. Add the block to the chain
            Console.WriteLine("Mining block 1...");
            myCoin.AddBlock(block1);

            // 6. Verify
            Console.WriteLine($"Total blocks: {myCoin.Chain.Count}");
            
            Block latest = myCoin.GetLatestBlock();
            Console.WriteLine($"Latest Block Hash: {latest.Hash}");
            Console.WriteLine($"Previous Hash    : {latest.PreviousHash}");
        }
    }
}