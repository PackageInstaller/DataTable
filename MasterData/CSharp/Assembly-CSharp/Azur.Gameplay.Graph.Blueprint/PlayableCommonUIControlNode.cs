using Azur.Gameplay.CommonCounter;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Gameplay.Manager.UIManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【玩法通用UI】通用玩法UI控制", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("控制玩法通用UI表现,这是一个集成控制节点,如果需要精细控制各UI功能,分别使用\n计数器UI:\"【玩法通用UI】控制玩法计数器\"计时器UI:\"【玩法通用UI】控制玩法计时器\"开始结束UI动画:\"【玩法通用UI】播放玩法开始/结束\"")]
public class PlayableCommonUIControlNode : BasePlayableFlowNode
{
	[Name("是否播放开始动画", 0)]
	public bool playStartAnim;

	[ShowIf("m_PlayStartAnimEditor", 1, false)]
	[Name("开始动画类型", 0)]
	public ChallengeConst.EChallengeStartPageType startAnimType;

	[Name("是否播放结束动画", 0)]
	[ShowIf("m_IsCountDownMode", 1, false)]
	[GatherPortsCallback]
	public bool playSettleAnim;

	[Name("玩法结算动画是否成功", 0)]
	private ValueInput<bool> m_IsEndAnimSuccess;

	[GatherPortsCallback]
	[Name("计时器模式", 0)]
	public EPlayTimerMode timerMode;

	[ShowIf("m_IsCountDownMode", 1, false)]
	[Name("倒计时时间", 0)]
	public BBParameter<float> timeLimit;

	[ShowIf("m_IsCountDownMode", 1, false)]
	[Name("警戒线时间", 0)]
	public BBParameter<float> deadLineTime;

	[GatherPortsCallback]
	[Name("启用计数", 0)]
	public bool enableCounter;

	[ShowIf("m_EnableCounterEditor", 1, false)]
	[Name("计数值", 0)]
	public BBParameter<int> counterValue;

	[ShowIf("m_EnableCounterEditor", 1, false)]
	[Name("是否用新CounterUI", 0)]
	public BBParameter<bool> isNewCounterUI;

	[GatherPortsCallback]
	[Name("启用计数目标值", 0)]
	public bool enableCounterTarget;

	[ShowIf("m_EnableCounterTargetEditor", 1, false)]
	[Name("计数目标值", 0)]
	public BBParameter<int> targetValue;

	[ShowIf("m_EnableCounterTargetEditor", 1, false)]
	[Name("到达目标值后自动停止计时", 0)]
	public BBParameter<bool> autoStopTimerWhenReachTarget;

	[ShowIf("m_EnableCounterEditor", 1, false)]
	[Name("启用连击", 0)]
	public bool enableCombo;

	[ShowIf("m_EnableComboEditor", 1, false)]
	[Name("连击中断间隔(s)", 0)]
	public BBParameter<float> comboInterval;

	private FlowOutput m_OnTimerStart;

	private FlowOutput m_OnTimerStop;

	private FlowOutput m_OnTimerCountdownFinish;

	private FlowOutput m_OnReachTarget;

	private PlayableTimerComponent m_TimerComp;

	private PlayableCounterComponent m_CounterComp;

	private int m_StartAnimTimerId;

	protected override void RegisterPorts()
	{
		if ((timerMode == EPlayTimerMode.CountDown || timerMode == EPlayTimerMode.Timer_CountDown) && playSettleAnim)
		{
			m_IsEndAnimSuccess = AddValueInput<bool>("玩法结算动画是否成功");
		}
		m_OnTimerStart = AddFlowOutput("计时开始时");
		m_OnTimerStop = AddFlowOutput("计时结束时");
		if (timerMode == EPlayTimerMode.CountDown || timerMode == EPlayTimerMode.Timer_CountDown)
		{
			m_OnTimerCountdownFinish = AddFlowOutput("倒计时时间耗尽时");
		}
		if (enableCounter)
		{
			m_OnReachTarget = AddFlowOutput("达到目标值");
		}
		AddFlowInput("开始", OnStartFlow);
		AddFlowInput("停止", OnStopFlow);
	}

	private void OnStartFlow(Flow flow)
	{
		if (m_StartAnimTimerId <= 0 && InitUIComponents() && !m_TimerComp.timer.hasStarted)
		{
			if (playStartAnim)
			{
				PlayStartAnim();
				m_StartAnimTimerId = AzurWorld.Instance.worldTimer.Once(OnStartAnimTimerStop, (startAnimType == ChallengeConst.EChallengeStartPageType.StartOnly) ? 0.5f : 4f);
			}
			else
			{
				StartTimer();
			}
			if (enableCounter)
			{
				InitCounter();
			}
		}
	}

