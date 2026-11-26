using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("(通用)操作关卡计时器", 0)]
[Category("世界/通用/副本")]
[Description("(通用)操作关卡计时器，包括开启，暂停，增加回调等")]
public class CommonHandleLevelTimerNode : WorldFlowNode
{
	[Name("计时模式", 0)]
	public CommonDungeonTimer.ETimerMode timerMode;

	[Name("警告时间", 0)]
	public BBParameter<int> warnTime;

	[Name("提示字符key", 0)]
	public BBParameter<string> tipKey;

	private FlowOutput m_Out;

	private FlowOutput m_CountDownStop;

	private ValueInput<EDungeonTimerOperateType> m_TimerOperateType;

	private ValueInput<int> m_LimitTime;

	private bool m_HasStarted;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_TimerOperateType = AddValueInput<EDungeonTimerOperateType>("OperateType");
		m_LimitTime = AddValueInput<int>("LimitTime");
		m_Out = AddFlowOutput("Out");
		if (timerMode == CommonDungeonTimer.ETimerMode.CountDown)
		{
			m_CountDownStop = AddFlowOutput("CountDownEnd");
		}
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
			VarList varList = VarList.Get() < 1;
			graph.GraphDispatch(EGraphSendEventType.RefreshTimerOperateType, varList);
		}
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCommonDungeonTimerStop, OnDungeonTimerStop);
	}

	private void OnFlowInput(Flow flow)
	{
		VarList varList = VarList.Get() < (int)m_TimerOperateType.value;
		if (m_TimerOperateType.value == EDungeonTimerOperateType.Start && timerMode == CommonDungeonTimer.ETimerMode.None)
		{
			MJLog.LogError("计时器配置有误,未设置计时模式!");
			m_Out.Call(flow);
			return;
		}
		varList = varList < (int)timerMode;
		if (timerMode == CommonDungeonTimer.ETimerMode.CountDown)
		{
			varList = varList < (long)(1000 * m_LimitTime.value);
			varList = varList < (long)(1000 * warnTime?.value).GetValueOrDefault();
			varList = varList < tipKey?.value;
		}
		m_HasStarted = true;
		graph.GraphDispatch(EGraphSendEventType.RefreshTimerOperateType, varList);
		m_Out.Call(flow);
	}

	private void OnDungeonTimerStop(EWorldEvent id, VarList args)
	{
		if (id == EWorldEvent.OnCommonDungeonTimerStop && m_HasStarted)
		{
			m_HasStarted = false;
			CommonDungeonTimer.ETimerMode eTimerMode = (CommonDungeonTimer.ETimerMode)args.GetInt(0);
			long num = args.GetLong(1);
			if (timerMode == CommonDungeonTimer.ETimerMode.CountDown && eTimerMode == CommonDungeonTimer.ETimerMode.CountDown && num >= m_LimitTime.value * 1000)
			{
				m_CountDownStop?.Call(default);
			}
		}
	}
}
