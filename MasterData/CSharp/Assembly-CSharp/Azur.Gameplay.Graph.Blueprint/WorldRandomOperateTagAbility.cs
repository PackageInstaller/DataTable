using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.WorldAbility;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("随机事件操作TagAbility", 0)]
[Category("世界/随机事件")]
[Description("随机事件操作TagAbility，添加或者移除，会触发TagAbilityChange事件,蓝图销毁会自动清理tagAbility")]
public class WorldRandomOperateTagAbility : WorldFlowNode
{
	[Name("Ability", 0)]
	public BBParameter<string> m_AbilityName;

	private ValueInput<List<int>> m_EntityList;

	private FlowOutput m_Output;

	protected override void RegisterPorts()
	{
		m_EntityList = AddValueInput<List<int>>("EntityList");
		m_Output = AddFlowOutput("Out");
		AddFlowInput("添加", OnAddTagAbility);
		AddFlowInput("删除", OnRemoveTagAbility);
	}

	private void OnAddTagAbility(Flow flow)
	{
		if (m_EntityList != null)
		{
			for (int i = 0; i < m_EntityList.value.Count; i++)
			{
				AddTagAbilityEntity(m_EntityList.value.get_Item(i));
			}
		}
		m_Output.Call(flow);
	}

	private bool AddTagAbilityEntity(int entityId)
	{
		EntityHandle entityHandle = EntityManager.GetEntity(entityId);
		if (entityHandle == null || entityHandle.entity == null)
		{
			return false;
		}
		WorldRandomEvtInst target = graphTarget.GetTarget<WorldRandomEvtInst>();
		if (target == null)
		{
			return false;
		}
		ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
		moduleToEntityTagAbilityChange.moduleRid = target.GetEvtId();
		moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt;
		moduleToEntityTagAbilityChange.abilityPath = m_AbilityName.value;
		entityHandle.entity.Transmit(ETransmitType.ModuleToEntityAddTagAbility, moduleToEntityTagAbilityChange);
		moduleToEntityTagAbilityChange.OnReset();
		PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
		return true;
	}

	private void OnRemoveTagAbility(Flow flow)
	{
		if (m_EntityList != null)
		{
			for (int i = 0; i < m_EntityList.value.Count; i++)
			{
				RemoveTagAbilityEntity(m_EntityList.value.get_Item(i));
			}
		}
		m_Output.Call(flow);
	}

	private bool RemoveTagAbilityEntity(int entityId)
	{
		EntityHandle entityHandle = EntityManager.GetEntity(entityId);
		if (entityHandle == null || entityHandle.entity == null)
		{
			return false;
		}
		WorldRandomEvtInst target = graphTarget.GetTarget<WorldRandomEvtInst>();
		if (target == null)
		{
			return false;
		}
		ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
		moduleToEntityTagAbilityChange.moduleRid = target.GetEvtId();
		moduleToEntityTagAbilityChange.abilityPath = m_AbilityName.value;
		moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.WorldRandomEvt;
		entityHandle.entity.Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange);
		moduleToEntityTagAbilityChange.OnReset();
		PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
		return true;
	}

	protected override void OnStop()
	{
		if (m_EntityList != null)
		{
			for (int i = 0; i < m_EntityList.value.Count; i++)
			{
				RemoveTagAbilityEntity(m_EntityList.value.get_Item(i));
			}
		}
	}
}
