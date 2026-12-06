using System;

namespace UnityEngine.Rendering.Universal;

[AttributeUsage(AttributeTargets.Field)]
public class DisplayName : Attribute
{
	public string name;

	public DisplayName(string name)
	{
		this.name = name;
	}
}
