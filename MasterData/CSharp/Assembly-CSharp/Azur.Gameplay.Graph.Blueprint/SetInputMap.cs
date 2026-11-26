using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用 设置输入 Input map", 0)]
[Category("世界/通用")]
[Description("设置 input map, 注意退出玩法时恢复")]
public class SetInputMap : WorldFlowNode
{
	private FlowOutput m_Output;

	private ValueInput<EInputMapType> m_InputMapType;

	protected override void RegisterPorts()
	{
		AddFlowInput("切换输入", SwitchInputMap);
		m_Output = AddFlowOutput("out");
		m_InputMapType = AddValueInput<EInputMapType>("输入类型");
		AddValueOutput("当前InputMap", GetCurInputMapType);
	}

	private void SwitchInputMap(Flow flow)
	{
		InputManager.SetInputmap(m_InputMapType.value, enableUI: true);
		m_Output.Call(flow);
	}

	private EInputMapType GetCurInputMapType()
	{
		return InputManager.currentInputMapType;
	}
}
