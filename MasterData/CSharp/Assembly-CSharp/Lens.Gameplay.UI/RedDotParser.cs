using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class RedDotParser : IServerParser
{
	private RedDotStore mStore => StoreManager.GetStore<RedDotStore>();

	public void RspSyncData(int errorCode, SCRedPointSync data)
	{
		mStore.RspSyncData(errorCode, data);
	}

	public void Dispose()
	{
	}
}
