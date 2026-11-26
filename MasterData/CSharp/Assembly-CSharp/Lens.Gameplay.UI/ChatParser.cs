using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class ChatParser : IServerParser
{
	public void Dispose()
	{
	}

	public void OnSocket_SCChatBubbleInfo(int errorCode, SCChatBubbleInfo msgData)
	{
		StoreManager.GetStore<ChatStore>().OnSocket_SCChatBubbleInfo(errorCode, msgData);
	}

	public void OnSocket_SCChatBackgroundInfo(int errorCode, SCChatBackgroundInfo msgData)
	{
		StoreManager.GetStore<ChatStore>().OnSocket_SCChatBackgroundInfo(errorCode, msgData);
	}
}
