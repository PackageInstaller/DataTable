using System;

namespace Lens.Gameplay.UI;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public class InputBinderAttribute : Attribute
{
	public Type binderType;

	public InputBinderAttribute(Type binderType)
	{
		this.binderType = binderType;
	}
}
