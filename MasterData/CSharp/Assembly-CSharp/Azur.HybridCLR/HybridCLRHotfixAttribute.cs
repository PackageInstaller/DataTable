using System;

namespace Azur.HybridCLR;

[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method, Inherited = false)]
public sealed class HybridCLRHotfixAttribute : Attribute
{
}
