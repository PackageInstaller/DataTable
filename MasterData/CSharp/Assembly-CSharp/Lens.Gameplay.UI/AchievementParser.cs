using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class AchievementParser : IServerParser
{
	public void OnSocket_9900(int errorCode, SCAchievementSync data)
	{
		if (data != null)
		{
			StoreManager.GetStore<AchievementStore>().RspSyncAchievementInfo(data);
		}
	}

	public void OnSocket_9901(int errorCode, SCAchievementFinishNotice data)
	{
		if (data != null)
		{
			StoreManager.GetStore<AchievementStore>().RspSyncAchievementTip(data);
		}
	}

	public void OnSocket_9902(int errorCode, Rewards data)
	{
		if (data != null)
		{
			StoreManager.GetStore<AchievementStore>().RspCollectAchievementReward(data);
		}
	}

	public void Dispose()
	{
	}
}
