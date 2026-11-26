using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("List<Entity> 类型筛选", 0)]
[Category("WorldNodes/Functions/Entity/筛选")]
[Description("指定的List<Entity>中符合条件的单位")]
[ContextDefinedInputs(new Type[] { typeof(List<AliveEntity>) })]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class EntityTypeFilter : FlowNode
{
	public EEntityType entityType;

	private ValueInput<List<AliveEntity>> entityList;

	private List<AliveEntity> result = new List<AliveEntity>();

	public override string name => $"筛选类型为{entityType}的单位";

	protected override void RegisterPorts()
	{
		entityList = AddValueInput<List<AliveEntity>>("List");
		AddValueOutput("Result", GetList);
	}

	private List<AliveEntity> GetList()
	{
		result.Clear();
		List<AliveEntity> value = entityList.value;
		if (value == null)
		{
			return result;
		}
		foreach (AliveEntity item in value)
		{
			if (item.IsValid() && item.data.entityType == entityType)
			{
				result.Add(item);
			}
		}
		return result;
	}
}
