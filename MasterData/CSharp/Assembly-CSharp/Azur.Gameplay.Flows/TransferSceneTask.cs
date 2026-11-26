using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.ErrorCode;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class TransferSceneTask : FlowTask
{
	private Transform m_Transform;

	private float m_Process;

	private bool m_InitializationFailed;

	protected override void OnStart()
	{
		MJLog.LogImportant("传送流程开始, 玩家传送场景加载".AppendTag("[Transfer Scene]"));
		if (!AzurWorld.positionMgr.TryGet(EPosLedgerSource.ClientPostTransfer, EPosLedgerUsage.Camera, out var snapshot))
		{
			m_InitializationFailed = true;
			ErrorCode(EClientErrorCode.MissingLoadSceneArgs);
			AzurWorld.positionMgr.ClearTransferPoint();
		}
		else
		{
			AzurWorld.positionMgr.SetTransferPoint(snapshot.position, snapshot.rotation.eulerAngles);
			m_Transform = AzurWorld.positionMgr.GetTransferBindPoint();
			Singleton<WorldSceneManager>.Instance.PrepareFlow(TransitionType.SameSceneTeleport, m_Transform, ProcessDataEvent);
			Singleton<WorldSceneManager>.Instance.StartFlow(TransitionType.SameSceneTeleport, null);
		}
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnEnd()
	{
	}

	public override float GetTaskProgress()
	{
		return m_Process;
	}

	public override bool IsTaskComplete()
	{
		if (!m_InitializationFailed)
		{
			if (m_Process >= 1f)
			{
				return WorldSceneManager.IsLoadingComplete(m_Transform);
			}
			return false;
		}
		return true;
	}

	public override string OvertimeLog()
	{
		return StringTool.Format("SceneProgress:{0} WorldSceneLoadingComplete:{1}", m_Process, WorldSceneManager.IsLoadingComplete(m_Transform));
	}

	protected override void ResetTask()
	{
		m_Transform = null;
		m_Process = 0f;
		m_InitializationFailed = false;
	}

	private void ProcessDataEvent(float process)
	{
		m_Process = process;
		if (m_Process >= 1f)
		{
			WorldSceneManager.SetLoadReady();
		}
	}
}
