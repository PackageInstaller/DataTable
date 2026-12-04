using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class BuffTypeAttribute : Attribute
{
	public EBuffTypeEnum BuffTypeEnum;

	public BuffTypeAttribute(EBuffTypeEnum buffTypeEnum)
	{
		BuffTypeEnum = buffTypeEnum;
	}
}
