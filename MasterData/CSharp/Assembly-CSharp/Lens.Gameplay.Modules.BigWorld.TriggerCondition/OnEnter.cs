using System.Collections.Generic;
using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld.TriggerCondition;

public class OnEnter : BaseTriggerCondition, IUpdate
{
	public TypeMask entityType = new TypeMask();

	private MyDictionary<int, EntityHandle> insideEntities = new MyDictionary<int, EntityHandle>(1);

	private List<int> deletingEntities = new List<int>(1);

	public MyFloat radius;

	public bool staticLateUpdateCondition { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public override bool Validate()
	{
		MyVector3 position = owner.position;
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			Entity entity = allEntity.entity;
			if (entity != null && entityType.Contains(1 << (int)entity.data.entityType) && MyVector3.SqrDistance(entity.data.transform.position, position) < radius * radius && !insideEntities.ContainsKey(entity.data.entityId))
			{
				insideEntities[entity.data.entityId] = allEntity;
				return true;
			}
		}
		return false;
	}

	public override void Parse(TriggerConditionParams triggerConditionParams)
	{
		entityType.Add(1);
		radius = triggerConditionParams.customFloat.get_Item(0);
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		insideEntities.ForEach((int k, EntityHandle v) =>
		{
			if (MyVector3.Distance(v.entity.data.transform.position, owner.position) > radius)
			{
				deletingEntities.Add(k);
			}
		});
		for (int num = 0; num < deletingEntities.Count; num++)
		{
			insideEntities.Remove(deletingEntities.get_Item(num));
		}
		deletingEntities.Clear();
	}

	void IUpdate.OnLateUpdate()
	{
	}

	public override void OnReset()
	{
		insideEntities.Clear();
		entityType.Reset();
	}
}
