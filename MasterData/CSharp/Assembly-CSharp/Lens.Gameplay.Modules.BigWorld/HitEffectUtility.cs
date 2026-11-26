using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.HitEffect;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class HitEffectUtility
{
	private const string s_hitPoint = "HitPoint";

	public static int s_none = "None".GetHashCode();

	private static RaycastHit[] s_raycastHits = new RaycastHit[8];

	public static void PlayHitEffect(EntityHandle attacker, EntityHandle executor, EntityHandle creator, EntityHandle source, CollisionInfo collisionInfo, IConfigTDamageElementParams damageElementParams, int skillId, int damageEffectId, bool isRemote)
	{
		if (!Macro.OPEN_BLOCKHITEFFECT && !EffectManager.isHighEffectPerfomance)
		{
			if (executor.entity.data.entityType == EEntityType.Hero || executor.entity.data.entityType == EEntityType.Monster || executor.entity.data.entityType == EEntityType.KiBo || executor.entity.data.entityType == EEntityType.KiBoMonster || executor.entity.data.entityType == EEntityType.KiBoBoss || executor.entity.data.entityType == EEntityType.Pet || executor.entity.data.entityType == EEntityType.Mount)
			{
				PlayCharacterHitEffect(attacker, executor, creator, source, collisionInfo, damageElementParams, skillId, damageEffectId, isRemote);
			}
			else
			{
				PlayItemHitEffect(attacker, executor, creator, source, collisionInfo, damageElementParams, skillId, damageEffectId, isRemote);
			}
		}
	}

	public static void PlayItemHitEffect(EntityHandle attacker, EntityHandle executor, EntityHandle creator, EntityHandle source, CollisionInfo collisionInfo, IConfigTDamageElementParams damageElementParams, int skillId, int damageEffectId, bool isRemote)
	{
		using (new ProfilerScopeName("PlayHitEffect"))
		{
			ElementEffect elementEffect = OverrideDamageEffect(damageEffectId, out var useConfigHeight, out var damageEffectHeight);
			string text = null;
			long num = -1L;
			BaseData data = executor.entity.data;
			BaseData data2 = attacker.entity.data;
			bool flag = true;
			if (elementEffect == null)
			{
				ConfigArray<ConfigElementEffect> configArray = default;
				configArray = ((!(damageElementParams is ConfigTDotDamageElementParams configTDotDamageElementParams)) ? damageElementParams.baseEffectParams : configTDotDamageElementParams.hitElementEffects);
				if ((configArray == null) | (configArray.Count == 0))
				{
					return;
				}
				elementEffect = ClassManager.Get<ElementEffect>();
				configArray[0].CopyTo(elementEffect);
				useConfigHeight = damageElementParams.useConfigHeight;
				damageEffectHeight = damageElementParams.damageEffectHeight;
			}
			if (!elementEffect.IsCurrentUnitEffect(data2 as AliveData))
			{
				if (flag)
				{
					ClassManager.Free(elementEffect);
				}
				return;
			}
			text = elementEffect.GetPath();
			if (string.IsNullOrEmpty(text))
			{
				if (flag)
				{
					ClassManager.Free(elementEffect);
				}
				return;
			}
			num = text.GetHashCode();
			if (num != -1 && num != 0L)
			{
				MyFloat zero = MyFloat.Zero;
				zero = damageEffectHeight;
				Vector3 vector = Vector3.one;
				if (elementEffect.scale != MyVector3.zero)
				{
					vector = elementEffect.scale.ToVector3();
				}
				if (elementEffect.isScaleByCfg && data is AliveData aliveData && aliveData.unitConfig != null)
				{
					vector = vector * aliveData.unitConfig.effectScale / 1000f;
				}
				EEffectRotateType rotateType = elementEffect.rotateType;
				MyQuaternion myQuaternion = MyQuaternion.identity;
				switch (rotateType)
				{
				case EEffectRotateType.Source:
					if (source != null)
					{
						myQuaternion = source.entity.data.transform.rotation.ToMyQuaternion();
					}
					break;
				case EEffectRotateType.Self:
					if (data2 != null)
					{
						myQuaternion = data2.transform.rotation.ToMyQuaternion();
					}
					break;
				case EEffectRotateType.Connection:
					if (data2 != null)
					{
						myQuaternion = MyQuaternion.LookRotation(data.transform.position - data2.transform.position);
					}
					break;
				}
				MyVector3 myVector = elementEffect.offset;
				MyVector3 euler = elementEffect.euler;
				if ((string.IsNullOrEmpty(elementEffect.bindPoint) || elementEffect.bindPoint.GetHashCode() == s_none) && collisionInfo.IsValid())
				{
					if (creator.entity.data.entityType == EEntityType.Bullet)
					{
						myVector = collisionInfo.point - data.transform.position;
					}
					else
					{
						FindHitPoint(zero, out var hitPoint, executor, creator, source, collisionInfo, isCharacter: false, isRemote);
						myVector = hitPoint - executor.entity.transform.worldPosition;
						if (useConfigHeight)
						{
							myVector.y = executor.entity.transform.InverseTransformPoint(attacker.entity.transform.position + new Vector3(0f, zero, 0f)).y;
						}
						else
						{
							myVector.y = zero * data.transform.localScale.y;
						}
					}
				}
				VarList varList = VarList.Get();
				CombatEffectHitProcess.HitProcessInfo hitProcessInfo = ClassManager.Get<CombatEffectHitProcess.HitProcessInfo>();
				hitProcessInfo.sourceEntityId = attacker.entity.data.entityId;
				hitProcessInfo.targetEntityId = executor.entity.data.entityId;
				hitProcessInfo.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Element, 0, damageElementParams.elementConfigId);
				hitProcessInfo.effectBindType = (EEffectBindType)elementEffect.effectBindType;
				hitProcessInfo.path = text;
				hitProcessInfo.bindPoint = elementEffect.bindPoint;
				hitProcessInfo.offset = myVector;
				hitProcessInfo.euler = (myQuaternion * Quaternion.Euler(euler)).eulerAngles;
				hitProcessInfo.duration = elementEffect.duration;
				hitProcessInfo.delayFrame = data.currentFreezeFrameCount;
				hitProcessInfo.freezeRotX = elementEffect.freezeRotX;
				hitProcessInfo.freezeRotY = elementEffect.freezeRotY;
				hitProcessInfo.freezeRotZ = elementEffect.freezeRotZ;
				hitProcessInfo.scale = vector;
				hitProcessInfo.isHitEffect = true;
				hitProcessInfo.mediaPackName = elementEffect.mediaPackName;
				hitProcessInfo.audioPackName = elementEffect.audioPackName;
				hitProcessInfo.skillId = skillId;
				hitProcessInfo.curSkillFrame = -1;
				hitProcessInfo.rotateType = rotateType;
				hitProcessInfo.timeStamp = Time.time;
				hitProcessInfo.overrideOwnerType = EffectUtil.GetEffectOwnerType(attacker.GetEntity<AliveEntity>());
				hitProcessInfo.playSpeedRatio = elementEffect.playSpeedRatio;
				varList.AddObject(hitProcessInfo);
				EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.HitEffect, varList);
			}
			if (flag)
			{
				ClassManager.Free(elementEffect);
			}
		}
	}

	public static void PlayCharacterHitEffect(EntityHandle attacker, EntityHandle executor, EntityHandle creator, EntityHandle source, CollisionInfo collisionInfo, IConfigTDamageElementParams damageElementParams, int skillId, int damageEffectId, bool isRemote)
	{
		using (new ProfilerScopeName("PlayHitEffect"))
		{
			ElementEffect elementEffect = OverrideDamageEffect(damageEffectId, out var useConfigHeight, out var damageEffectHeight);
			string text = null;
			long num = -1L;
			BaseData data = executor.entity.data;
			AliveEntity aliveEntity = executor.entity as AliveEntity;
			if (executor.entity is HeroEntity heroEntity)
			{
				EntityHandle mountPetEntity = heroEntity.data.mountPetEntity;
				if (mountPetEntity != null && mountPetEntity.entity != null)
				{
					data = mountPetEntity.entity.data;
					aliveEntity = mountPetEntity.entity as AliveEntity;
				}
			}
			BaseData data2 = attacker.entity.data;
			bool flag = true;
			if (elementEffect == null)
			{
				ConfigArray<ConfigElementEffect> configArray = default;
				configArray = ((!(damageElementParams is ConfigTDotDamageElementParams configTDotDamageElementParams)) ? damageElementParams.baseEffectParams : configTDotDamageElementParams.hitElementEffects);
				if ((configArray == null) | (configArray.Count == 0))
				{
					return;
				}
				if (data.entityType == EEntityType.Hero)
				{
					elementEffect = ClassManager.Get<ElementEffect>();
					configArray[1].CopyTo(elementEffect);
				}
				else
				{
					elementEffect = ClassManager.Get<ElementEffect>();
					configArray[0].CopyTo(elementEffect);
				}
				useConfigHeight = damageElementParams.useConfigHeight;
				damageEffectHeight = damageElementParams.damageEffectHeight;
			}
			if (!elementEffect.IsCurrentUnitEffect(data2 as AliveData))
			{
				if (flag)
				{
					ClassManager.Free(elementEffect);
				}
				return;
			}
			text = elementEffect.GetPath();
			if (string.IsNullOrEmpty(text))
			{
				if (flag)
				{
					ClassManager.Free(elementEffect);
				}
				return;
			}
			num = text.GetHashCode();
			if (num != -1 && num != 0L)
			{
				MyFloat zero = MyFloat.Zero;
				zero = damageEffectHeight;
				if (!useConfigHeight)
				{
					if (aliveEntity.model.GetCollisionSeparation())
					{
						if (collisionInfo.IsValid())
						{
							zero = aliveEntity.data.transform.worldToLocalMatrix.MultiplyPoint3x4(collisionInfo.collider.bounds.center).y;
						}
					}
					else
					{
						Transform transform = aliveEntity.model.GetTransform("HitPoint");
						if (transform != null)
						{
							zero = aliveEntity.data.transform.worldToLocalMatrix.MultiplyPoint3x4(transform.transform.position).y;
						}
					}
				}
				Vector3 vector = Vector3.one;
				if (elementEffect.scale != MyVector3.zero)
				{
					vector = elementEffect.scale.ToVector3();
				}
				if (elementEffect.isScaleByCfg && data is AliveData aliveData && aliveData.unitConfig != null)
				{
					vector = vector * aliveData.unitConfig.effectScale / 1000f;
				}
				EEffectRotateType rotateType = elementEffect.rotateType;
				MyQuaternion myQuaternion = MyQuaternion.identity;
				switch (rotateType)
				{
				case EEffectRotateType.Source:
					if (source != null)
					{
						myQuaternion = source.entity.data.transform.rotation.ToMyQuaternion();
					}
					break;
				case EEffectRotateType.Self:
					if (data2 != null)
					{
						myQuaternion = data2.transform.rotation.ToMyQuaternion();
					}
					break;
				case EEffectRotateType.Connection:
					if (data2 != null)
					{
						myQuaternion = MyQuaternion.LookRotation(data.transform.position - data2.transform.position);
					}
					break;
				}
				MyVector3 offset = elementEffect.offset;
				MyVector3 euler = elementEffect.euler;
				if ((string.IsNullOrEmpty(elementEffect.bindPoint) || elementEffect.bindPoint.GetHashCode() == s_none) && collisionInfo.IsValid())
				{
					if (creator.entity.data.entityType == EEntityType.Bullet)
					{
						offset = collisionInfo.point - data.transform.position;
					}
					else
					{
						FindHitPoint(zero, out var hitPoint, executor, creator, source, collisionInfo, isCharacter: true, isRemote);
						offset = hitPoint - aliveEntity.transform.worldPosition;
						if (useConfigHeight)
						{
							offset.y = aliveEntity.transform.InverseTransformPoint(attacker.entity.transform.position + new Vector3(0f, zero, 0f)).y;
						}
						else
						{
							offset.y = zero * data.transform.localScale.y;
						}
					}
					FXRandomArgs fXRandomArgs = FXRandomArgs.Get(FXRandomID(damageEffectId, damageElementParams), Vector3.zero, euler);
					aliveEntity.Transmit(ETransmitType.FXRandom, fXRandomArgs);
					offset += (aliveEntity.transform.rotation * fXRandomArgs.offset).ToVector3();
					euler = fXRandomArgs.euler;
					fXRandomArgs.Free();
				}
				else
				{
					FXRandomArgs fXRandomArgs2 = FXRandomArgs.Get(FXRandomID(damageEffectId, damageElementParams), offset, euler);
					aliveEntity.Transmit(ETransmitType.FXRandom, fXRandomArgs2);
					offset = fXRandomArgs2.offset;
					euler = fXRandomArgs2.euler;
					fXRandomArgs2.Free();
				}
				VarList varList = VarList.Get();
				CombatEffectHitProcess.HitProcessInfo hitProcessInfo = ClassManager.Get<CombatEffectHitProcess.HitProcessInfo>();
				hitProcessInfo.sourceEntityId = attacker.entity.data.entityId;
				hitProcessInfo.targetEntityId = aliveEntity.data.entityId;
				hitProcessInfo.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Element, 0, damageElementParams.elementConfigId);
				hitProcessInfo.effectBindType = (EEffectBindType)elementEffect.effectBindType;
				hitProcessInfo.path = text;
				hitProcessInfo.bindPoint = elementEffect.bindPoint;
				hitProcessInfo.offset = offset;
				hitProcessInfo.euler = (myQuaternion * Quaternion.Euler(euler)).eulerAngles;
				hitProcessInfo.duration = elementEffect.duration;
				hitProcessInfo.delayFrame = data.currentFreezeFrameCount;
				hitProcessInfo.freezeRotX = elementEffect.freezeRotX;
				hitProcessInfo.freezeRotY = elementEffect.freezeRotY;
				hitProcessInfo.freezeRotZ = elementEffect.freezeRotZ;
				hitProcessInfo.scale = vector;
				hitProcessInfo.isHitEffect = true;
				hitProcessInfo.mediaPackName = elementEffect.mediaPackName;
				hitProcessInfo.audioPackName = elementEffect.audioPackName;
				hitProcessInfo.skillId = skillId;
				hitProcessInfo.curSkillFrame = -1;
				hitProcessInfo.rotateType = rotateType;
				hitProcessInfo.timeStamp = Time.time;
				if (TDGameTable.GetData("LINK_SKILL").intVal == skillId)
				{
					hitProcessInfo.overrideOwnerType = EffectOwnerType.SelfHero;
				}
				else
				{
					hitProcessInfo.overrideOwnerType = EffectUtil.GetEffectOwnerType(attacker.GetEntity<AliveEntity>());
				}
				hitProcessInfo.playSpeedRatio = elementEffect.playSpeedRatio;
				varList.AddObject(hitProcessInfo);
				EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.HitEffect, varList);
			}
			if (flag)
			{
				ClassManager.Free(elementEffect);
			}
		}
	}

	private static void FindHitPoint(MyFloat extraY, out Vector3 hitPoint, EntityHandle p_executor, EntityHandle p_creator, EntityHandle p_source, CollisionInfo collisionInfo, bool isCharacter, bool isRemote)
	{
		int layerMask = -2147483520;
		if (!isCharacter)
		{
			layerMask = 512;
		}
		using (new ProfilerScopeName("FindHitPoint"))
		{
			float num = float.MaxValue;
			hitPoint = Vector3.zero;
			Vector3 vector = ((p_creator.entity.data.entityType == EEntityType.Item) ? p_source.entity.transform.worldPosition : p_creator.entity.transform.worldPosition) + Vector3.up * extraY;
			Vector3 center = collisionInfo.collider.bounds.center;
			int num2 = Physics.RaycastNonAlloc(vector, center - vector, s_raycastHits, 10f, layerMask);
			bool flag = false;
			for (int i = 0; i < Mathf.Min(num2, s_raycastHits.Length); i++)
			{
				RaycastHit raycastHit = s_raycastHits[i];
				if (!(raycastHit.collider != collisionInfo.collider) && Vector3.Distance(raycastHit.point, center) < num)
				{
					num = Vector3.Distance(raycastHit.point, center);
					hitPoint = raycastHit.point;
					flag = true;
				}
			}
			if (!flag || num2 == 0)
			{
				if (isRemote)
				{
					hitPoint = center;
				}
				else
				{
					hitPoint = collisionInfo.point;
				}
			}
			float damageEffectZOffect = (p_executor.entity as AliveEntity).data.unitConfig.damageEffectZOffect;
			Vector3 normalized = (hitPoint - center).normalized;
			normalized.y = 0f;
			hitPoint += normalized * damageEffectZOffect;
		}
	}

	private static int FXRandomID(int m_damageEffectId, IConfigTDamageElementParams damageElementParams)
	{
		if (m_damageEffectId > 0)
		{
			TDamageEffect id = BattleConfigManager.damageEffect.GetId(m_damageEffectId);
			if (id != null)
			{
				return id.fxRandomID;
			}
		}
		return damageElementParams?.fxRandomID ?? 0;
	}

	private static ElementEffect OverrideDamageEffect(int m_damageEffectId, out bool useConfigHeight, out float damageEffectHeight)
	{
		using (new ProfilerScopeName("OverrideDamageEffect"))
		{
			useConfigHeight = false;
			damageEffectHeight = 0f;
			if (m_damageEffectId > 0)
			{
				ElementEffect elementEffect = ClassManager.Get<ElementEffect>();
				TDamageEffect id = BattleConfigManager.damageEffect.GetId(m_damageEffectId);
				if (id != null)
				{
					useConfigHeight = id.useConfigHeight;
					damageEffectHeight = id.damageEffectHeight;
					elementEffect.effectBindType = id.effectBindType;
					elementEffect.duration = id.duration;
					elementEffect.mediaPackName = id.mediaPackName;
					elementEffect.audioPackName = id.audioPackName;
					elementEffect.rotateType = (EEffectRotateType)id.effectRotateType;
					elementEffect.bindPoint = id.point;
					elementEffect.euler = id.ListToVector3(id.euler);
					elementEffect.scale = id.ListToVector3(id.scale);
					elementEffect.offset = id.ListToVector3(id.offset);
					elementEffect.isScaleByCfg = id.isScaleByCfg;
					elementEffect.freezeRotX = id.freezeRot;
					elementEffect.freezeRotY = id.freezeRot;
					elementEffect.freezeRotZ = id.freezeRot;
					elementEffect.playSpeedRatio = ((id.playSpeedRatio > 0f) ? id.playSpeedRatio : 1f);
				}
				return elementEffect;
			}
			return null;
		}
	}

	public static void PlayFlash(EntityHandle p_executor, CollisionInfo collisionInfo, int m_burstId, List<CollisionInfo> performanceCollisionInfos)
	{
		using (new ProfilerScopeName("PlayFlash"))
		{
			if (p_executor.entity is ItemEntity || !(p_executor.entity.data is AliveData aliveData) || aliveData.unitPropertyConfig == null || p_executor.entity.data.entityType == EEntityType.Hero)
			{
				return;
			}
			if (p_executor.entity.data.entityType == EEntityType.BaseTower || p_executor.entity.data.entityType == EEntityType.DefenseTower)
			{
				BaseTransmitArgs baseTransmitArgs = ClassManager.Get<BaseTransmitArgs>();
				p_executor.entity?.Transmit(ETransmitType.ComponentFlash, baseTransmitArgs);
				baseTransmitArgs.Free();
			}
			else if (performanceCollisionInfos != null && performanceCollisionInfos.Count > 0)
			{
				for (int i = 0; i < performanceCollisionInfos.Count; i++)
				{
					CollisionInfo collisionInfo2 = performanceCollisionInfos.get_Item(i);
					if (collisionInfo2.IsValid())
					{
						p_executor.entity.handler.materialColorHandler?.Invoke(arg1: false, collisionInfo2.collisionType, collisionInfo2.point, m_burstId);
					}
				}
			}
			else
			{
				p_executor.entity.handler.materialColorHandler?.Invoke(arg1: false, collisionInfo.collisionType, collisionInfo.point, m_burstId);
			}
		}
	}

	public static void StartLocalStagger(EntityHandle p_attacker, float duration, AnimationCurve chainWeightCurve, AnimationCurve weightCurve, params string[] chainNames)
	{
		if (p_attacker != null && p_attacker.GetEntity<AliveEntity>().transform != null)
		{
			LocalStagger orAddComponent = p_attacker.GetEntity<AliveEntity>().transform.GetRawTransform().GetOrAddComponent<LocalStagger>();
			orAddComponent.chainWeightCurve = chainWeightCurve;
			orAddComponent.weightCurve = weightCurve;
			orAddComponent.Play(duration, chainNames);
		}
	}

	public static void StartBoneShaker(EntityHandle p_attacker, EntityHandle p_executor, CollisionInfo collisionInfo, TDamageElementParams.HitType m_hitType, MyFloat m_amp)
	{
		using (new ProfilerScopeName("StartBoneShaker"))
		{
			if (!collisionInfo.IsValid() || p_attacker == null || p_attacker.GetEntity<AliveEntity>().transform == null || p_executor == null || p_executor.GetEntity<AliveEntity>().transform == null || collisionInfo.entity != p_executor)
			{
				return;
			}
			AliveEntity entity = collisionInfo.entity.GetEntity<AliveEntity>();
			if (entity == null || !(entity.model is ICollider))
			{
				return;
			}
			AliveEntity entity2 = p_executor.GetEntity<AliveEntity>();
			if (p_executor.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero)
			{
				if (p_executor.GetEntity<AliveEntity>().state.GetCurrentStateType() == EFsmStateType.Ride)
				{
					_ = entity2.characterMovement.collider;
					entity2 = (entity2 as HeroEntity).data.mountPetEntity.GetEntity<AliveEntity>();
					if (entity2 == null || entity2.transform == null)
					{
						return;
					}
					collisionInfo.collider = entity2.characterMovement.collider;
				}
				else if (!p_executor.GetEntity<AliveEntity>().state.IsSwimming())
				{
					return;
				}
			}
			Vector3 dir = p_attacker.GetEntity<AliveEntity>().transform.forward;
			switch (m_hitType)
			{
			case TDamageElementParams.HitType.Left:
				dir = p_attacker.GetEntity<AliveEntity>().transform.right;
				break;
			case TDamageElementParams.HitType.Right:
				dir = -p_attacker.GetEntity<AliveEntity>().transform.right;
				break;
			}
			ReceiveDamageTransmitArgs receiveDamageTransmitArgs = ClassManager.Get<ReceiveDamageTransmitArgs>();
			receiveDamageTransmitArgs.collider = collisionInfo.collider;
			receiveDamageTransmitArgs.dir = dir;
			receiveDamageTransmitArgs.ratio = m_amp;
			entity2?.Transmit(ETransmitType.ReceiveDamage, receiveDamageTransmitArgs);
			receiveDamageTransmitArgs.Free();
		}
	}

	public static void ExecuteKnockBack(ExecuteKnockBackArgs args)
	{
		using (new ProfilerScopeName("ExecuteKnockBack"))
		{
			HitTransmitArgs hitTransmitArgs = ClassManager.Get<HitTransmitArgs>();
			hitTransmitArgs.elementUniqueId = args.elementUniqueId;
			Vector3 vector = Vector3.zero;
			Vector3 entityDirection = Vector3.zero;
			TDamageElementParams.EDamageRotateType eDamageRotateType = args.rotateType;
			if (args.executor.entity.data.freezeFrame && args.executor.entity.data.freeHitRotateType)
			{
				eDamageRotateType = TDamageElementParams.EDamageRotateType.None;
				args.entityRotateType = TDamageElementParams.EEntityRotateType.None;
			}
			Vector3 vector2 = (args.useAttackerCacheInfo ? args.attackerPosition : args.attackerData.transform.position);
			Vector3 vector3 = (args.useAttackerCacheInfo ? args.attackerForward : args.attackerData.transform.forward);
			EntityHandle entityHandle = null;
			if (eDamageRotateType == TDamageElementParams.EDamageRotateType.ForwardToControlHero || args.entityRotateType == TDamageElementParams.EEntityRotateType.ForwardToControlHero)
			{
				entityHandle = GetForwardHero(args.executeData.transform.position);
			}
			switch (eDamageRotateType)
			{
			case TDamageElementParams.EDamageRotateType.None:
				vector = args.executor.entity.transform.forward;
				break;
			case TDamageElementParams.EDamageRotateType.TowardAttacker:
				vector = (vector2 - args.executeData.transform.position).normalized;
				break;
			case TDamageElementParams.EDamageRotateType.AttackerForward:
				vector = vector3 * -1f;
				break;
			case TDamageElementParams.EDamageRotateType.ForwardToControlHero:
				vector = ((entityHandle == null || !entityHandle.IsValid()) ? args.executor.entity.transform.forward : (entityHandle.entity.transform.position - args.executeData.transform.position).normalized);
				break;
			}
			vector = Quaternion.Euler(new Vector3(0f, args.displacementRotation, 0f)) * vector;
			switch (args.entityRotateType)
			{
			case TDamageElementParams.EEntityRotateType.TowardAttacker:
				entityDirection = (vector2 - args.executeData.transform.position).normalized;
				break;
			case TDamageElementParams.EEntityRotateType.OppositeAttacker:
				entityDirection = (args.executeData.transform.position - vector2).normalized;
				break;
			case TDamageElementParams.EEntityRotateType.AttackerForward:
				entityDirection = vector3;
				break;
			case TDamageElementParams.EEntityRotateType.AttackerBackward:
				entityDirection = vector3 * -1f;
				break;
			case TDamageElementParams.EEntityRotateType.None:
				entityDirection = args.executeData.transform.forward;
				break;
			case TDamageElementParams.EEntityRotateType.ForwardToControlHero:
				entityDirection = ((entityHandle == null || !entityHandle.IsValid()) ? args.executeData.transform.forward : (entityHandle.entity.transform.position - args.executeData.transform.position).normalized);
				break;
			}
			entityDirection.y = 0f;
			hitTransmitArgs.knockBackConfig = GetBackConfig(args);
			vector.y = 0f;
			hitTransmitArgs.direction = vector;
			hitTransmitArgs.hitType = (int)args.hitType;
			hitTransmitArgs.id = args.knockBackId;
			hitTransmitArgs.hitIgnoreTimeScale = args.hitIgnoreTimeScale;
			hitTransmitArgs.entityDirection = entityDirection;
			if (args.isPreHit && args.executor.entity is MonsterEntity monsterEntity && monsterEntity.data.monsterType == EMonsterType.BOSS && monsterEntity.data.skillSyncInfo.skillState != ESkillStateType.None)
			{
				hitTransmitArgs.Free();
				return;
			}
			args.executor.entity.Transmit(ETransmitType.EnterKnockBack, hitTransmitArgs);
			hitTransmitArgs.Free();
		}
	}

	private static EntityHandle GetForwardHero(Vector3 executorPos)
	{
		EntityHandle result = null;
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			float num = float.MaxValue;
			foreach (EntityHandle player in EntityManager.GetPlayerList())
			{
				PlayerEntity entity = player.GetEntity<PlayerEntity>();
				AliveEntity aliveEntity = entity?.data?.controllingEntity?.GetEntity<AliveEntity>();
				if (aliveEntity != null)
				{
					float num2 = Vector3.Distance(aliveEntity.transform.position, executorPos);
					if (num2 < num)
					{
						num = num2;
						result = entity.data.controllingEntity;
					}
				}
			}
		}
		else
		{
			result = EntityManager.ControllingEntity;
		}
		return result;
	}

	public static TKnockBack GetBackConfig(ExecuteKnockBackArgs args)
	{
		using (new ProfilerScopeName("GetBackConfig"))
		{
			TKnockBack result = null;
			AliveData aliveData = args.executeData as AliveData;
			if (aliveData.unitConfig != null)
			{
				float battlePropertyCurrentValue = aliveData.aliveProperty.GetBattlePropertyCurrentValue(999);
				TKnockBackSubGroup knockBackConfigById = SkillUtility.GetKnockBackConfigById(args.knockBackId + aliveData.unitConfig.knockDataIndex * 100 + (int)(aliveData.controlProperty.currentMoveType - 1) * 1000, Mathf.FloorToInt((float)args.knockBackForce - battlePropertyCurrentValue));
				if (aliveData.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
				{
					if (args.isModifyKnockBackConfig)
					{
						aliveData.skillProperty.CopyKnockBackConfig(knockBackConfigById.currentMoveTypeKnockBack);
						result = ModifyKnockBackConfig(args, aliveData);
					}
					else
					{
						result = knockBackConfigById.currentMoveTypeKnockBack;
					}
				}
				else
				{
					bool flag = aliveData.characterControlProperty.swim || aliveData.characterControlProperty.IsGrounded();
					if (args.isModifyKnockBackConfig)
					{
						aliveData.skillProperty.CopyKnockBackConfig(flag ? knockBackConfigById.currentMoveTypeKnockBack : knockBackConfigById.KnockBackOnAir);
						result = ModifyKnockBackConfig(args, aliveData);
					}
					else
					{
						result = (flag ? knockBackConfigById.currentMoveTypeKnockBack : knockBackConfigById.KnockBackOnAir);
					}
				}
			}
			return result;
		}
	}

	private static TKnockBack ModifyKnockBackConfig(ExecuteKnockBackArgs args, AliveData eAliveData)
	{
		using (new ProfilerScopeName("ModifyKnockBackConfig"))
		{
			TKnockBack knockBackConfig = eAliveData.skillProperty.knockBackConfig;
			Vector3 vector = (eAliveData.characterControlProperty.IsGrounded() ? args.groundCurveRatio : args.airCurveRatio);
			float num = ((vector.x > 0f) ? (vector.y / vector.x) : 0f);
			float num2 = ((vector.x > 0f) ? (vector.z / vector.x) : 0f);
			if (vector.x >= 1f)
			{
				for (int num3 = knockBackConfig.heightCurve.length - 1; num3 >= 0; num3--)
				{
					Keyframe key = knockBackConfig.heightCurve.get_Item(num3);
					key.time *= vector.x;
					key.value *= vector.y;
					key.inTangent *= num;
					key.outTangent *= num;
					knockBackConfig.heightCurve.MoveKey(num3, key);
				}
				for (int num4 = knockBackConfig.distanceCurve.length - 1; num4 >= 0; num4--)
				{
					Keyframe key2 = knockBackConfig.distanceCurve.get_Item(num4);
					key2.time *= vector.x;
					key2.value *= vector.z;
					key2.inTangent *= num2;
					key2.outTangent *= num2;
					knockBackConfig.distanceCurve.MoveKey(num4, key2);
				}
			}
			else
			{
				for (int i = 0; i < knockBackConfig.heightCurve.length; i++)
				{
					Keyframe key3 = knockBackConfig.heightCurve.get_Item(i);
					key3.time *= vector.x;
					key3.value *= vector.y;
					key3.inTangent *= num;
					key3.outTangent *= num;
					knockBackConfig.heightCurve.MoveKey(i, key3);
				}
				for (int j = 0; j < knockBackConfig.distanceCurve.length; j++)
				{
					Keyframe key4 = knockBackConfig.distanceCurve.get_Item(j);
					key4.time *= vector.x;
					key4.value *= vector.z;
					key4.inTangent *= num2;
					key4.outTangent *= num2;
					knockBackConfig.distanceCurve.MoveKey(j, key4);
				}
			}
			knockBackConfig.duration *= vector.x;
			knockBackConfig.isLimitHeight = args.isLimitHeight;
			knockBackConfig.limitHeight = args.limitHeight;
			knockBackConfig.limitFallSpeed = args.limitFallSpeed;
			return knockBackConfig;
		}
	}
}
