using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("List<Entity> 距离筛选", 0)]
[Category("Functions/Entity/筛选")]
[Description("指定的List<Entity>中距离Entity最近或最远的单位。距离为命中距离。")]
[ContextDefinedInputs(new Type[] { typeof(List<EntityHandle>) })]
[ContextDefinedOutputs(new Type[] { typeof(AliveEntity) })]
public class EntityDistanceFilter : FlowNode
{
	public enum FilterType
	{
		[InspectorName("最近的")]
		Closest,
		[InspectorName("最远的")]
		Furthest,
		[InspectorName("距离内的所有")]
		WithinRange
	}

	[GatherPortsCallback]
	public FilterType m_filterType;

	private EntityInput<EntityHandle> compareEntity;

	private ValueInput<List<EntityHandle>> entityList;

	[ShowIf("m_filterType", 2, false)]
	private ValueInput<float> range;

	private ValueOutput<List<EntityHandle>> result;

	private List<EntityHandle> __cache = new List<EntityHandle>();

	public override string name => m_filterType switch
	{
		FilterType.Closest => "最近的Entity", 
		FilterType.Furthest => "最远的Entity", 
		FilterType.WithinRange => $"在{range.value}米内的Entity", 
		_ => "距离筛选", 
	};

	protected override void RegisterPorts()
	{
		compareEntity = AddEntityInput<EntityHandle>("Entity");
		entityList = AddValueInput<List<EntityHandle>>("List");
		if (m_filterType == FilterType.WithinRange)
		{
			range = AddValueInput<float>("Range");
			result = AddValueOutput("Result", () =>
			{
				__cache.Clear();
				if (entityList.value == null)
				{
					return __cache;
				}
				EntityHandle value = compareEntity.value;
				if (value == null)
				{
					return __cache;
				}
				foreach (EntityHandle item in entityList.value)
				{
					if (item.IsValid() && item != compareEntity.value)
					{
						EntityHandle entityHandle = item;
						if (entityHandle != null && entityHandle.HitDistanceWith(value) < range.value)
						{
							__cache.Add(item);
						}
					}
				}
				return __cache;
			});
		}
		else
		{
			AddValueOutput("Value", GetEntities);
		}
	}

	private EntityHandle GetEntities()
	{
		try
		{
			List<EntityHandle> value = entityList.value;
			EntityHandle value2 = compareEntity.value;
			if (value2 == null)
			{
				throw new Exception("目标Entity不存在");
			}
			EntityHandle entityHandle = null;
			float num = ((m_filterType == FilterType.Closest) ? float.MaxValue : float.MinValue);
			foreach (EntityHandle item in value)
			{
				if (value2.entity.transform == null || item.entity.transform == null)
				{
					continue;
				}
				float sqrMagnitude = (value2.entity.transform.position - item.entity.transform.position).sqrMagnitude;
				if (m_filterType == FilterType.Closest)
				{
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						entityHandle = item;
					}
				}
				else if (sqrMagnitude > num)
				{
					num = sqrMagnitude;
					entityHandle = item;
				}
			}
			return entityHandle;
		}
		catch (Exception msg)
		{
			Error(msg);
		}
		return null;
	}
}
