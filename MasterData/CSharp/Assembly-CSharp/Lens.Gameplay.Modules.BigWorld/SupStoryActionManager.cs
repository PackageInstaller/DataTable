using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SupStoryActionManager : Singleton<SupStoryActionManager>
{
	private struct MonsterPoint(float radius, Vector3 position, int entityId)
	{
		public float Radius = radius;

		public Vector3 Position = position;

		public int entityId = entityId;
	}

	public static void CloseEntityAI()
	{
		foreach (EntityHandle allMonster in EntityManager.GetAllMonsters())
		{
			AliveEntity entity = allMonster.GetEntity<AliveEntity>();
			if (entity.data.aliveState == EEntityAliveState.Alive)
			{
				entity.PauseAI();
			}
		}
		foreach (EntityHandle allPet in EntityManager.GetAllPets())
		{
			AliveEntity entity2 = allPet.GetEntity<AliveEntity>();
			if (entity2.data.aliveState == EEntityAliveState.Alive)
			{
				entity2.PauseAI();
			}
		}
	}

	public static void OpenEntityAI()
	{
		foreach (EntityHandle allMonster in EntityManager.GetAllMonsters())
		{
			AliveEntity entity = allMonster.GetEntity<AliveEntity>();
			if (entity.data.aliveState == EEntityAliveState.Alive)
			{
				entity.ResumeAI();
			}
		}
		foreach (EntityHandle allPet in EntityManager.GetAllPets())
		{
			AliveEntity entity2 = allPet.GetEntity<AliveEntity>();
			if (entity2.data.aliveState == EEntityAliveState.Alive)
			{
				entity2.ResumeAI();
			}
		}
	}

	public static void StopSkill()
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			Entity entity = allEntity.entity;
			if (entity is AliveEntity aliveEntity && aliveEntity.IsValid() && aliveEntity.data.aliveState == EEntityAliveState.Alive)
			{
				entity.Transmit(ETransmitType.SkillStop, null);
				entity.Transmit(ETransmitType.StopSkillEffect, null);
			}
		}
	}

	public static void ClearAllBullets()
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity.entity is BulletEntity bulletEntity && bulletEntity.IsValid() && bulletEntity.data.IsRunning())
			{
				bulletEntity.data.SetBulletState(EBulletState.Dead);
			}
		}
		BulletShootManager.Clear();
	}

	public static void ClearAllSummonEntity()
	{
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		List<Entity> list = AzurCollectionPool<List<Entity>, Entity>.Get();
		foreach (EntityHandle item in allEntities)
		{
			if (item.entity is AliveEntity aliveEntity && aliveEntity.IsValid() && aliveEntity.data.summonProperty.IsSummon() && aliveEntity.data.aliveState == EEntityAliveState.Alive)
			{
				list.Add(aliveEntity);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			EntityManager.RemoveImmediateEntityWithEntityId(list.get_Item(i).data.entityId);
		}
		list.Clear();
		AzurCollectionPool<List<Entity>, Entity>.Release(list);
	}

	public static void ControlAllSummonEntityShowOrHide(bool show)
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity.entity is AliveEntity aliveEntity && aliveEntity.IsValid() && aliveEntity.data.summonProperty.IsSummon() && aliveEntity.data.aliveState == EEntityAliveState.Alive)
			{
				aliveEntity.SetLogicActive(show, EntityVisibleData.EEntityVisibleSourceType.SupStoryActionManager);
				aliveEntity.SetObjActive(show, EntityVisibleData.EEntityVisibleSourceType.SupStoryActionManager);
				aliveEntity.SetColliderActive(show, EntityVisibleData.EEntityVisibleSourceType.SupStoryActionManager);
			}
		}
	}

	public static void ForceTmpPauseInput(bool pause)
	{
		TmpPauseInputArgs tmpPauseInputArgs = ClassManager.Get<TmpPauseInputArgs>();
		tmpPauseInputArgs.pause = pause;
		ExternalManager.DispatchEvent(EExternalEventType.TmpPauseInput, tmpPauseInputArgs);
		ClassManager.Free(tmpPauseInputArgs);
	}

	public static void ShowAllAliveEntity(bool show)
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity.entity is AliveEntity aliveEntity && aliveEntity.IsValid() && aliveEntity.data.aliveState == EEntityAliveState.Alive)
			{
				AzurWorld.visbleMgr.SetEntityVisibleForStoryRender(show, aliveEntity.data.entityId);
			}
		}
	}

	public static void ShowAllAliveEntitySkillEffect(bool show)
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity.entity is AliveEntity aliveEntity && aliveEntity.IsValid() && aliveEntity.data.aliveState == EEntityAliveState.Alive)
			{
				aliveEntity.SetEffectActive(!show, EEffectHiddenType.SkillHidden);
			}
		}
	}

	public static void SetBattleAliveEntityPos(EEntityType type, StoryReturnCharacterInfo info)
	{
		switch (type)
		{
		case EEntityType.Monster:
			if (info.replaceEntity != null && info.replaceEntity.IsValid() && info.replaceEntity.GetEntity<AliveEntity>().data.aliveState == EEntityAliveState.Alive)
			{
				info.replaceEntity.GetEntity<AliveEntity>().SafeSetPosition(info.worldPosition);
				if (info.IsEnableRot)
				{
					info.replaceEntity.GetEntity<AliveEntity>().SetRotation(Quaternion.Euler(info.worldRotation));
				}
				if (info.IsEnableScale)
				{
					info.replaceEntity.GetEntity<AliveEntity>().SetScale(info.Scale);
				}
				BackToState(info.replaceEntity.GetEntity<AliveEntity>(), info);
				LookAtCameraTacticsManager.SetEndLookAtCamera();
			}
			break;
		case EEntityType.Hero:
		case EEntityType.Mount:
		{
			if (WorldSceneManager.FindNearestNavPoint(info.worldPosition, out var _nearest2, 5f))
			{
				AliveEntity entity3 = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
				entity3.SafeSetPosition(_nearest2);
				if (info.IsEnableRot)
				{
					entity3.SetRotation(Quaternion.Euler(info.worldRotation));
				}
				if (info.IsEnableScale)
				{
					entity3.SetScale(info.Scale);
				}
			}
			BackToState(EntityManager.ControllingEntity.GetEntity<AliveEntity>(), info);
			break;
		}
		case EEntityType.Pet:
		{
			if (EntityManager.ControllingPetEntity == null || !EntityManager.ControllingPetEntity.IsValid())
			{
				break;
			}
			PetEntity entity = EntityManager.ControllingPetEntity.GetEntity<PetEntity>();
			if (entity == null || !entity.GetPetHideShowIcon())
			{
				break;
			}
			if (WorldSceneManager.FindNearestNavPoint(info.worldPosition, out var _nearest, 5f))
			{
				AliveEntity entity2 = EntityManager.ControllingPetEntity.GetEntity<AliveEntity>();
				entity2.SafeSetPosition(_nearest);
				if (info.IsEnableRot)
				{
					entity2.SetRotation(Quaternion.Euler(info.worldRotation));
				}
				if (info.IsEnableScale)
				{
					entity2.SetScale(info.Scale);
				}
			}
			BackToState(entity, info);
			break;
		}
		}
	}

	private static void BackToState(AliveEntity entity, StoryReturnCharacterInfo info)
	{
		if (!info.IsBackToState || entity == null)
		{
			return;
		}
		if (info.BackStateType == EFsmStateType.BattleSpecialIdle)
		{
			using (BattleSpecialIdleArgs battleSpecialIdleArgs = ClassManager.Get<BattleSpecialIdleArgs>())
			{
				battleSpecialIdleArgs.stateName = info.BackStateName;
				battleSpecialIdleArgs.duration = info.BackStateDuration;
				entity.state.ForceChangeState(EFsmStateType.BattleSpecialIdle, checkEnterAndLeave: false, battleSpecialIdleArgs);
				return;
			}
		}
		entity.state.ForceChangeState(info.BackStateType);
		entity.Play(info.BackStateName);
	}

	private static Vector3 PlacePointIterationDelegate(FindPointCheckParam param, int iterationCount)
	{
		return Quaternion.Euler(0f, iterationCount * 60, 0f) * (param.startPoint - param.targetPoint).toXZ() + param.targetPoint;
	}

	private static List<MonsterPoint> DistributeCircles(Vector3 center, List<MonsterEntity> monsters, out float layerRadius, int maxAttemptsPerCircle)
	{
		List<MonsterPoint> list = new List<MonsterPoint>();
		layerRadius = 0f;
		monsters.Sort((MonsterEntity monsterEntity, MonsterEntity b) => b.characterMovement.radius.CompareTo(monsterEntity.characterMovement.radius));
		if (monsters.Count == 1)
		{
			list.Add(new MonsterPoint(monsters.get_Item(0).characterMovement.radius, center, monsters.get_Item(0).data.entityId));
			return list;
		}
		foreach (MonsterEntity monster in monsters)
		{
			MonsterPoint item = new MonsterPoint(monster.characterMovement.radius, Vector3.zero, monster.data.entityId);
			bool flag = false;
			for (int num = 0; num < maxAttemptsPerCircle; num++)
			{
				float num2 = UnityEngine.Random.Range(layerRadius, layerRadius + monster.characterMovement.radius);
				float f = UnityEngine.Random.Range(0f, MathF.PI * 2f);
				Vector3 a = (item.Position = center + new Vector3(Mathf.Cos(f) * num2, 0f, Mathf.Sin(f) * num2));
				bool flag2 = false;
				foreach (MonsterPoint item2 in list)
				{
					float num3 = monster.characterMovement.radius + item2.Radius;
					if (Vector3.Distance(a, item2.Position) < num3)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				list.Add(item);
				layerRadius = Mathf.Max(layerRadius, Vector3.Distance(item.Position, center) + monster.characterMovement.radius);
			}
		}
		return list;
	}
}
