using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public class KiBoDuelPlayerUnitAdapter : PlayerUnitAdapter
{
	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		AzurWorld.playerMgr.TriggerEvent(AzurWorld.playerMgr.myPlayerId, EPlayerInternalEvent.OnClearFormation);
		KiboDuelAPI.SetUseKiBoDuelData(isUseKiBoDuelData: false);
	}

	protected override void RefreshFormationData(bool isForce)
	{
		KiboDuelAPI.SetUseKiBoDuelData(isUseKiBoDuelData: true);
		if (Macro.IsKiboDuelSimulator)
		{
			FormationUtil.GetKiBoDuelSimulatorFormationCreateDataList(ref m_FormationCreateDataDic);
		}
		else
		{
			FormationUtil.GetKiBoDuelFormationCreateDataList(ref m_FormationCreateDataDic);
		}
		m_PlayerMgr.myPlayerData.formationMainControlIndex = 0;
		m_PlayerMgr.TriggerEvent(playerId, EPlayerInternalEvent.OnFormationHeroDataRefresh, VarList.Get() < m_FormationCreateDataDic < value: true);
	}

	protected override void RefreshMountData()
	{
	}
}
