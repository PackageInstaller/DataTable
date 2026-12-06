namespace GameLogic.GameModules.MessageModule;

public abstract class MessageData
{
	public int index;

	public MessageDataType type;

	public abstract void Excute();
}
