using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Azur.Gameplay.Dungeon;

public class MultiplePlayingData : PlayingData
{
	private struct ServerData
	{
		public MultiCampaignStatus status;

		public long startTime;

		public long endTime;

		public int serverStar;

		public long score;

		public long clearanceTime;

		public int storyId;

		public uint storyStartTime;

		public int storyTargetId;

		public uint rewardClaimedNum;
	}

	private ServerData m_ServerData;

	private bool m_HasLocalStaminaRewardGivenUp;

	public MultiCampaignStatus GetServerStage => m_ServerData.status;

	public int GetDungeonStar => m_ServerData.serverStar;

	public long GetDungeonScore => m_ServerData.score;

	public long GetDungeonPassTime => m_ServerData.clearanceTime;

	public long GetDungeonStartTimeStamp => m_ServerData.startTime;

	public long GetDungeonEndTimeStamp => m_ServerData.endTime;

	public int GetDungeonStoryId => m_ServerData.storyId;

	public uint GetDungeonStoryStartTime => m_ServerData.storyStartTime;

	public int GetDungeonStoryTargetId => m_ServerData.storyTargetId;

	public uint RewardClaimedNum => m_ServerData.rewardClaimedNum;

	public bool IsChestOpened => RewardClaimedNum != 0;

	public bool IsFirstRewardClaimPending => RewardClaimedNum == 0;

	public bool HasLocalStaminaRewardGivenUp => m_HasLocalStaminaRewardGivenUp;

	private void ConvertServerData(MultiCampaignInfo info)
	{
		m_ServerData.status = info.status;
		m_ServerData.startTime = (long)info.startTime;
		m_ServerData.endTime = (long)info.endTime;
		if (info.ShouldSerializeStar())
		{
			m_ServerData.serverStar = (int)info.star;
		}
		m_ServerData.score = info.score;
		if (info.ShouldSerializeClearanceTime())
		{
			m_ServerData.clearanceTime = (long)info.clearanceTime;
		}
		if (info.ShouldSerializeRewardClaimedNum())
		{
			m_ServerData.rewardClaimedNum = info.rewardClaimedNum;
		}
		dungeonId = (int)info.dungeonId;
		if (info.ShouldSerializeDungeonPlayerNum())
		{
			teamMemberCount = (int)info.dungeonPlayerNum;
		}
		AzurWorld.MultipleDungeonMgr.CheckMode();
		SetDungeonScene((int)info.dungeonSceneId);
	}

	public void PlayStory(int storyId, uint startTime, int targetId)
	{
		m_ServerData.storyId = storyId;
		m_ServerData.storyStartTime = startTime;
		m_ServerData.storyTargetId = targetId;
	}

	public void StopStory(int storyId)
	{
		m_ServerData.storyId = 0;
	}

	public override void ConvertServerData(object data)
	{
		if (data is MultiCampaignInfo info)
		{
			ConvertServerData(info);
			if (GetStage == EPlayingStage.ENone)
			{
				SwitchStage(EPlayingStage.ESyncData);
			}
			if (GetStage == EPlayingStage.EStart && m_ServerData.status == MultiCampaignStatus.McstStart)
			{
				SwitchStage(EPlayingStage.ERunning);
			}
		}
	}

	public void ConvertServerData(int sceneId, int serverDungeonId, int serverTeamMemberCount)
	{
		dungeonId = serverDungeonId;
		teamMemberCount = serverTeamMemberCount;
		AzurWorld.MultipleDungeonMgr.CheckMode();
		SetDungeonScene(sceneId);
	}

	public void SetRewardClaimedNum(uint rewardClaimedNum)
	{
		m_ServerData.rewardClaimedNum = rewardClaimedNum;
	}

	public void MarkLocalStaminaRewardGivenUp()
	{
		m_HasLocalStaminaRewardGivenUp = true;
	}

	public override bool CheckCurrentData()
	{
		return true;
	}

	protected override void OnDispose()
	{
		m_ServerData = default;
		m_HasLocalStaminaRewardGivenUp = false;
	}
}
