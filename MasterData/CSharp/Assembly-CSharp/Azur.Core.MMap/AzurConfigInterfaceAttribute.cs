using System;

namespace Azur.Core.MMap;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public class AzurConfigInterfaceAttribute : Attribute
{
	public Type interfaceType { get; private set; }

	public AzurConfigInterfaceAttribute(Type interfaceType)
	{
		this.interfaceType = interfaceType;
	}
}
