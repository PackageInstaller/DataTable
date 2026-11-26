using Azur.Gameplay.Core;

namespace Azur.Gameplay.PlayerModule;

public class KiboDuelArenaPlayerUnitAdapter : PlayerUnitAdapter
{
	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}

	protected override void RefreshFormationData(bool isForce)
	{
		FormationUtil.GetKiboDuelArenaFormationCreateDataList(ref m_FormationCreateDataDic);
		if (m_FormationCreateDataDic.Count == 0)
		{
			FormationUtil.GetDefaultFormationCreateDataList(ref m_FormationCreateDataDic);
		}
		m_PlayerData.formationMainControlIndex = 0;
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnFormationHeroDataRefresh, VarList.Get() < m_FormationCreateDataDic < value: true);
	}

	protected override void RefreshMountData()
	{
	}
}
