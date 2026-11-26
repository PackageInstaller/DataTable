using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("开关hud距离隐藏", 0)]
[Category("世界/通用/UI")]
[Description("开关Hud距离隐藏逻辑")]
public class HUDDistanceHideHandle : WorldFlowNode
{
	private FlowOutput m_Output;

	private ValueInput<bool> m_IsDisable;

	private ValueInput<EntityHandle> m_Entity;

	private bool m_HandleSuccess;

	private ValueOutput<bool> m_Success;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Output = AddFlowOutput("Out");
		m_IsDisable = AddValueInput<bool>("是否关闭距离隐藏");
		m_Entity = AddValueInput<EntityHandle>("entity");
		m_Success = AddValueOutput("Success", () => m_HandleSuccess);
	}

	private void OnFlowInput(Flow flow)
	{
		m_HandleSuccess = false;
		EntityHandle value = m_Entity.value;
		if (value == null)
		{
			value = graph.entity;
		}
		if (value == null)
		{
			m_Output.Call(flow);
			return;
		}
		using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("disable", m_IsDisable.value);
		value.entity.Transmit(ETransmitType.HandleHUDAOIHide, commonArgs);
		m_HandleSuccess = true;
		m_Output.Call(flow);
	}
}
