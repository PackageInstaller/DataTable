using System;

namespace BehaviorDesigner.Runtime.Tasks;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class TooltipAttribute : Attribute
{
	public readonly string mTooltip;

	public string ConfigTips;

	public string Tooltip => ConfigTips ?? mTooltip;

	public TooltipAttribute(string tooltip)
	{
		mTooltip = tooltip;
	}
}
