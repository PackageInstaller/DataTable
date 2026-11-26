using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class AnnouncementParser : IServerParser
{
	private AnnouncementStore mStore => StoreManager.GetStore<AnnouncementStore>();

	public void OnSocket_10701(int errorCode, SCAnnounceSync rsp)
	{
		mStore.OnSocket_10701(errorCode, rsp);
	}

	public void OnSocket_10700(int errorCode, SCPaomaLightSync rsp)
	{
		mStore.OnSocket_10700(errorCode, rsp);
	}

	public void Dispose()
	{
	}
}
