using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleChallengeComponent : IDungeonComponent, IClass
{
	private ChallengeOperateHandle m_ChallengeHandle;

	private int m_DungeonId;

	private int m_ServerStar;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.MultipleChallengeComponent;
	}

	public void Init(IDungeonComponentData data)
	{
	}

	public void Execute(IDungeonComponentData data)
	{
		if (data is MultipleChallengeExecuteData multipleChallengeExecuteData)
		{
			TDDungeonScene data2 = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(multipleChallengeExecuteData.dungeonSceneId);
			if (data2 != null)
			{
				m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.MultiDungeon));
				m_ChallengeHandle.InitGroup(data2.challengeGroup, checkMap: true);
				int dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
				int multiCampaignStarInfo = AzurWorld.DungeonEntrustManager.GetMultiCampaignStarInfo(dungeonID);
				m_ChallengeHandle.RefreshSubordinateChallengeStatus(multiCampaignStarInfo, overrideStatus: false);
			}
		}
	}

	public void Refresh(IDungeonComponentData data)
	{
		if (data is MultipleChallengeRefreshServerData multipleChallengeRefreshServerData)
		{
			m_ChallengeHandle.RefreshSubordinateChallengeStatus(multipleChallengeRefreshServerData.serverStar, overrideStatus: true);
		}
	}

	public void Update(float deltaTime)
	{
	}

	public void Stop()
	{
		m_ChallengeHandle.ClearGroup();
		m_ChallengeHandle.CloseChallengeTarget();
	}
}
