using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class TargetFilterAttribute : Attribute
{
	public EFilterType FilterType;

	public TargetFilterAttribute(EFilterType type)
	{
		FilterType = type;
	}
}
