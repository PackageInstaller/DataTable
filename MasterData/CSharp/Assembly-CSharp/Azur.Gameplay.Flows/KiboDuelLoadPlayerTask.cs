using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class KiboDuelLoadPlayerTask : FlowTask
{
	private bool m_IsLoaded;

	protected override void OnStart()
	{
		m_IsLoaded = false;
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		KiboDuelAPI.SwitchEnterKiboDuel();
		AzurWorld.playerMgr.myPlayerUnitAdapter.ResumePlayerUnit();
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		m_IsLoaded = true;
	}

	protected override void OnUpdate()
	{
	}

	public override float GetTaskProgress()
	{
		if (!IsTaskComplete())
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

	protected override void OnEnd()
	{
		Physics.SyncTransforms();
		Physics2D.SyncTransforms();
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.OnPlayerEntityCreate);
	}
}
