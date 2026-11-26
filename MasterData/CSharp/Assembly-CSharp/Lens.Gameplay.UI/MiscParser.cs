using Lens.Gameplay.UI.Home;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class MiscParser : IServerParser
{
	private MiscStore mStore => StoreManager.GetStore<MiscStore>();

	public void OnSCMisc_9907(int errorCode, CSRepeatedUint32 data)
	{
		mStore.OnSCMisc_9907(errorCode, data);
	}

	public void OnSCMisc_9908(int errorCode, CSUint32 data)
	{
		mStore.OnSCMisc_9908(errorCode, data);
	}

	public void Dispose()
	{
	}
}
