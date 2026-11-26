using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class EntrustTaskNewParser : IServerParser
{
	private EntrustTaskNewStore mStore => StoreManager.GetStore<EntrustTaskNewStore>();

	public void OnSocket_11001(int errorCode, CSRepeatedUint32 rsp)
	{
		mStore.rsp_syncTrainTaskCompletedData(errorCode, rsp);
	}

	public void Dispose()
	{
	}
}
