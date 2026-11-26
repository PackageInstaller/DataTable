using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("体力宝箱创建演出完成", 0)]
[Category("世界/通用/事件")]
[Description("派发 OnStaminaChestSpawnComplete 触发 CreateBoxEntity；蓝图 Out 可继续，attachGo 在图自然结束后销毁")]
public class CompleteStaminaChestSpawn : WorldFlowNode
{
	private FlowOutput m_Out;

	private ValueInput<int> m_BoxId;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		m_BoxId = AddValueInput<int>("boxId");
	}

	private void OnFlowInput(Flow flow)
	{
		int value = m_BoxId.value;
		VarList varList = VarList.Get();
		varList.AddInt(value);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnStaminaChestSpawnComplete, varList);
		m_Out.Call(flow);
	}
}
