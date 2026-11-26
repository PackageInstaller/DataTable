using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class OculusParser : IServerParser
{
	private AstraxiomStore mStore => StoreManager.GetStore<AstraxiomStore>();

	public void OnSyncPush(int errorCode, SCOculusSync syncData)
	{
		mStore.OnSyncPush(errorCode, syncData);
	}

	public void Dispose()
	{
	}
}
