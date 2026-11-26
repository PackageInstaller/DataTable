using Lens.Gameplay.UI.BattlePass;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class BattlePassParser : IServerParser
{
	private BattlePassStore mBattlePassStore => StoreManager.GetStore<BattlePassStore>();

	public void OnSocket_18000(int errorCode, SCBattlePassSync rsp)
	{
		mBattlePassStore.SyncFullBattlePassInfos(rsp);
	}

	public void OnSocket_18001(int errorCode, Rewards rsp)
	{
		mBattlePassStore.OnGetLevelReward(rsp);
	}

	public void OnSocket_18002(int errorCode, Rewards rsp)
	{
		mBattlePassStore.OnGetTaskReward(rsp);
	}

	public void OnSocket_18003(int errorCode, Rewards rsp)
	{
		mBattlePassStore.OnGetAllTaskReward(rsp);
	}

	public void OnSocket_18004(int errorCode, Rewards rsp)
	{
		mBattlePassStore.OnGetAllLevelReward(rsp);
	}

	public void OnSocket_18005(int errorCode, SCBattlePassLevelExpPaySync rsp)
	{
		if (rsp != null)
		{
			mBattlePassStore.SyncExpAndPayInfo(rsp);
		}
	}

	public void OnSocket_18006(int errorCode, SCBattlePassBatchTaskSync rsp)
	{
		if (rsp != null)
		{
			mBattlePassStore.SyncBatchTaskInfo(rsp);
		}
	}

	public void OnSocket_18007(int errorCode, SCBattlePassLevelRewardSync rsp)
	{
		if (rsp != null)
		{
			mBattlePassStore.SyncLevelRewardInfo(rsp);
		}
	}

	public void OnSocket_18008(int errorCode, SCBattlePassPayRewards rsp)
	{
		if (rsp != null)
		{
			mBattlePassStore.OnSyncBuyPremiumRewards(rsp.upLevel, rsp.rewards);
		}
	}

	public void OnSocket_18011(int errorCode, Rewards rsp)
	{
	}

	public void Dispose()
	{
	}
}
