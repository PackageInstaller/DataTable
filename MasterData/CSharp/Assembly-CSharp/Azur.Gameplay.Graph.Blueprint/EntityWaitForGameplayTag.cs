using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("等待GameplayTag", 0)]
[Category("世界/通用/entity")]
[Description("等实体拥有GameplayTag")]
public class EntityWaitForGameplayTag : WorldUpdatableFlowNode
{
	[Name("目标Entity", 0)]
	public EntityInput<EntityHandle> m_entityInput;

	[Name("GameplayTag", 0)]
	public ValueInput<GameplayTag> m_gameplayTag;

	[Name("目标EntityId列表", 0)]
	public ValueInput<List<int>> m_EntityIdList;

	private Flow m_Flow;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_FlowOutput = AddFlowOutput("Finish");
		m_entityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_gameplayTag = AddValueInput<GameplayTag>("GameplayTag");
		m_EntityIdList = AddValueInput<List<int>>("目标EntityID列表");
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_gameplayTag.value.IsEmpty())
		{
			StopUpdateRunning();
			m_FlowOutput.Call(m_Flow);
			return;
		}
		EntityHandle value = m_entityInput.value;
		if (value == null || value.entity.data == null || value.entity.data.gameplayTagContainer == null)
		{
			if (m_EntityIdList == null || m_EntityIdList.value == null)
			{
				StopUpdateRunning();
				m_FlowOutput.Call(m_Flow);
				return;
			}
			bool flag = false;
			for (int i = 0; i < m_EntityIdList.value.Count; i++)
			{
				EntityHandle entityHandle = EntityManager.GetEntity(m_EntityIdList.value.get_Item(i));
				if (entityHandle != null && entityHandle.entity != null && !entityHandle.entity.data.gameplayTagContainer.HasTag(m_gameplayTag.value))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				StopUpdateRunning();
				m_FlowOutput.Call(m_Flow);
			}
		}
		else if (value.entity.data.gameplayTagContainer.HasTag(m_gameplayTag.value))
		{
			StopUpdateRunning();
			m_FlowOutput.Call(m_Flow);
		}
	}

	private void OnInput(Flow f)
	{
		if (m_gameplayTag.value.IsEmpty())
		{
			m_FlowOutput.Call(f);
		}
		m_Flow = f;
		StartUpdateRunning();
	}
}
