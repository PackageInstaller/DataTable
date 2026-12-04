using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public abstract class MessageNotify : ISendMessage, IMessage
{
	public abstract int GetMessageId();

	public abstract SendPackage ToPackage();
}
