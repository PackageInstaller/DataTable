using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置AOI位置刷新", 0)]
[Category("世界/通用/entity")]
[Description("【这是一个技术节点,如果不确认这个节点的实际功能,请先询问程序】\n根据EntityHandle设置是否持续刷新AOI位置。移动或跟随对象应在开始移动前开启，确保恢复AOI前已更新位置。")]
public class SetAOIRefreshPos : WorldFlowNode
{
	private ValueInput<EntityHandle> m_Entity;

	private ValueInput<bool> m_NeedRefreshPos;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		m_Entity = AddValueInput<EntityHandle>("Entity");
		m_NeedRefreshPos = AddValueInput<bool>("刷新位置");
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		Entity entity = m_Entity.value?.entity;
		if (entity != null)
		{
			AzurWorld.AOI.SetNeedRefreshPos(entity, m_NeedRefreshPos.value);
		}
		m_Out.Call(flow);
	}
}
