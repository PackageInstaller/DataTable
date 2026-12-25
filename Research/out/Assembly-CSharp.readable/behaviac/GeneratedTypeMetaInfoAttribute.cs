using System;

namespace behaviac;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum, AllowMultiple = false, Inherited = false)]
public class GeneratedTypeMetaInfoAttribute : Attribute
{
}
