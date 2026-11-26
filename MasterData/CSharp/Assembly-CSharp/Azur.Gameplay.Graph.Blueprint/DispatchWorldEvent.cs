using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("worldEvent触发 OnOperationBtnShow", 0)]
[Category("世界/通用/事件")]
[Description("worldEvent触发 bool  OnOperationBtnShow")]
public class DispatchWorldEvent : WorldFlowNode
{
	private FlowInput m_eventIn;

	private ValueInput<bool> arg;

	private ValueInput<bool> isAllSet;

	private Flow m_flow;

	private bool hadRun;

	protected override void RegisterPorts()
	{
		m_eventIn = AddFlowInput("eventIn", OnInputAdd);
		arg = AddValueInput<bool>("事件参数");
		isAllSet = AddValueInput<bool>("是否全部技能按钮都设置");
	}

	private void OnInputAdd(Flow f)
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnOperationBtnShow, VarList.Get() > arg.value > value: false > isAllSet.value);
		hadRun = true;
	}

	protected override void OnStop()
	{
		if (hadRun)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnOperationBtnShow, VarList.Get() > value: true > value: true > isAllSet.value);
		}
	}
}
