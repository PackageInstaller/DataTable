using Azur.Gameplay.Core.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class KiBoCaressAction : WorldInteractActionBase
{
	private int m_entityId;

	private EntityHandle m_entityHandle;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		int num = (interact.Host.GetWorldEntity()?.data?.entityId).GetValueOrDefault();
		if (num == 0)
		{
			num = interact.Data.overrideParam.ToInt();
		}
		EntityHandle entity = EntityManager.GetEntity(num);
		if (entity?.entity != null && (entity.entity is PhotoEntity || entity.entity is PetEntity || entity.entity is HomePetEntity))
		{
			m_entityId = num;
			m_entityHandle = entity;
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (!AzurWorld.HomeMgr.isInHome && !AzurWorld.photoMgr.IsTakingPhoto())
		{
			return false;
		}
		if (m_entityHandle == null)
		{
			return base.CanTrigger(inRange, data);
		}
		if (EntityManager.ControllingEntity.GetEntity<AliveEntity>().state.currentFsmStateType == EFsmStateType.Swim)
		{
			return false;
		}
		if (AzurWorld.photoMgr.IsTakingPhoto())
		{
			if (m_entityHandle.GetEntity<PetEntity>() != null)
			{
				return false;
			}
			bool flag = base.CanTrigger(inRange, data);
			if (!flag)
			{
				return false;
			}
			CapsuleCollider capsuleCollider = m_entityHandle.GetEntity<PhotoEntity>()?.transform.gameObject.GetComponent<CapsuleCollider>();
			if (capsuleCollider == null)
			{
				return flag;
			}
			return !capsuleCollider.isTrigger & flag;
		}
		if (m_entityHandle.entity is PetEntity petEntity && !petEntity.data.IsPresent())
		{
			return false;
		}
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) > 1u || AzurWorld.HomeMgr.CaressModule.IsInCaressing())
		{
			return;
		}
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		using StartCaressTriggerParams startCaressTriggerParams = ClassManager.Get<StartCaressTriggerParams>();
		startCaressTriggerParams.HeroID = entity.data.entityId;
		if (m_entityHandle?.entity != null && (m_entityHandle.entity is PhotoEntity || m_entityHandle.entity is PetEntity || m_entityHandle.entity is HomePetEntity))
		{
			startCaressTriggerParams.KiboID = m_entityId;
			SmartTriggerManager.Trigger(ETriggerType.HeroStartCaress, startCaressTriggerParams);
		}
	}
}
