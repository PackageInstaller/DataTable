using System;
using System.Collections.Generic;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageEntrustDungeonSettlementParams : UIOptions
{
	public long dungeonClearTime;

	public EDungeonChallengeStarAchievement starAchievement;

	public EDungeonChallengeStarAchievement starAchievementHis;

	public List<EntrustRewardData> entrustRewards { get; private set; }

	public List<CommonItem> chestRewards { get; private set; }

	public List<CommonItem> extraRewards { get; private set; }

	public List<CommonItem> firstPassRewards { get; private set; }

	public Action OnPageClosed { get; set; }

	public Action<int> OnRestartButtonClicked { get; set; }

	public Action<int> OnQuitButtonClicked { get; set; }

	public Func<int, bool> CheckCanChallengeNextEntrust { get; set; }

	public Action<int> OnNextEntrustButtonClicked { get; set; }

	public override void OnReset()
	{
		dungeonClearTime = 0L;
		entrustRewards = null;
		chestRewards = null;
		extraRewards = null;
		CheckCanChallengeNextEntrust = null;
		OnNextEntrustButtonClicked = null;
	}

	public void Populate(DungeonRewardStore store)
	{
		entrustRewards = store.entrustRewardDatas;
		chestRewards = store.commonRewardItems;
		extraRewards = store.extraRewardItems;
		firstPassRewards = store.firstRewardItems;
	}

	public void InitEmptyRewards()
	{
		entrustRewards = new List<EntrustRewardData>();
		chestRewards = new List<CommonItem>();
		extraRewards = new List<CommonItem>();
		firstPassRewards = new List<CommonItem>();
	}
}
