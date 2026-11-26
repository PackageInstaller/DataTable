using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

[Obsolete]
public class DefaultEntityComponent : AzurUnitComponent
{
	public WorldUnit TargetUnit { get; private set; }

	public int entityId { get; set; }

	public EntityHandle WorldDefaultEntity => EntityManager.GetEntity(entityId);

	public bool GetAOIPosition(out Vector3 pos)
	{
		pos = Vector3.zero;
		EntityHandle worldDefaultEntity = WorldDefaultEntity;
		if (worldDefaultEntity == null || !worldDefaultEntity.IsValid())
		{
			pos = TargetUnit.BornPos;
			return false;
		}
		Entity entity = worldDefaultEntity.entity;
		if (entity == null || !entity.IsValid() || entity.transform == null || null == entity.transform.GetRawTransform())
		{
			pos = TargetUnit.BornPos;
			return false;
		}
		Transform rawTransform = entity.transform.GetRawTransform();
		pos = rawTransform.transform.position;
		return true;
	}

	protected override void OnCreate()
	{
		TargetUnit = m_Target as WorldUnit;
	}

	protected override void OnDispose()
	{
		TargetUnit = null;
		entityId = 0;
	}
}
