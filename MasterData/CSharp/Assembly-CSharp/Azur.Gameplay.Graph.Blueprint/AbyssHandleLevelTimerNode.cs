using Azur.Gameplay.Abyss;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayTimer;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("操作深渊计时器", 0)]
[Category("世界/深渊")]
[Description("操作深渊计时器，包括开启，暂停，增加回调等")]
public class AbyssHandleLevelTimerNode : WorldFlowNode
{
	[Name("计时模式", 0)]
	public EPlayTimerMode timerMode;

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
			VarList args = VarList.Get() < 1;
			AzurWorld.abyssMgr.DispatchEvent(EAbyssEvent.AbyssTimerOperate, args);
		}
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCommonDungeonTimerStop, OnDungeonTimerStop);
	}

	private void OnFlowInput(Flow flow)
	{
		VarList varList = VarList.Get() < (int)m_TimerOperateType.value;
		if (m_TimerOperateType.value == EPlayTimerOperate.Start && timerMode == EPlayTimerMode.None)
		{
			MJLog.LogError("深渊计时器配置有误,未设置计时模式!", ELogModule.Abyss);
			m_Out.Call(flow);
			return;
		}
		varList = varList < (int)timerMode;
		if (timerMode == EPlayTimerMode.CountDown)
		{
			varList = varList < (long)(1000 * AzurWorld.abyssMgr.GetLimitTime());
			varList = varList < (long)(1000 * warnTime?.value).GetValueOrDefault();
			varList = varList < tipKey?.value;
		}
		m_HasStarted = true;
		AzurWorld.abyssMgr.DispatchEvent(EAbyssEvent.AbyssTimerOperate, varList);
		m_Out.Call(flow);
	}

	private void OnDungeonTimerStop(EWorldEvent id, VarList args)
	{
		if (id == EWorldEvent.OnCommonDungeonTimerStop && m_HasStarted)
		{
			m_HasStarted = false;
			EPlayTimerMode ePlayTimerMode = (EPlayTimerMode)args.GetInt(0);
			long num = args.GetLong(1);
			if (timerMode == EPlayTimerMode.CountDown && ePlayTimerMode == EPlayTimerMode.CountDown && num >= AzurWorld.abyssMgr.GetLimitTime() * 1000)
			{
				m_CountDownStop?.Call(default);
			}
		}
	}
}
