using System;

namespace Azur.Core.MMap;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public class AzurConfigTargetTypeNameAttribute : Attribute
{
	public string targetTypeName { get; private set; }

	public AzurConfigTargetTypeNameAttribute(string targetTypeName)
	{
		this.targetTypeName = targetTypeName;
	}
}
