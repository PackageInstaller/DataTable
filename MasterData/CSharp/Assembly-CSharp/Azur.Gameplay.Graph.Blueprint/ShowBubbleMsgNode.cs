using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("显示气泡文字", 0)]
[Category("世界/通用/UI")]
[Description("显示气泡文字")]
public class ShowBubbleMsgNode : WorldFlowNode
{
	private EntityInput<EntityHandle> m_Entity;

	private ValueInput<int> m_TextId;

	private ValueInput<float> m_Duration;

	private ValueInput<bool> m_ForcedOverride;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		m_Entity = AddEntityInput<EntityHandle>("Entity");
		m_TextId = AddValueInput<int>("TextId");
		m_Duration = AddValueInput<float>("持续时间");
		m_ForcedOverride = AddValueInput<bool>("强制覆盖当前显示");
		AddFlowInput("In", In);
		m_Out = AddFlowOutput("Out");
	}

	private void In(Flow f)
	{
		WorldHelper.ShowBubbleMsg(m_Entity.value, m_TextId.value, m_Duration.value, 20013, m_ForcedOverride.value);
		m_Out.Call(f);
	}
}
