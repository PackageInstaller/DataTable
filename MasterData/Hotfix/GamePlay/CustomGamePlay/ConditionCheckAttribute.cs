using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class ConditionCheckAttribute : Attribute
{
	public EConditionCheckType ConditionCheckType;

	public ConditionCheckAttribute(EConditionCheckType type)
	{
		ConditionCheckType = type;
	}
}
