using System;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class GameEventData_VersionSign : GameEventData
{
	public int CurrMaxSignCount { get; private set; }

	public int RewardCount { get; private set; }

	public int LastSignTime { get; private set; }

	public override void OnReset()
	{
		base.OnReset();
	}

	public override void PopulateEventData(Activity activityData)
	{
		base.PopulateEventData(activityData);
		VersionSign versionSign = activityData.data.versionSign;
		CurrMaxSignCount = Convert.ToInt32(versionSign.count);
		RewardCount = Convert.ToInt32(versionSign.rewardCount);
		LastSignTime = (int)versionSign.time;
		StoreManager.GetStore<GameActivityVersionSignStore>()?.RefreshSignState(ID);
	}

	public override bool GetRedState()
	{
		if (!IsUnlock())
		{
			return false;
		}
		return RewardCount < CurrMaxSignCount;
	}
}
