using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("通用玩法 设置Entity显隐/显示隐藏", 0)]
[Category("世界/通用/entity")]
[Description("设置Entity显隐/显示隐藏")]
public class SetEntityVisible : WorldFlowNode
{
	[Name("隐藏原因", 0)]
	public EEntityHideSource reason = EEntityHideSource.BluePrintCommon;

	private FlowOutput m_Output;

	private ValueInput<EntityHandle> m_Entity;

	private ValueInput<bool> m_IsVisible;

	private ValueInput<bool> m_IsMesh;

	private ValueInput<bool> m_IsLogic;

	protected override void RegisterPorts()
	{
		m_Entity = AddValueInput<EntityHandle>("entity");
		m_IsVisible = AddValueInput<bool>("可见性");
		m_IsMesh = AddValueInput<bool>("隐藏visible");
		m_IsLogic = AddValueInput<bool>("隐藏Logic");
		AddFlowInput("in", Input);
		m_Output = AddFlowOutput("out");
	}

	private void Input(Flow flow)
	{
		Entity entity = ((m_Entity != null && m_Entity.value != null) ? m_Entity.value.entity : graph.entity?.entity);
		if (entity == null)
		{
			m_Output.Call(flow);
			return;
		}
		ValueInput<bool> isMesh = m_IsMesh;
		if (isMesh != null && isMesh.value)
		{
			AzurWorld.visbleMgr.SetEntityVisibleForPlayableRender(m_IsVisible.value, entity.data.entityId);
		}
		isMesh = m_IsLogic;
		if (isMesh != null && isMesh.value)
		{
			AzurWorld.visbleMgr.SetEntityVisibleForPlayableLogic(m_IsVisible.value, entity.data.entityId);
		}
		isMesh = m_IsMesh;
		if (isMesh != null && !isMesh.value)
		{
			isMesh = m_IsLogic;
			if (isMesh != null && !isMesh.value)
			{
				AzurWorld.visbleMgr.SetEntityVisibleForPlayableRender(m_IsVisible.value, entity.data.entityId);
				AzurWorld.visbleMgr.SetEntityVisibleForPlayableLogic(m_IsVisible.value, entity.data.entityId);
			}
		}
		m_Output.Call(flow);
	}
}
