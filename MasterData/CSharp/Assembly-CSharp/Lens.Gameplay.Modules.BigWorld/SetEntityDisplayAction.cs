using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SetEntityDisplayAction : EntityAction
{
	public float delayTime = -1f;

	public bool isShow { get; set; }

	public bool isUseBlackBoardValue { get; set; }

	public Vector3 position { get; set; }

	public Quaternion rotation { get; set; }

	public bool isSvrSync { get; set; }

	public override void OnEnter()
	{
		base.OnEnter();
		if (!(delayTime > 0f))
		{
			Execute();
		}
	}

	private void Execute()
	{
		if (isShow)
		{
			if (m_entity.entity is PetEntity petEntity)
			{
				int sourceTypeCount = petEntity.data.controlProperty.GetSourceTypeCount(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl, out var flag);
				if (flag && sourceTypeCount > 0)
				{
					return;
				}
				if (isUseBlackBoardValue)
				{
					position = p_blackBoard.GetVector3Parameter("targetPos");
					Vector3 vector = m_entity.entity.data.transform.position;
					if (petEntity.data.heroEntity != null)
					{
						vector = petEntity.data.heroEntity.entity.data.transform.position;
					}
					rotation = Quaternion.LookRotation((vector - position).toXZ());
				}
				m_entity.GetEntity<AliveEntity>().SafeSetPosition(position);
				m_entity.GetEntity<AliveEntity>().SetRotation(rotation);
				if (!flag)
				{
					petEntity.SetShow();
				}
			}
			else if (m_entity.entity is KiBoEntity)
			{
				if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.CheckShowSourceType(EntityVisibleData.EEntityVisibleSourceType.KiBoCardSwitch))
				{
					m_entity.GetEntity<AliveEntity>().SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.KiBoCardSwitch);
				}
				if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.CheckColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.KiBoCardSwitch))
				{
					m_entity.GetEntity<AliveEntity>().SetColliderActive(active: true, EntityVisibleData.EEntityVisibleSourceType.KiBoCardSwitch);
				}
				if (Macro.IsKiboRingSimulator)
				{
					m_entity.GetEntity<AliveEntity>().ai.StartGraph();
				}
			}
			else
			{
				m_entity.GetEntity<AliveEntity>().SafeSetPosition(position);
				m_entity.GetEntity<AliveEntity>().SetRotation(rotation);
				bool num = !isSvrSync && !m_entity.GetEntity<AliveEntity>().data.controlProperty.CheckShowSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
				bool flag2 = !isSvrSync && !m_entity.GetEntity<AliveEntity>().data.controlProperty.CheckColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
				if (num || !m_entity.GetEntity<AliveEntity>().data.controlProperty.CheckShowSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation))
				{
					m_entity.GetEntity<AliveEntity>().SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
				}
				if (flag2 || !m_entity.GetEntity<AliveEntity>().data.controlProperty.CheckColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation))
				{
					m_entity.GetEntity<AliveEntity>().SetColliderActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
				}
			}
		}
		else if (m_entity.entity is PetEntity petEntity2)
		{
			if (petEntity2.data.heroEntity == null && isSvrSync)
			{
				EntityManager.RemoveEntityWithEntityId(petEntity2.data.entityId);
				return;
			}
			int sourceTypeCount2 = petEntity2.data.controlProperty.GetSourceTypeCount(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl, out var flag3);
			if (flag3 || sourceTypeCount2 <= 0)
			{
				petEntity2.SetDisappear(isSvrSync);
			}
		}
		else if (m_entity.entity is KiBoEntity)
		{
			m_entity.GetEntity<AliveEntity>().SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.KiBoCardSwitch);
			m_entity.GetEntity<AliveEntity>().SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.KiBoCardSwitch);
		}
		else
		{
			m_entity.GetEntity<AliveEntity>().ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
			m_entity.GetEntity<AliveEntity>().ClearColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation);
			m_entity.GetEntity<AliveEntity>().SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			m_entity.GetEntity<AliveEntity>().SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
		}
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (!(delayTime <= 0f))
		{
			delayTime -= Time.deltaTime;
			if (delayTime <= 0f)
			{
				Execute();
			}
		}
	}

	public override void OnEnd()
	{
		delayTime = -1f;
		base.OnEnd();
	}

	public override bool IsFinished()
	{
		return delayTime <= 0f;
	}

	public override void OnReset()
	{
		delayTime = -1f;
		isUseBlackBoardValue = false;
		base.OnReset();
	}
}
