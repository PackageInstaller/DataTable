using System;

namespace IQIGame.Onigao.GamePlay;

public class ListInputViewAttribute : Attribute
{
	public string displayName;

	public Type inputType;

	public ListInputViewAttribute(string displayName, Type inputType = null)
	{
		this.displayName = displayName;
		this.inputType = inputType;
	}
}
