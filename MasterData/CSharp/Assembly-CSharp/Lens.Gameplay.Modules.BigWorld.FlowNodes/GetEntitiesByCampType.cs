using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("Entity阵营查找", 100)]
[Category("Variables/Entity")]
[Description("返回所有指定阵营的Entity")]
[ContextDefinedInputs(new Type[]
{
	typeof(List<EntityHandle>),
	typeof(ECampType)
})]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class GetEntitiesByCampType : FlowNode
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

	[GatherPortsCallback]
	public FilterType m_filterType;

	[ShowIf("m_filterType", 1, false)]
	public RelationshipType m_relationshipType;

	private ValueInput<ECampType> campType;

	private List<EntityHandle> result = new List<EntityHandle>();

	public override string name => m_filterType switch
	{
		FilterType.Absolute => "所有阵营为" + campType.value.ToName() + "的单位", 
		FilterType.Relationship => "所有关系为" + m_relationshipType.ToName() + "的单位", 
		_ => "阵营查找", 
	};

	protected override void RegisterPorts()
	{
		if (m_filterType == FilterType.Absolute)
		{
			campType = AddValueInput<ECampType>("阵营");
		}
		AddValueOutput("Value", GetList);
	}

	private List<EntityHandle> GetList()
	{
		result.Clear();
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		if (allEntities == null)
		{
			return result;
		}
		foreach (EntityHandle item in allEntities)
		{
			if (aliveEntity == null || !aliveEntity.IsValid())
			{
				continue;
			}
			if (m_filterType == FilterType.Absolute)
			{
				if (aliveEntity.data.campType == campType.value)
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
					if (((uint)LockUtility.GetTargetCampType(entity.GetEntity<AliveEntity>().data.campType, ETargetType.Enemy) & (uint)(1 << (int)aliveEntity.data.campType)) != 0 && aliveEntity.data.transform.gameObject.activeInHierarchy)
					{
						result.Add(item);
					}
				}
				else if (m_relationshipType == RelationshipType.Ally && ((uint)LockUtility.GetTargetCampType(entity.GetEntity<AliveEntity>().data.campType, ETargetType.Ally) & (uint)(1 << (int)aliveEntity.data.campType)) != 0 && aliveEntity.data.transform.gameObject.activeInHierarchy)
				{
					result.Add(item);
				}
			}
		}
		return result;
	}
}
