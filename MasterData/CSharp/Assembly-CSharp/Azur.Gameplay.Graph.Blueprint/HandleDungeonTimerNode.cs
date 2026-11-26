using Azur.Gameplay.Log;
using Azur.Gameplay.PlayTimer;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("操作副本计时器", 0)]
[Category("世界/副本")]
[Description("操作计时器，包括开启，暂停，增加回调等")]
public class HandleDungeonTimerNode : WorldFlowNode
{
	private FlowOutput m_Out;

	private ValueInput<EPlayTimerOperate> m_TimerOperateType;

	[Name("计时模式", 0)]
	public EPlayTimerMode timerMode;

	[Name("总时间", 0)]
	public BBParameter<int> totalTime;

	[Name("警告时间", 0)]
	public BBParameter<int> warnTime;

	[Name("提示字符key", 0)]
	public BBParameter<string> tipKey;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_TimerOperateType = AddValueInput<EPlayTimerOperate>("OperateType");
		m_Out = AddFlowOutput("Out");
		AddValueOutput("timeNow", (ValueHandler<double>)(() => AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Dungeon)?.runningTimeMS ?? 0), "");
	}

	private void OnFlowInput(Flow flow)
	{
		BasePlayTimer basePlayTimer = AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Dungeon);
		if (basePlayTimer == null && m_TimerOperateType.value != EPlayTimerOperate.Start)
		{
			MJLog.LogError("找不到已开始的副本计时组件，无法进行{0}操作！", m_TimerOperateType.value.ToString());
			m_Out.Call(flow);
			return;
		}
		if (basePlayTimer == null)
		{
			PlayTimerData playTimerData = ClassManager.Get<PlayTimerData>();
			playTimerData.mode = timerMode;
			playTimerData.totalTimeMS = totalTime.value * 1000;
			playTimerData.warnTimeMS = warnTime.value * 1000;
			basePlayTimer = AzurWorld.PlayTimerManager.CreateTimer(EPlayTimerType.Dungeon, playTimerData);
		}
		switch (m_TimerOperateType.value)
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
			MJLog.LogError("无效的计时器操作类型：{0}", m_TimerOperateType.value, ELogModule.Dungeon);
			break;
		}
		m_Out.Call(flow);
	}
}
