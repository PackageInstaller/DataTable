using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.PlayerModule;

public class NestCoopPlayerUnitAdapter : PlayerUnitAdapter
{
	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		AzurWorld.NestCoopKiboDuelMgr.SetUseKiBoDuelData(isUseKiBoDuelData: false);
	}

	protected override void RefreshFormationData(bool isForce)
	{
		AzurWorld.NestCoopKiboDuelMgr.SetUseKiBoDuelData(isUseKiBoDuelData: true);
		FormationUtil.GetNestCoopFormationCreateDataList(ref m_FormationCreateDataDic);
		if (m_FormationCreateDataDic.Count == 0)
		{
			FormationUtil.GetDefaultFormationCreateDataList(ref m_FormationCreateDataDic);
		}
		m_PlayerMgr.myPlayerData.formationMainControlIndex = 0;
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnFormationHeroDataRefresh, VarList.Get() < m_FormationCreateDataDic < value: true);
	}

	protected override void RefreshMountData()
	{
	}
}
