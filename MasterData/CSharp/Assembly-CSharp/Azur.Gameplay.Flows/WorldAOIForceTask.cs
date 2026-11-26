using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Flows;

public class WorldAOIForceTask : FlowTask
{
	private float m_OverTime = TDGameTable.QueryFloat(ConstType.AOI_TASK_FORCELOAD_OVER_TIME, 30f);

	protected override float OvertimeDuration => m_OverTime;

	protected override void OnStart()
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		AzurWorld.STPMgr.LoadSceneSTP(curWorldId);
		AzurWorld.EMPMgr.LoadSceneEMP(curWorldId);
		AzurWorld.EEPMgr.LoadSceneEEP(curWorldId);
		AzurWorld.WorldMapMgr.ClearUnits();
		AzurWorld.WorldMapMgr.InitWorldMapUnits();
		AzurWorld.AOI.SetAOIDataReady();
		if (Macro.isLoadingSceneBlockFrames && Macro.isLoadingSceneBlockFrames_59)
		{
			AzurWorld.AOI.UpdateAOI(AzurWorld.playerMgr.myPlayerData.playerBirthPos);
			AzurWorld.AOI.ForceCompleteLoadingAOI();
		}
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.AOITaskStart);
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnEnd()
	{
	}

	public override float GetTaskProgress()
	{
		return 0f;
	}

	public override bool IsTaskComplete()
	{
		if (TimeElapsed > m_OverTime)
		{
			return true;
		}
		return AzurWorld.AOI.IsAllForceLoadDone();
	}

	protected override void ResetTask()
	{
	}
}
