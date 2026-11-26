using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("玩法阶段变化时", 0)]
[Category("世界/玩法流程")]
[Description("玩法阶段变化时触发")]
public class OnPlayableStageChangeNode : BasePlayableStageNode
{
	private FlowOutput m_OnEnter;

	private FlowOutput m_OnExit;

	private FlowOutput m_OnSkip;

	private bool m_ExitByTimeOut;

	private bool m_ExitByReset;

	private bool m_HasRegisterStageCb;

	private bool m_HasRegisterStageControllerCb;

	protected override void RegisterPorts()
	{
		m_OnEnter = AddFlowOutput("进入时");
		m_OnExit = AddFlowOutput("退出时");
		m_OnSkip = AddFlowOutput("被跳过时");
		AddValueOutput("因超时而退出", () => m_ExitByTimeOut);
		AddValueOutput("因重置而退出", () => m_ExitByReset);
	}

	protected override void OnStart()
	{
		base.OnStart();
		RegisterStageEventCallbacks();
	}

	protected override void OnStop()
	{
		base.OnStop();
		UnregisterStageEventCallbacks();
	}

	private void OnPlayableStageChanged(PlayableStage curStage, PlayableStage prevStage)
	{
		if (selectMode == EStageSelectMode.StageType && targetId != null)
		{
			int value = targetId.value;
			if (prevStage != null && prevStage.stageType == value)
			{
				m_OnExit.Call(default);
			}
			if (curStage != null && curStage.stageType == value)
			{
				m_OnEnter.Call(default);
			}
		}
	}

	private void OnPlayableStageSkipped(PlayableStage curStage)
	{
		if (selectMode == EStageSelectMode.StageType && targetId != null)
		{
			int value = targetId.value;
			if (curStage != null && curStage.stageType == value)
			{
				m_OnSkip.Call(default);
			}
		}
	}

	private void OnPlayableStageEnter(PlayableStage curStage, PlayableStage prevStage, bool isEnterOnStart)
	{
		if (selectMode == EStageSelectMode.StageId)
		{
			m_OnEnter.Call(default);
		}
	}

	private void OnPlayableStageExit(PlayableStage curStage, EStageExitReason exitReason)
	{
		if (selectMode == EStageSelectMode.StageId)
		{
			if (exitReason == EStageExitReason.TimeOut)
			{
				m_ExitByTimeOut = true;
			}
			if (exitReason == EStageExitReason.Framework)
			{
				m_ExitByReset = true;
			}
			m_OnExit.Call(default);
		}
	}

	private void OnPlayableStageSkip(PlayableStage curStage)
	{
		if (selectMode == EStageSelectMode.StageId)
		{
			m_OnSkip.Call(default);
		}
	}

	private void RegisterStageEventCallbacks()
	{
		if (selectMode == EStageSelectMode.StageType)
		{
			PlayableStageController component = Playable.GetComponent<PlayableStageController>();
			if (component != null)
			{
				component.ListenOnStageChangedEvent(OnPlayableStageChanged);
				component.ListenOnStageSkippedEvent(OnPlayableStageSkipped);
				m_HasRegisterStageControllerCb = true;
			}
		}
		else if (selectMode == EStageSelectMode.StageId)
		{
			PlayableStage playableStage = GetPlayableStage();
			if (playableStage != null)
			{
				playableStage.ListenStageEnterEvent(OnPlayableStageEnter);
				playableStage.ListenStageExitEvent(OnPlayableStageExit);
				playableStage.ListenStageSkipEvent(OnPlayableStageSkip);
				m_HasRegisterStageCb = true;
			}
		}
	}

	private void UnregisterStageEventCallbacks()
	{
		if (m_HasRegisterStageControllerCb)
		{
			m_HasRegisterStageControllerCb = false;
			PlayableStageController component = Playable.GetComponent<PlayableStageController>();
			if (component != null)
			{
				component.CancelOnStageChangedEvent(OnPlayableStageChanged);
				component.CancelOnStageSkippedEvent(OnPlayableStageSkipped);
			}
		}
		if (m_HasRegisterStageCb)
		{
			m_HasRegisterStageCb = false;
			PlayableStage playableStage = GetPlayableStage();
			if (playableStage != null)
			{
				playableStage.CancelStageEnterEvent(OnPlayableStageEnter);
				playableStage.CancelStageExitEvent(OnPlayableStageExit);
				playableStage.CancelStageSkipEvent(OnPlayableStageSkip);
			}
		}
	}
}
