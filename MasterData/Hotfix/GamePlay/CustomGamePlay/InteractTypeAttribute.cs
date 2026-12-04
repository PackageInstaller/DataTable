using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class InteractTypeAttribute : Attribute
{
	public EInteractTypeEnum BuffTypeEnum;

	public InteractTypeAttribute(EInteractTypeEnum buffTypeEnum)
	{
		BuffTypeEnum = buffTypeEnum;
	}
}
