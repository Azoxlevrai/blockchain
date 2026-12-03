using System;
using System.Collections.Generic;
using Transac;

namespace BlockChainUtils 
{
    public class Blockchain
    {
        // The chain is just a list of blocks
        public List<Block> Chain { get; set; }

        public Blockchain()
        {
            this.Chain = new List<Block>();
            // The chain must start with a "Genesis Block"
            AddGenesisBlock();
        }

        private void AddGenesisBlock()
        {
            // The first block has no transactions and no previous hash ("0")
            Block genesis = new Block(0, "0", new List<Transaction>());
            Chain.Add(genesis);
        }

        public Block GetLatestBlock()
        {
            return Chain[Chain.Count - 1];
        }

        public void AddBlock(Block newBlock)
        {
            // 1. Get the hash of the previous block
            Block latestBlock = GetLatestBlock();
            newBlock.PreviousHash = latestBlock.Hash;
            
            // 2. The new block's Index is the previous one + 1
            newBlock.Index = latestBlock.Index + 1;

            // 3. Recalculate the hash of the new block 
            // (because we just changed its PreviousHash and Index)
            newBlock.Hash = newBlock.CalculateHash();

            // 4. Add it to the chain
            Chain.Add(newBlock);
        }
    }
}