using System;

namespace CustomGamePlay;

[AttributeUsage(AttributeTargets.Class)]
public class EnergyProgressTypeAttribute : Attribute
{
	public EnergyProgressType ProgressTypeEnum;

	public EnergyProgressTypeAttribute(EnergyProgressType progressTypeEnum)
	{
		ProgressTypeEnum = progressTypeEnum;
	}
}
