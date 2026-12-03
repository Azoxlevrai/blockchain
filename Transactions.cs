using System.Numerics;

// We use the same namespace so everyone can see each other
namespace Transac
{
    public class Transaction
    {
        public string SenderAddress { get; set; }
        public string ReceiverAddress { get; set; }
        public BigInteger Amount { get; set; }
        
        // The signature proves the SenderAddress owner authorized this.
        // We will implement the signing logic later.
        public string Signature { get; set; } 

        public Transaction(string sender, string receiver, BigInteger amount)
        {
            this.SenderAddress = sender;
            this.ReceiverAddress = receiver;
            this.Amount = amount;
            this.Signature = string.Empty; // Initially empty until signed
        }
    }
}