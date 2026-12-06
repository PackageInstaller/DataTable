using System;

namespace UnityEngine.Timeline;

[AttributeUsage(AttributeTargets.Class)]
public class MenuCategoryAttribute : Attribute
{
	public readonly string category;

	public MenuCategoryAttribute(string category)
	{
		this.category = category ?? string.Empty;
	}
}
