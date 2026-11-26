using Protocal.Cs;

namespace Azur.Gameplay.Rogue;

public class RogueNetRespondController : RogueBaseController
{
	public override void OnCreate()
	{
	}

	public override void OnDispose()
	{
	}

	private void OnSocket_CSProtoRogueLikeGraphExtraInfoSync(int protoId, object netInfo)
	{
		if (netInfo is SCRogueGraphExtraInfoSync data)
		{
			m_RogueMgr.SyncRogueGlobalServerData(data);
		}
	}

	private void OnSocket_CSProtoRogueLikeRewardRecordSync(int protoId, object netInfo)
	{
		if (netInfo is RogueRewardRecordSync info)
		{
			m_RogueMgr.rogueGlobalData.SyncRogueRewardRecord(info);
		}
	}

	private void OnSocket_CSProtoRogueLikeScoreSync(int protoId, object netInfo)
	{
		if (netInfo is RogueLikeScoreSync info)
		{
			m_RogueMgr.rogueGlobalData.SyncRogueRewardScore(info);
		}
	}

	private void OnSocket_CSProtoRogueLikeRewardRecordModify(int protoId, object netInfo)
	{
		if (netInfo is RogueRewardRecordSync rogueRewardRecordSync)
		{
			m_RogueMgr.rogueGlobalData.SyncRogueRewardRecord(rogueRewardRecordSync);
			RogueUtil.OnOpenRogueReward(rogueRewardRecordSync.rewardIds);
		}
	}

	private void OnSocket_CSProtoRogueLikeScoreRewardRefreshNtf(int protoId, object netInfo)
	{
		if (netInfo is RogueLikeScoreRewardRefreshNtf info)
		{
			m_RogueMgr.rogueGlobalData.SyncRogueRewardScoreRefresh(info);
		}
	}

	private void OnSocket_CSProtoRogueLikeItemSync(int protoId, object netInfo)
	{
		if (netInfo is RogueItemSync info)
		{
			m_RogueMgr.SyncDragonIllustrated(info);
		}
	}

	private void OnSocket_CSProtoRogueLikeGatherSync(int protoId, object netInfo)
	{
		if (netInfo is RogueGatherSync info)
		{
			m_RogueMgr.SyncStoryIllustrated(info);
		}
	}

	private void OnSocket_CSProtoRogueLikeDungeonResumeSync(int protoId, object netInfo)
	{
		if (netInfo is RogueDungeonStorageDataSync data)
		{
			m_RogueMgr.rogueGlobalData.rogueChallengeData.PopulateSavePoint(data);
		}
	}
}
