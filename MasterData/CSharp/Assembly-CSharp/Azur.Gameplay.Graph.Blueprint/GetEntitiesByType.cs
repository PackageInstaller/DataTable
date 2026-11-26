using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Entity类型查找", 100)]
[Category("世界/通用/entity")]
[Description("返回所有指定类型的Entity")]
[ContextDefinedOutputs(new Type[] { typeof(List<EntityHandle>) })]
public class GetEntitiesByType : WorldFlowNode
{
	private enum EntityType
	{
		Hero,
		Pet,
		Enemy
	}

	[SerializeField]
	[ExposeField]
	private EntityType _entityType;

	private List<EntityHandle> _entities = new List<EntityHandle>();

	public override string name => $"所有{_entityType}类型的Entity";

	protected override void RegisterPorts()
	{
		AddValueOutput("Value", GetEntities);
	}

	private List<EntityHandle> GetEntities()
	{
		_entities.Clear();
		switch (_entityType)
		{
		case EntityType.Hero:
			_entities.AddRange(EntityManager.GetAllHeroes());
			break;
		case EntityType.Pet:
			_entities.AddRange(EntityManager.GetAllPets());
			break;
		case EntityType.Enemy:
		{
			_entities.AddRange(EntityManager.GetAllMonsters());
			List<EntityHandle> list = new List<EntityHandle>();
			foreach (EntityHandle entity in _entities)
			{
				if (entity.entity.data.campType == ECampType.Player)
				{
					list.Add(entity);
				}
			}
			foreach (EntityHandle item in list)
			{
				_entities.Remove(item);
			}
			break;
		}
		}
		return _entities;
	}
}
