using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class NestCoopParser : IServerParser
{
	private NestCoopStore mNestCoopStore => StoreManager.GetStore<NestCoopStore>();

	public void OnSocket_11504(int errorCode, NestCoopStat rsp)
	{
		if (errorCode != 0)
		{
			MJLog.LogError("OnSocket_11504 错误码: {0}", errorCode, ELogModule.NestCoop);
			return;
		}
		mNestCoopStore.SyncNestCoopInfo_11504(rsp);
		AzurWorld.NestCoopMgr.HandleServerData();
	}

	public void OnSocket_11521(int errorCode, NestCoopStarlinkResult rsp)
	{
		if (errorCode != 0)
		{
			MJLog.LogError("OnSocket_11521 错误码: {0}", errorCode, ELogModule.NestCoop);
		}
		else
		{
			mNestCoopStore.SyncNestCoopInfo_11521(rsp);
		}
	}

	public void OnSocket_11522(int errorCode, MapPlayerWorldBuffSync rsp)
	{
		if (errorCode != 0)
		{
			MJLog.LogError("OnSocket_11522 错误码: {0}", errorCode, ELogModule.NestCoop);
		}
		else
		{
			mNestCoopStore.SyncNestCoopInfo_11522(rsp);
		}
	}

	public void OnSocket_11524(int errorCode, NestCoopStarCount rsp)
	{
		if (errorCode != 0)
		{
			MJLog.LogError("OnSocket_11524 错误码: {0}", errorCode, ELogModule.NestCoop);
		}
		else
		{
			mNestCoopStore.SyncLevelStarCountInfo(rsp);
		}
	}

	public void Dispose()
	{
	}
}
