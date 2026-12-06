using System;

namespace BehaviorDesigner.Runtime.Tasks;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public class DarkovBehaviorDesignerExportParamAttribute : Attribute
{
	public readonly string Key;

	public readonly string DisplayName;

	public readonly string Tooltip;

	public DarkovBehaviorDesignerExportParamAttribute(string key)
	{
		Key = key;
		DisplayName = string.Empty;
		Tooltip = string.Empty;
	}

	public DarkovBehaviorDesignerExportParamAttribute(string key, string displayName)
		: this(key, displayName, string.Empty)
	{
	}

	public DarkovBehaviorDesignerExportParamAttribute(string key, string displayName, string tooltip)
	{
		Key = key;
		DisplayName = displayName;
		Tooltip = tooltip;
	}
}
