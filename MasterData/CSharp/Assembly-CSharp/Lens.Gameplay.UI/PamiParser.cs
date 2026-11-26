using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class PamiParser : IServerParser
{
	private PamiStore mStore => StoreManager.GetStore<PamiStore>();

	public void SyncPamiMail_9970(int errorCode, SCPamiMailSync pamiMailSync)
	{
		mStore.SyncPamiMail_9970(errorCode, pamiMailSync);
	}

	public void SyncPamiMail_DayChanged(int errorCode, ProtoNullRsp rsp)
	{
		mStore.SyncPamiMail_DayChanged(errorCode, rsp);
	}

	public void Dispose()
	{
	}
}