	private bool InitUIComponents()
	{
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			MJLog.LogError("通用玩法UI控制 节点只能使用在玩法蓝图上,初始化失败,graph:{0}", graph, ELogModule.Graph);
			return false;
		}
		m_TimerComp = playable.GetComponent<PlayableTimerComponent>();
		if (m_TimerComp == null)
		{
			m_TimerComp = playable.AddComponent<PlayableTimerComponent>();
		}
		if (m_TimerComp?.timer == null)
		{
			return false;
		}
		m_TimerComp.RegisterOnTimerStart(OnTimerStart);
		m_TimerComp.RegisterOnCountdownFinish(OnTimerCountdownFinish);
		m_TimerComp.RegisterOnTimerStop(OnTimerStop);
		if (!enableCounter)
		{
			return true;
		}
		m_CounterComp = playable.GetComponent<PlayableCounterComponent>();
		if (m_CounterComp == null)
		{
			m_CounterComp = playable.AddComponent<PlayableCounterComponent>();
		}
		if (m_CounterComp == null)
		{
			return false;
		}
		if (m_OnReachTarget.isConnected)
		{
			m_CounterComp.RegisterOnCounterReachTarget(OnCounterReachTarget);
		}
		return true;
	}

	private void OnStopFlow(Flow flow)
	{
		m_TimerComp?.StopTimer();
	}

	private void PlayStartAnim()
	{
		Playable?.AddComponent<PlayableChallengeStartComponent>()?.ShowChallengeStart((int)startAnimType);
	}

	private void PlaySettleAnim()
	{
		Playable?.AddComponent<PlayableChallengeResultComponent>()?.ShowChallengeResult(m_IsEndAnimSuccess.value);
	}

	private void OnStartAnimTimerStop(float _)
	{
		m_StartAnimTimerId = 0;
		StartTimer();
	}

	private void StartTimer()
	{
		if (m_TimerComp != null)
		{
			m_TimerComp.InitTimer(timerMode, timeLimit?.value ?? 0f, deadLineTime?.value ?? 0f);
			m_TimerComp.StartTimer();
		}
	}

	protected override void OnStop()
	{
		if (m_TimerComp != null)
		{
			m_TimerComp.UnregisterOnTimerStart(OnTimerStart);
			m_TimerComp.UnregisterOnTimerStop(OnTimerStop);
		}
		if (m_StartAnimTimerId > 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_StartAnimTimerId);
			m_StartAnimTimerId = 0;
		}
		if (enableCombo)
		{
			m_CounterComp?.UnregisterOnCounterReachTarget(OnCounterReachTarget);
		}
		if (playSettleAnim)
		{
			UIManager.Close(UIPageName.pageChallengeResult);
		}
		m_TimerComp = null;
		m_CounterComp = null;
	}

	private void OnTimerStart()
	{
		if (enableCounter)
		{
			m_CounterComp?.SetCounterUIVisible(visible: true);
		}
		m_OnTimerStart.Call(default);
	}

	private void OnTimerCountdownFinish()
	{
		m_OnTimerCountdownFinish.Call(default);
	}

	private void OnTimerStop(float stopTime)
	{
		m_TimerComp?.SetTimerUIVisible(visible: false);
		if (enableCounter)
		{
			m_CounterComp?.SetCounterUIVisible(visible: false);
		}
		if (playSettleAnim)
		{
			PlaySettleAnim();
		}
		m_OnTimerStop.Call(default);
	}

	private void OnCounterReachTarget()
	{
		BBParameter<bool> bBParameter = autoStopTimerWhenReachTarget;
		if (bBParameter != null && bBParameter.value)
		{
			m_TimerComp?.StopTimer();
		}
		m_OnReachTarget.Call(default);
	}

	private void InitCounter()
	{
		if (m_CounterComp == null)
		{
			return;
		}
		PlayableCommonCounter counter = m_CounterComp.counter;
		if (counter != null && counter.hasInitialized)
		{
			m_CounterComp.SetCounterValue(counterValue.value);
			return;
		}
		string bindBlueprintParamName = null;
		BBParameter<int> bBParameter = counterValue;
		if (bBParameter != null && bBParameter.useBlackboard)
		{
			bindBlueprintParamName = counterValue.name;
		}
		EPlayableCommonCounterMode ePlayableCommonCounterMode = EPlayableCommonCounterMode.Current;
		if (enableCounterTarget)
		{
			ePlayableCommonCounterMode |= EPlayableCommonCounterMode.Target;
		}
		if (enableCombo)
		{
			ePlayableCommonCounterMode |= EPlayableCommonCounterMode.Combo;
		}
		m_CounterComp.InitCounter(counterValue.value, targetValue.value, 0, 0, 0, ePlayableCommonCounterMode, comboInterval.value, null, isNewCounterUI.value, bindBlueprintParamName);
	}
}
