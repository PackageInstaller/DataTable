using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("EntityID查找", 100)]
[Category("世界/通用/entity")]
[Description("返回指定ID的Entity")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class GetEntityByConfigId : WorldFlowNode
{
	private ValueInput<int> configId;

	private EntityHandle _entity;

	protected override void RegisterPorts()
	{
		configId = AddValueInput<int>("ConfigId", "configId");
		AddValueOutput("Entity", GetEntity);
	}

	private EntityHandle GetEntity()
	{
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			if (allEntities.get_Item(i) != null && allEntities.get_Item(i).entity != null && allEntities.get_Item(i).entity.data.configId == configId.value)
			{
				return allEntities.get_Item(i);
			}
		}
		return null;
	}
}
