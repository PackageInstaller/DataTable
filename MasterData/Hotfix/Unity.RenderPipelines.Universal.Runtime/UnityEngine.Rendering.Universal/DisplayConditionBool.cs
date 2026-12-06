using System;

namespace UnityEngine.Rendering.Universal;

[AttributeUsage(AttributeTargets.Field)]
public class DisplayConditionBool : Attribute
{
	public string field;

	public bool value;

	public DisplayConditionBool(string field, bool value = true)
	{
		this.field = field;
		this.value = value;
	}
}
