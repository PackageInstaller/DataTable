using System;

namespace BlackJack.ConfigData;

public class ConfigCheckException : Exception
{
	public ConfigCheckException(string _1)
		: base(_1)
	{
	}
}
