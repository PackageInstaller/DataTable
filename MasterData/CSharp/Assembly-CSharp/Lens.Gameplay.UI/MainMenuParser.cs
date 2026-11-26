using Lens.Gameplay.UI.MainCity;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class MainMenuParser : IServerParser
{
	private MainMenuStore mStore => StoreManager.GetStore<MainMenuStore>();

	public void OnSocketEscBackgroundInfo(int errorCode, EscBackgrounInfo info)
	{
		mStore.OnSocketEscBackgroundInfo(errorCode, info);
	}

	public void OnSocketEscBackgroundUnlockBgs(int errorCode, EscBackgroundUnlockInfo info)
	{
		mStore.OnSocketEscBackgroundUnlockBgs(errorCode, info);
	}

	public void Dispose()
	{
	}
}
