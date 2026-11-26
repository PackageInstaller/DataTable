using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class SystemUnlockParser : IServerParser
{
	public void OnSocket_10600(int errorCode, SCUnLockSync rsp)
	{
		StoreManager.GetStore<SystemUnlockStore>().RspSyncUnlockSystem(rsp);
	}

	public void OnSocket_9871(int errorCode, SCProtoGMSystemCloseSync rsp)
	{
		StoreManager.GetStore<SystemUnlockStore>().RspSyncBanSystem(rsp);
	}

	public void Dispose()
	{
	}
}
