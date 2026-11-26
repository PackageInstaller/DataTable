using System.Collections.Generic;
using Azur.Gameplay.Log;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class PlayableBreakableItem : BreakableItem
{
	public List<int> elementIDList;

	public bool BreakBySkill = true;

	private ColliderTriggerAction m_RegisteredEnterTrigger;

	private bool m_Breaked;

	public override string ClassName => "PlayableBreakableItem";

	public override void OnInitBreakAble()
	{
		base.OnInitBreakAble();
		m_BreakComponent?.SetBreakableHudEnabled(enabled: false);
		m_Breaked = false;
		WorldItemEntity entity = m_BreakItemEntityHandle.GetEntity<WorldItemEntity>();
		if (entity != null && entity.IsValid())
		{
			entity.AddSystem(ClassManager.Get<AliveColliderTriggerSystem>());
			AddColliderTriggerArgs addColliderTriggerArgs = ClassManager.Get<AddColliderTriggerArgs>();
			addColliderTriggerArgs.data = (m_RegisteredEnterTrigger = new ColliderTriggerAction
			{
				action = OnEnterTrigger,
				triggerType = EColliderTriggerType.Enter,
				collisionMask = ECollisionMask.Hero
			});
			entity.Transmit(ETransmitType.AddColliderTrigger, addColliderTriggerArgs);
			ClassManager.Free(addColliderTriggerArgs);
		}
	}

	private void OnEnterTrigger(ICollisionProbe probe)
	{
		if (m_Breaked)
		{
			return;
		}
		IEntityCollisionProbe entityCollisionProbe = probe as IEntityCollisionProbe;
		HeroEntity heroEntity = entityCollisionProbe?.entityHandle?.GetEntity<HeroEntity>();
		if (heroEntity == null)
		{
			MJLog.LogError("[玩法可破坏物]OnEnterTrigger heroEntity == null", ELogModule.Playable);
			return;
		}
		using DamageRecord damageRecord = ClassManager.Get<DamageRecord>();
		damageRecord.damage = -99999f;
		damageRecord.attacker = entityCollisionProbe.entityHandle;
		damageRecord.position = heroEntity.transform.position;
		damageRecord.RealDamage = damageRecord.damage;
		damageRecord.type = EDamageType.Dummy;
		AddElementStruct dEFAULT = AddElementStruct.DEFAULT;
		if (heroEntity.data.mountPetEntity != null && heroEntity.data.mountPetEntity.IsValid() && heroEntity.data.mountPetEntity.entity is MountEntity mountEntity)
		{
			dEFAULT.collisionInfo = new CollisionInfo
			{
				entity = entityCollisionProbe.entityHandle,
				collider = mountEntity.characterMovement.collider,
				point = Vector3.zero,
				normal = Vector3.up,
				collisionType = PreciseCollisionType.Body
			};
		}
		else
		{
			dEFAULT.collisionInfo = new CollisionInfo
			{
				entity = entityCollisionProbe.entityHandle,
				collider = heroEntity.characterMovement.collider,
				point = Vector3.zero,
				normal = Vector3.up,
				collisionType = PreciseCollisionType.Body
			};
		}
		OnEntityTakenDamage(damageRecord);
		foreach (int elementID in elementIDList)
		{
			AliveElementSystem.InjectElement(elementID, 0, m_BreakItemEntityHandle.entity.data.entityId, heroEntity.data.entityId, dEFAULT, CustomBattleVerifyInfo.s_null, null, 0, null, 0, 0uL);
		}
	}

	public override void OnRemoveBreakAble()
	{
		WorldItemEntity worldItemEntity = m_BreakItemEntityHandle?.GetEntity<WorldItemEntity>();
		if (worldItemEntity != null && worldItemEntity.IsValid() && worldItemEntity.GetSystem<AliveColliderTriggerSystem>() != null && m_RegisteredEnterTrigger.action != null)
		{
			AddColliderTriggerArgs addColliderTriggerArgs = ClassManager.Get<AddColliderTriggerArgs>();
			addColliderTriggerArgs.data = m_RegisteredEnterTrigger;
			worldItemEntity.Transmit(ETransmitType.RemoveColliderTrigger, addColliderTriggerArgs);
		}
		m_RegisteredEnterTrigger = default;
		base.OnRemoveBreakAble();
	}

	protected override void OnEntityTakenDamage(DamageRecord record)
	{
		OpenEntityUpdate();
		AzurWorld.ScanMgr.ScanAction(m_BreakItemEntityHandle.entity.data.entityId);
		m_OnAttack?.Invoke();
		m_BreakComponent.SetDamageRecord(record.position, (!BreakBySkill && record.type != EDamageType.Dummy) ? 1 : 999, 0, 0, WorldObjInteractType.InteractAttacked);
	}

	public override void SyncBreakableState(int step, WorldObjInteractType interactType, int toolTypeId, int toolCfgId, bool isBreak, ulong enemyBossUUid = 0uL)
	{
		m_Breaked = isBreak;
	}

	public override int GetInitBlood()
	{
		return 10;
	}
}
