using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayTimer;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("操作肉鸽计时器", 0)]
[Category("世界/肉鸽")]
[Description("操作计时器，包括开启、停止、暂停、重启")]
public class HandleRogueTimerNode : WorldFlowNode
{
	[Name("计时模式", 0)]
	public EPlayTimerMode timerMode;

	[Name("总时间", 0)]
	public BBParameter<int> totalTime;

	[Name("警告时间", 0)]
	public BBParameter<int> warnTime;

	[Name("提示字符key", 0)]
	public BBParameter<string> tipKey;

	private FlowOutput m_Out;

	private FlowOutput m_CountDownStop;

	private ValueInput<EPlayTimerOperate> m_TimerOperateType;

	private bool m_HasStarted;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_TimerOperateType = AddValueInput<EPlayTimerOperate>("OperateType");
		m_Out = AddFlowOutput("Out");
		if (timerMode == EPlayTimerMode.CountDown)
		{
			m_CountDownStop = AddFlowOutput("CountDownEnd");
		}
		AddValueOutput("timeNow", () => (!AzurWorld.rogueMgr.isInRogue) ? 0.0 : AzurWorld.rogueMgr.roomEntityData.nowTime);
	}

	protected override void OnStart()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCommonDungeonTimerStop, OnDungeonTimerStop);
	}

	protected override void OnStop()
	{
		if (m_HasStarted)
		{
			m_HasStarted = false;
			AzurWorld.PlayTimerManager.FreeTimer(EPlayTimerType.Rogue);
		}
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCommonDungeonTimerStop, OnDungeonTimerStop);
	}

	private void OnFlowInput(Flow flow)
	{
		BasePlayTimer timer = AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Rogue);
		if (timer == null && m_TimerOperateType.value != EPlayTimerOperate.Start)
		{
			return;
		}
		switch (m_TimerOperateType.value)
		{
		case EPlayTimerOperate.Start:
		{
			if (timerMode == EPlayTimerMode.None)
			{
				MJLog.LogError("肉鸽计时器配置有误,未设置计时模式!", ELogModule.Rogue);
				m_Out.Call(flow);
				return;
			}
			PlayTimerData playTimerData = ClassManager.Get<PlayTimerData>();
			playTimerData.mode = timerMode;
			playTimerData.totalTimeMS = totalTime.value * 1000;
			playTimerData.warnTimeMS = warnTime.value * 1000;
			playTimerData.tipLangKey = tipKey.value;
			AzurWorld.PlayTimerManager.FreeTimer(EPlayTimerType.Rogue);
			timer = AzurWorld.PlayTimerManager.CreateTimer(EPlayTimerType.Rogue, playTimerData);
			timer.Start(0L);
			m_HasStarted = true;
			break;
		}
		case EPlayTimerOperate.Stop:
			timer.Stop(0L);
			break;
		case EPlayTimerOperate.Pause:
			timer.Pause();
			break;
		case EPlayTimerOperate.Resume:
			timer.Resume();
			break;
		}
		m_Out.Call(flow);
	}

	private void OnDungeonTimerStop(EWorldEvent id, VarList args)
	{
		if (id == EWorldEvent.OnCommonDungeonTimerStop && m_HasStarted)
		{
			m_HasStarted = false;
			EPlayTimerMode ePlayTimerMode = (EPlayTimerMode)args.GetInt(0);
			long num = args.GetLong(1);
			if (timerMode == EPlayTimerMode.CountDown && ePlayTimerMode == EPlayTimerMode.CountDown && num >= totalTime.value * 1000)
			{
				m_CountDownStop?.Call(default);
			}
		}
	}
}
