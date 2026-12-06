using System;

namespace GameLogic.GameModules.MessageModule;

[Serializable]
public class MessageData_Gift : MessageData_Select
{
	public int state;

	public int reward;
}
