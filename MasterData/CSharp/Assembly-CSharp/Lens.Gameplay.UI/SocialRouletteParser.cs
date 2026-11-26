using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class SocialRouletteParser : IServerParser
{
	private SocialRouletteStore mStore => StoreManager.GetStore<SocialRouletteStore>();

	public void OnSocket_6580(int errorCode, SCPlayerSocialEmoticonsSync rspData)
	{
		mStore.OnSocket_6580(errorCode, rspData);
	}

	public void OnSocket_6583(int errorCode, SCNotifyEmoticon rspData)
	{
		mStore.OnSocket_6583(errorCode, rspData);
	}

	public void Dispose()
	{
	}
}
