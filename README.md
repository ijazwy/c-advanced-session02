# Advanced C# Session 02 Assignment

**ShopMaster — Online Store Order Processing**

This console app is a junior-friendly solution for the Session 02 assignment.
The store needs one flexible backend: search, reports, and alerts should work
with new rules later **without rewriting the existing methods**.

The assignment brief asks for this design:
plug in new behavior, and keep the old methods unchanged.

## What the assignment asks for

The PDF includes starter data, **Task 01**, and **Task 03**.

| Part | What you build | Delegate used | Why this delegate |
| --- | --- | --- | --- |
| Starter | `Product` class + catalog of 10 products | none | Shared data for every task |
| Task 01 | `SearchProducts` | `Func<Product, bool>` | The search rule must return true/false |
| Task 03.1 | `PrintReport` | `Action<Product>` | Printing does work and returns nothing |
| Task 03.2 | `TransformProducts` | `Func<Product, string>` | Each product becomes a new string |
| Task 03.3 | `FilterProducts` | `Predicate<Product>` | Classic true/false filter delegate |

## Project files

- `Product.cs` — starter product model
- `ProductCatalog.cs` — the 10 starter products
- `ProductProcessor.cs` — the reusable methods that accept delegates
- `Program.cs` — demo calls with lambda expressions

Each file includes explicit `using` lines:
`using System;` for `Console`, `Func`, `Action`, and `Predicate`,
and `using System.Collections.Generic;` for `List<T>`.
Some compilers add these automatically. Others need them written in the file.