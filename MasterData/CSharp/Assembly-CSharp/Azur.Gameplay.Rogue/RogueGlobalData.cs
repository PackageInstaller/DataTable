using Protocal.Cs;

namespace Azur.Gameplay.Rogue;

public class RogueGlobalData : BaseRogueData
{
	public int currencyMax => 15000;

	public int currencyNow => 2000;

	public RogueRewardsData rogueRewardData { get; private set; }

	public RogueIllustratedData rogueIllustratedData { get; private set; }

	public RogueSkillData rogueSkillData { get; private set; }

	public RogueStoryData rogueStoryData { get; private set; }

	public RogueTeamData rogueTeamData { get; private set; }

	public RogueChallengeData rogueChallengeData { get; private set; }

	public RogueGlobalData()
	{
		CreateData();
	}

	private void CreateData()
	{
		rogueIllustratedData = new RogueIllustratedData();
		rogueSkillData = new RogueSkillData();
		rogueStoryData = new RogueStoryData();
		rogueTeamData = new RogueTeamData();
		rogueRewardData = new RogueRewardsData();
		rogueChallengeData = new RogueChallengeData();
	}

	public override void OnReset()
	{
		rogueIllustratedData?.OnReset();
		rogueIllustratedData = null;
		rogueSkillData?.OnReset();
		rogueSkillData = null;
		rogueStoryData?.OnReset();
		rogueStoryData = null;
		rogueTeamData?.OnReset();
		rogueTeamData = null;
		rogueRewardData?.OnReset();
		rogueRewardData = null;
		rogueChallengeData?.OnReset();
		rogueChallengeData = null;
	}

	public void SyncRogueRewardRecord(RogueRewardRecordSync info)
	{
		if (info.rewardIds != null)
		{
			rogueRewardData.Populate(info.rewardIds);
		}
	}

	public void SyncRogueRewardScore(RogueLikeScoreSync info)
	{
		if (info.scores != null)
		{
			rogueRewardData.PopulateScore(info.scores);
		}
	}

	public void SyncRogueRewardScoreRefresh(RogueLikeScoreRewardRefreshNtf info)
	{
		if (info != null)
		{
			rogueRewardData.RefreshScoreNtf(info);
		}
	}
}
