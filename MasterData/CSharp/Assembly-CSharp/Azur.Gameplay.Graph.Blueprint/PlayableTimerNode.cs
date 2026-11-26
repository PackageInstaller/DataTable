using Azur.Gameplay.PlayTimer;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【玩法通用UI】控制玩法计时器", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("控制玩法计时器,开始,结束或中断。支持按已用时间输出奖励档位(1/2/3)")]
public class PlayableTimerNode : BasePlayableFlowNode
{
	[GatherPortsCallback]
	[Name("计时器模式", 0)]
	public EPlayTimerMode mode;

	[ShowIf("m_IsCountDownMode", 1, false)]
	[Name("倒计时时间", 0)]
	public BBParameter<float> timeLimit;

	[ShowIf("m_HasCountdownWarning", 1, false)]
	[Name("警戒线时间", 0)]
	public BBParameter<float> deadLineTime;

	[ShowIf("m_HasCountdownWarning", 1, false)]
	[Name("提示文字key", 0)]
	public BBParameter<string> startTipKey;

	[Name("启用档位转换", 0)]
	[Description("勾选后，计时结束时根据已用时间输出奖励档位(1/2/3)，3为最高档(用时最少)")]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public bool enableScoreConversion;

	[ShowIf("enableScoreConversion", 1, false)]
	[Name("三档时间(秒)", 0)]
	[Description("已用时间 ≤ 此值为3档(最高档，用时最少)")]
	[MinValue(0)]
	public BBParameter<float> tier3Time = new BBParameter<float>
	{
		value = 20f
	};

	[ShowIf("enableScoreConversion", 1, false)]
	[Name("二档时间(秒)", 0)]
	[Description("已用时间 ≤ 此值为2档")]
	[MinValue(0)]
	public BBParameter<float> tier2Time = new BBParameter<float>
	{
		value = 40f
	};

	[ShowIf("enableScoreConversion", 1, false)]
	[Name("一档时间(秒)", 0)]
	[Description("已用时间超过二档时间则为1档(最低档)")]
	[MinValue(0)]
	public BBParameter<float> tier1Time = new BBParameter<float>
	{
		value = 60f
	};

	private FlowInput m_Start;

	private FlowOutput m_OnTimerStop;

	private FlowOutput m_OnTimerStart;

	private int m_RewardTier;

	protected override void RegisterPorts()
	{
		m_Start = AddFlowInput("Start", OnStartInput);
		AddFlowInput("Stop", OnStopInput);
		AddFlowInput("Interrupt", OnInterruptInput);
		m_OnTimerStart = AddFlowOutput("计时开始时");
		m_OnTimerStop = null;
		if (mode.IsCountDown() || mode == EPlayTimerMode.Timer)
		{
			m_OnTimerStop = AddFlowOutput("计时结束时");
		}
		if (enableScoreConversion)
		{
			AddValueOutput("奖励档位", () => m_RewardTier);
		}
	}

	protected override void OnStart()
	{
	}

	protected override void OnStop()
	{
		PlayableTimerComponent playableTimerComponent = Playable?.GetComponent<PlayableTimerComponent>();
		if (playableTimerComponent != null)
		{
			playableTimerComponent.UnregisterOnTimerStart(OnTimerStart);
			playableTimerComponent.UnregisterOnTimerStop(OnTimerStop);
		}
	}

	private void OnStartInput(Flow f)
	{
		PlayableUnit playable = Playable;
		if (playable != null)
		{
			PlayableTimerComponent playableTimerComponent = playable.GetComponent<PlayableTimerComponent>() ?? playable.AddComponent<PlayableTimerComponent>();
			if (playableTimerComponent != null)
			{
				RegisterTimerCallbacks(playableTimerComponent);
				playableTimerComponent.InitTimer(mode, timeLimit?.value ?? 0f, deadLineTime?.value ?? 0f, startTipKey?.value);
				playableTimerComponent.StartTimer();
			}
		}
	}

	private void RegisterTimerCallbacks(PlayableTimerComponent timerComp)
	{
		if (timerComp != null)
		{
			FlowOutput onTimerStart = m_OnTimerStart;
			if (onTimerStart != null && onTimerStart.isConnected)
			{
				timerComp.RegisterOnTimerStart(OnTimerStart);
			}
			FlowOutput onTimerStop = m_OnTimerStop;
			if (onTimerStop != null && onTimerStop.isConnected)
			{
				timerComp.RegisterOnTimerStop(OnTimerStop);
			}
		}
	}

	private void OnStopInput(Flow f)
	{
		PlayableTimerComponent playableTimerComponent = Playable?.GetComponent<PlayableTimerComponent>();
		if (playableTimerComponent != null)
		{
			playableTimerComponent.SetTimerUIVisible(visible: false);
			playableTimerComponent.StopTimer();
		}
	}

	private void OnInterruptInput(Flow f)
	{
		Playable?.GetComponent<PlayableTimerComponent>()?.InterruptTimer();
	}

	private void OnTimerStart()
	{
		m_OnTimerStart.Call(default);
	}

	private void OnTimerStop(float stopTime)
	{
		Playable?.GetComponent<PlayableTimerComponent>()?.SetTimerUIVisible(visible: false);
		if (enableScoreConversion)
		{
			float num = tier3Time?.value ?? 20f;
			float num2 = tier2Time?.value ?? 40f;
			if (stopTime <= num)
			{
				m_RewardTier = 3;
			}
			else if (stopTime <= num2)
			{
				m_RewardTier = 2;
			}
			else
			{
				m_RewardTier = 1;
			}
		}
		m_OnTimerStop.Call(default);
	}
}
