using Azur.Gameplay.Core;

namespace Azur.Gameplay.PlayerModule;

public class StorySimulatorPlayerUnitAdapter : PlayerUnitAdapter
{
	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}

	protected override void RefreshFormationData(bool isForce)
	{
		FormationUtil.GetStorySimulatorFormationCreateDataList(ref m_FormationCreateDataDic);
		m_PlayerMgr.myPlayerData.formationMainControlIndex = 0;
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnFormationHeroDataRefresh, VarList.Get() < m_FormationCreateDataDic < value: true);
	}

	protected override void RefreshMountData()
	{
	}
}
