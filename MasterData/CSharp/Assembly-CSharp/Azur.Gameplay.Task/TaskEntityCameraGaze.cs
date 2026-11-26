using Cinemachine;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskEntityCameraGaze : TaskEntityWorldCameraInterruptBase
{
	private bool m_GazeStarted;

	private bool m_FlowEnded;

	protected override bool IsWorldCameraFlowActive
	{
		get
		{
			if (m_GazeStarted)
			{
				return !m_FlowEnded;
			}
			return false;
		}
	}

	protected override bool ShouldSuspendInsteadOfPause(string pageName)
	{
		switch (pageName)
		{
		default:
			return pageName == "pageRogueArtifactShop";
		case "pageMainMenu":
		case "pageMainMenuBgChange":
		case "pagePamiMailbox":
		case "pageKiboDuelAreaLevel":
		case "PageRogueInsideDialogue":
			return true;
		}
	}

	protected override void OnWorldCameraFlowInterrupted()
	{
		if (IsWorldCameraFlowActive)
		{
			AzurWorld.WorldCameraMgr.EndTaskCameraGazeForced(0f, CinemachineBlendDefinition.Style.Cut, OnGazeFlowComplete);
		}
	}

	public override void Execute()
	{
		base.Execute();
		TaskCameraGazeData contentData = GetContentData<TaskCameraGazeData>();
		if (contentData == null)
		{
			FinishNode();
			return;
		}
		if (AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount())
		{
			FinishNode();
			return;
		}
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			FinishNode();
			return;
		}
		if (AzurWorld.StoryMgr != null && AzurWorld.StoryMgr.IsPlaying)
		{
			FinishNode();
			return;
		}
		RegisterWorldCameraInterruptListeners();
		StartGazeInternal(contentData);
	}

	private void FinishNode()
	{
		if (!m_FlowEnded)
		{
			m_FlowEnded = true;
			CleanupWorldCameraPausePages();
			StepOver();
			Complate();
		}
	}

	private void StartGazeInternal(TaskCameraGazeData data)
	{
		if (!m_GazeStarted && !m_FlowEnded)
		{
			if (AzurWorld.StoryMgr != null && AzurWorld.StoryMgr.IsPlaying)
			{
				FinishNode();
				return;
			}
			m_GazeStarted = true;
			AzurWorld.WorldCameraMgr.BeginTaskCameraGaze(data, m_taskId, m_taskCore, OnGazeFlowComplete);
		}
	}

	private void OnGazeFlowComplete()
	{
		FinishNode();
	}

	public override void Delete()
	{
		CleanupWorldCameraInterruptState();
		if (m_GazeStarted && !m_FlowEnded)
		{
			AzurWorld.WorldCameraMgr.EndTaskCameraGazeForced();
		}
		m_GazeStarted = false;
		m_FlowEnded = false;
		base.Delete();
	}
}
