using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayTimer;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用操作玩法计时器", 0)]
[Category("世界/副本")]
[Description("操作计时器，包括开启，暂停，增加回调等")]
public class PlayTimerGraphNode : FlowNode
{
	private ValueInput<EPlayTimerType> m_TypeInput;

	private ValueInput<EPlayTimerOperate> m_OperateInput;

	private ValueInput<bool> isCountDown;

	private FlowOutput m_Out;

	[Name("计时模式", 0)]
	public EPlayTimerMode mode;

	[Name("总时间", 0)]
	public BBParameter<int> totalTime;

	[Name("警告时间", 0)]
	public BBParameter<int> warnTime;

	[Name("准备时间", 0)]
	public BBParameter<int> readyTime;

	[Name("提示文本语言包", 0)]
	public BBParameter<string> tipLang;

	protected override void RegisterPorts()
	{
		m_TypeInput = AddValueInput<EPlayTimerType>("玩法类型");
		m_OperateInput = AddValueInput<EPlayTimerOperate>("操作类型");
		isCountDown = AddValueInput<bool>("是否倒计时(仅传入有效,否则取【计时模式】)");
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		AddValueOutput("当前运行时间", () => AzurWorld.PlayTimerManager.GetTimer(m_TypeInput.value)?.runningTimeMS ?? 0);
	}

	private void OnFlowInput(Flow flow)
	{
		BasePlayTimer basePlayTimer = AzurWorld.PlayTimerManager.GetTimer(m_TypeInput.value);
		if (basePlayTimer == null && m_OperateInput.value != EPlayTimerOperate.Start)
		{
			MJLog.LogError("找不到已开始的副本计时组件，无法进行{0}操作！", m_OperateInput.value.ToString());
			m_Out.Call(flow);
			return;
		}
		if (basePlayTimer == null)
		{
			PlayTimerData playTimerData = ClassManager.Get<PlayTimerData>();
			if (!isCountDown.isConnected)
			{
				playTimerData.mode = mode;
			}
			else
			{
				playTimerData.mode = ((!isCountDown.value) ? EPlayTimerMode.Normal : EPlayTimerMode.CountDown);
			}
			playTimerData.totalTimeMS = totalTime.value * 1000;
			playTimerData.warnTimeMS = warnTime.value * 1000;
			playTimerData.readyTimeMS = (readyTime?.value ?? 0) * 1000;
			playTimerData.tipLangKey = tipLang?.value;
			basePlayTimer = AzurWorld.PlayTimerManager.CreateTimer(m_TypeInput.value, playTimerData);
		}
		switch (m_OperateInput.value)
		{
		case EPlayTimerOperate.Start:
			basePlayTimer.Start(0L);
			break;
		case EPlayTimerOperate.Stop:
			basePlayTimer.Stop(0L);
			break;
		case EPlayTimerOperate.Pause:
			basePlayTimer.Pause();
			break;
		case EPlayTimerOperate.Resume:
			basePlayTimer.Resume();
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		m_Out.Call(flow);
	}
}
