using System;

namespace Lens.Framework.UI;

public class BinderParamsAttribute : Attribute
{
	public Type binderType;

	public BinderParamsAttribute(Type binderType)
	{
		this.binderType = binderType;
	}
}
