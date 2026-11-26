using Azur.Gameplay.Core.Misc;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class ReloadSceneTask : FlowTask
{
	private Transform m_Transform;

	private float m_Progress;

	private bool m_IsLoaded;

	private bool m_InitializationFailed;

	protected override void OnStart()
	{
		m_IsLoaded = false;
		m_Progress = 0f;
		m_InitializationFailed = false;
		if (!AzurWorld.positionMgr.TryGetSceneLoadBirthSnapshotForCamera(out var snapshot))
		{
			m_InitializationFailed = true;
			return;
		}
		CameraManager.PlayCreateVirtualPoint(snapshot.position, snapshot.rotation.eulerAngles);
		AzurWorld.positionMgr.SetTransferPoint(snapshot.position, snapshot.rotation.eulerAngles);
		m_Transform = AzurWorld.positionMgr.GetTransferBindPoint();
		Singleton<WorldSceneManager>.Instance.PrepareFlow(TransitionType.ReloadScene, m_Transform, ProcessDataEvent);
		Singleton<WorldSceneManager>.Instance.StartFlow(TransitionType.ReloadScene, null);
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnEnd()
	{
		AzurWorld.positionMgr.ClearTransferPoint();
		m_Transform = null;
	}

	public override float GetTaskProgress()
	{
		return m_Progress;
	}

	public override bool IsTaskComplete()
	{
		if (!m_InitializationFailed)
		{
			if (m_Progress >= 1f && m_Transform != null)
			{
				return WorldSceneManager.IsLoadingComplete(m_Transform);
			}
			return false;
		}
		return true;
	}

	public override string OvertimeLog()
	{
		return StringTool.Format("SceneProgress:{0} TracePointValid:{1} WorldSceneLoadingComplete:{2}", m_Progress, m_Transform != null, m_Transform != null && WorldSceneManager.IsLoadingComplete(m_Transform));
	}

	protected override void ResetTask()
	{
		m_Progress = 0f;
		m_IsLoaded = false;
		m_Transform = null;
		m_InitializationFailed = false;
	}

	private void ProcessDataEvent(float process)
	{
		m_Progress = process;
		if (m_Progress >= 1f && !m_IsLoaded)
		{
			m_IsLoaded = true;
			WorldSceneManager.SetLoadReady();
			GameFlow.flowEvent.Dispatch(EGameFlowEvent.ScenePrepared);
		}
	}
}
