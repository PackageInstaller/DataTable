using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class CustomSelectorAttribute : Attribute
{
	public virtual List<(int, string)> GetIntValues()
	{
		return new List<(int, string)>();
	}

	public virtual List<string> GetStringValues()
	{
		return new List<string>();
	}
}
