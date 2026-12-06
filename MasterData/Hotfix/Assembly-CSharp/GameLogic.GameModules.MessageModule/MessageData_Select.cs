using System;

namespace GameLogic.GameModules.MessageModule;

[Serializable]
public class MessageData_Select
{
	public string key;

	public int trigger;

	public int type;

	public int norepeat;
}
