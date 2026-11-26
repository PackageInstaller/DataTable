using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Entity交互 显示或隐藏", 0)]
[Category("WorldNodes/Functions/Entity")]
[Description("显示或隐藏 entity对象的交互按钮，可选择在组件不存在时创建交互组件")]
public class EntityInteractShowHide : WorldFlowNode
{
	private EntityInput<EntityHandle> m_Entity;

	private ValueInput<bool> m_CreateIfNull;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("显示交互", OnFlowInputShow);
		AddFlowInput("隐藏交互", OnFlowInputHide);
		m_Entity = AddEntityInput<EntityHandle>("目标Entity");
		m_CreateIfNull = AddValueInput<bool>("无交互组件时创建");
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowInputShow(Flow flow)
	{
		OnFlowInput(flow, isShow: true);
	}

	private void OnFlowInputHide(Flow flow)
	{
		OnFlowInput(flow, isShow: false);
	}

	private void OnFlowInput(Flow flow, bool isShow)
	{
		EntityHandle value = m_Entity.value;
		if (value == null)
		{
			if (entity == null || !entity.IsValid())
			{
				return;
			}
			value = entity;
		}
		if (!value.IsValid() || value.entity.IsWaitDelete() || EntityManager.CheckIsInRemoveCache(value.entity.data.entityId))
		{
			m_Out.Call(flow);
			return;
		}
		AzurWorld.InteractMgr.TrySetWorldInteractComponentVisible(value, isShow, m_CreateIfNull.value);
		m_Out.Call(flow);
	}
}
