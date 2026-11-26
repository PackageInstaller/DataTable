using System;

namespace Azur.Core.MMap;

public class SODataAttribute : Attribute
{
	public Type sourceType;

	public bool ignoreLogicCheck;

	public SODataAttribute(Type sourceType)
	{
		this.sourceType = sourceType;
	}
}
