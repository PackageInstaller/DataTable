using Azur.Gameplay.WorldPlayable.RotateLight;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint.RotateLight;

[Color("007979")]
[Name("旋转光线机关 外部激活底座", 0)]
[Category("世界/玩法")]
[Description("")]
public class RotateLightOp_ActiveBaseExternal : BasePlayableFlowNode
{
	private FlowOutput m_Out;

	private ValueInput<int> m_BaseId;

	private RotateLightModule m_Module;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowIn);
		m_Out = AddFlowOutput("Out");
		m_BaseId = AddValueInput<int>("要激活的底座id");
	}

	private void OnFlowIn(Flow f)
	{
		if (m_Module == null)
		{
			m_Module = GetOrAddModule<RotateLightModule>();
		}
		m_Module?.SetBaseStateExternal(m_BaseId.value, EBaseState.Active);
		m_Out.Call(f);
	}
}
