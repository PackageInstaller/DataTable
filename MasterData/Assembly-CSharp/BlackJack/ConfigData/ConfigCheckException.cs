using System;

namespace BlackJack.ConfigData;

public class ConfigCheckException : Exception
{
	public ConfigCheckException(string p1)
		: base(p1)
	{
	}
}
