using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("List<Entity> 阵营筛选", 0)]
[Category("Functions/Entity/筛选")]
[Description("指定的List<Entity>中符合条件的单位")]
[ContextDefinedInputs(new Type[] { typeof(List<EntityHandle>) })]
[ContextDefinedOutputs(new Type[] { typeof(AliveEntity) })]
public class EntityCampTypeFilter : FlowNode
{
	public enum FilterType
	{
		[InspectorName("绝对阵营")]
		Absolute,
		[InspectorName("敌对关系")]
		Relationship
	}

	public enum RelationshipType
	{
		[InspectorName("敌对")]
		Enemy,
		[InspectorName("友方")]
		Ally
	}

	[ExposeField]
	[GatherPortsCallback]
	public FilterType m_filterType;

	[ExposeField]
	[ShowIf("m_filterType", 1, false)]
	public RelationshipType m_relationshipType;

	private ValueInput<ECampType> campType;

	private ValueInput<List<EntityHandle>> entityList;

	private List<EntityHandle> result = new List<EntityHandle>();

	public override string name => m_filterType switch
	{
		FilterType.Absolute => $"筛选阵营为{campType.value}的单位", 
		FilterType.Relationship => $"筛选关系为{m_relationshipType}的单位", 
		_ => "阵营筛选", 
	};

	protected override void RegisterPorts()
	{
		entityList = AddValueInput<List<EntityHandle>>("List");
		if (m_filterType == FilterType.Absolute)
		{
			campType = AddValueInput<ECampType>("阵营");
		}
		AddValueOutput("Value", GetList);
	}

	private List<EntityHandle> GetList()
	{
		List<EntityHandle> value = entityList.value;
		if (value == null)
		{
			return result;
		}
		foreach (EntityHandle item in value)
		{
			if (!item.IsValid())
			{
				continue;
			}
			if (m_filterType == FilterType.Absolute)
			{
				if (item.entity.data.campType == campType.value)
				{
					result.Add(item);
				}
			}
			else
			{
				if (m_filterType != FilterType.Relationship)
				{
					continue;
				}
				if (m_relationshipType == RelationshipType.Enemy)
				{
					if (item.entity.data.campType != entity.entity.data.campType)
					{
						result.Add(item);
					}
				}
				else if (m_relationshipType == RelationshipType.Ally && item.entity.data.campType == entity.entity.data.campType)
				{
					result.Add(item);
				}
			}
		}
		return result;
	}
}
