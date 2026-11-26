using System;

namespace Lens.Framework.UI;

public class BinderAttribute : Attribute
{
	public Type binderType;

	public BinderAttribute(Type binderType)
	{
		this.binderType = binderType;
	}
}
