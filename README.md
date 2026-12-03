# C# Blockchain

A small blockchain implementation in C# (.NET 10) built as a learning project.

> **Status: work in progress — this is NOT a finished product.**
> It is a personal project used to learn how blockchains work internally.
> Expect incomplete features, rough edges, and design changes.

## What it does today

- Blocks chained together with SHA-256 hashes (each block references the previous block's hash)
- Genesis block initialization
- Wallets with ECDsa (P-256) key pairs, address derived from the public key hash
- Basic transaction model (sender, receiver, amount)

## What is missing (known TODOs)

- No proof-of-work / mining yet (the `Nonce` field exists but is unused)
- Transactions are not signed or verified (`Signature` field is a placeholder)
- No balance tracking or spend validation
- No chain validation (tampering with a block is not detected)
- No persistence, networking, or consensus

## Build & run

```bash
dotnet run
```

Requires the .NET 10 SDK.

## Project layout

| File | Role |
|---|---|
| `Block.cs` | A single block: index, timestamp, transactions, previous hash, hash |
| `Blockchain.cs` | The chain itself: genesis block, `AddBlock` |
| `Transaction.cs` (`Transactions.cs`) | Sender / receiver / amount model |
| `Wallet.cs` | Key pair generation, address derivation |
| `Utils.cs` | SHA-256 hashing, ECDsa key generation |
| `Program.cs` | Console demo wiring it all together |
