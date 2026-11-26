using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class LoadPlayerTask : FlowTask
{
	private bool m_IsLoaded;

	protected override bool ShouldReportOvertimeError => false;

	protected override void OnStart()
	{
		m_IsLoaded = false;
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.playerMgr.myPlayerUnitAdapter.PreloadAllMounts();
		AzurWorld.playerMgr.myPlayerUnitAdapter.ResumePlayerUnit();
	}

	protected override void OnUpdate()
	{
	}

	public override float GetTaskProgress()
	{
		if (!m_IsLoaded)
		{
			return 0f;
		}
		return 1f;
	}

	public override bool IsTaskComplete()
	{
		return m_IsLoaded;
	}

	protected override void ResetTask()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		m_IsLoaded = true;
	}

	protected override void OnEnd()
	{
		Physics.SyncTransforms();
		Physics2D.SyncTransforms();
		CameraManager.SetWorldCameraColliderEnable(enable: true);
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.OnPlayerEntityCreate);
	}
}
