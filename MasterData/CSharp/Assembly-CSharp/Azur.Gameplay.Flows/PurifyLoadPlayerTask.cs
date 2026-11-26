using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class PurifyLoadPlayerTask : FlowTask
{
	private bool m_IsLoaded;

	private bool m_IsEntityLoaded;

	protected override void OnStart()
	{
		m_IsLoaded = false;
		if (AzurWorld.playerMgr.myPlayerData.mainControlEntityId != 0)
		{
			m_IsLoaded = true;
			return;
		}
		try
		{
			AzurWorld.playerMgr.myPlayerUnitAdapter.ResumePlayerUnit();
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex, ELogModule.Simulator);
		}
		m_IsLoaded = true;
	}

	protected override void OnUpdate()
	{
	}

	public override float GetTaskProgress()
	{
		return 1f;
	}

	public override bool IsTaskComplete()
	{
		return m_IsLoaded;
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		m_IsLoaded = true;
	}

	protected override void ResetTask()
	{
	}

	protected override void OnEnd()
	{
		Physics.SyncTransforms();
		Physics2D.SyncTransforms();
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.OnPlayerEntityCreate);
	}
}
