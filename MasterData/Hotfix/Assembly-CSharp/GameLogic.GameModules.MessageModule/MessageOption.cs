namespace GameLogic.GameModules.MessageModule;

public struct MessageOption(MessageOptionType type, int index)
{
	public MessageOptionType type = type;

	public int index = index;
}
