#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class BulletManagerSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	public BulletManagerSystem(IMatcher matcher)
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, BulletDataComponent>.value, ComponentIndex<Game, BulletModelDataComponent>.value))
	{
	}

	public void Initialize()
	{
		BulletBehaviorLibrary.InitBulletBehaviorLibraryWithJson(GetWorld());
	}

	public BulletManagerSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, BulletDataComponent>.value, ComponentIndex<Game, BulletModelDataComponent>.value);
	}

	public override void Execute()
	{
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		World world = GetWorld();
		if (world.IsRunningDedicatedServer() && PassiveSkillUtils.PassiveDataAnalysis != null)
		{
			if (BulletDataAnalysis._BulletDataAnalysis == null)
			{
				BulletDataAnalysis._BulletDataAnalysis = new BulletDataAnalysis();
			}
			BulletDataAnalysis._BulletDataAnalysis.ResetFrameCount(world);
		}
		for (int num = entities.Length - 1; num >= 0; num--)
		{
			Entity entity = entities[num];
			BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
			if (!component.bIsNeedToRemove)
			{
				HandleBulletSingleEntity(entity, world);
			}
			if (component.bIsNeedToRemove)
			{
				if (world.IsRunningDedicatedServer() || world.IsStandalone)
				{
					world.DestroyEntity(entity);
				}
				else if (((EntityIdentity)entity.ID).Usage == EEntityUsage.ClientOnly)
				{
					world.DestroyEntity(entity);
				}
			}
		}
	}

	private void HandleBulletSingleEntity(Entity? bullet, World world)
	{
		BulletDataComponent bulletDataComponent = bullet?.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent bulletModelDataComponent = bullet?.GetComponent<BulletModelDataComponent, Game>();
		if (bullet == null || bulletDataComponent == null || bulletModelDataComponent == null || world == null)
		{
			return;
		}
		float currentFrameCommandFrameInterval = world.CurrentFrameCommandFrameInterval;
		List<bool> list = CollectionPool<List<bool>, bool>.Get();
		if (bulletDataComponent.bIsFirstCreate)
		{
			OnCreateBulletArgs oneObject = CommonObjectPool.Instance().GetOneObject<OnCreateBulletArgs>();
			oneObject.Init(bulletDataComponent.BulletId);
			PassiveSkillUtils.DoCommand(GetWorld(), bulletDataComponent.OwnerEntityId, bulletDataComponent.OwnerEntityId, CommandID.ECreateBullet, oneObject);
			bulletDataComponent.bIsFirstCreate = false;
			if (bulletModelDataComponent.bulletModelBehavior.BulletBehaviorDic.TryGetValue(EBulletBehaviorType.EBulletOnCreate, out List<BulletBenchMarkBehaviorBase> value) && value != null)
			{
				for (int i = 0; i < value.Count; i++)
				{
					value[i]?.DoExecute(EBulletBehaviorType.EBulletOnCreate);
				}
			}
			if (world.IsRunningDedicatedServer())
			{
				GameBulletEvent oneObject2 = CommonObjectPool.Instance().GetOneObject<GameBulletEvent>();
				oneObject2.Init(bulletDataComponent.BulletId, bulletDataComponent.OwnerEntityId);
				GameStatisEventUtil.AddEvent(world, oneObject2);
			}
		}
		bulletDataComponent.LastPosition = bulletDataComponent.Position;
		float3 zero = float3.zero;
		float3 zero2 = float3.zero;
		if (bulletModelDataComponent.bulletModelBehavior.OnBulletTweenBehaviorList != null)
		{
			for (int j = 0; j < bulletModelDataComponent.bulletModelBehavior.OnBulletTweenBehaviorList.Count; j++)
			{
				if (bulletModelDataComponent.bulletModelBehavior.OnBulletTweenBehaviorList[j] != null && (bulletModelDataComponent.bulletModelBehavior.OnBulletTweenBehaviorList[j].GetExecuteState() & bulletDataComponent.BulletCurState) == bulletDataComponent.BulletCurState)
				{
					float3 float5 = bulletModelDataComponent.bulletModelBehavior.OnBulletTweenBehaviorList[j].DoTween(out var notChangeDirectionDelta);
					zero += float5;
					zero2 += notChangeDirectionDelta;
				}
			}
		}
		bulletDataComponent.Position += zero;
		float3 x = bulletDataComponent.Position - bulletDataComponent.LastPosition;
		if (math.length(x) > 0.001f)
		{
			bulletDataComponent.ForwardVector = math.normalize(x);
		}
		bulletDataComponent.Position += zero2;
		if (bulletModelDataComponent.bulletModelBehavior.BulletBehaviorDic.TryGetValue(EBulletBehaviorType.EBulletTick, out List<BulletBenchMarkBehaviorBase> value2) && value2 != null)
		{
			int count = value2.Count;
			for (int k = 0; k < count; k++)
			{
				BulletBenchMarkBehaviorBase bulletBenchMarkBehaviorBase = value2[k];
				if (bulletBenchMarkBehaviorBase != null)
				{
					bulletBenchMarkBehaviorBase.TickTimeHandle += world.CurrentFrameCommandFrameInterval;
					if (bulletBenchMarkBehaviorBase.TickTimeHandle >= bulletBenchMarkBehaviorBase.TickTime)
					{
						bulletBenchMarkBehaviorBase.DoExecute(EBulletBehaviorType.EBulletTick);
						bulletBenchMarkBehaviorBase.TickTimeHandle -= bulletBenchMarkBehaviorBase.TickTimeHandle;
					}
				}
			}
		}
		bool flag = false;
		if (bulletModelDataComponent.bulletModelBehavior.OnBulletCheckHitBehaviorList != null)
		{
			bulletDataComponent.hitResultList.Clear();
			for (int l = 0; l < bulletModelDataComponent.bulletModelBehavior.OnBulletCheckHitBehaviorList.Count; l++)
			{
				if (bulletModelDataComponent.bulletModelBehavior.OnBulletCheckHitBehaviorList[l] != null && bulletModelDataComponent.bulletModelBehavior.OnBulletCheckHitBehaviorList[l].DoCheck())
				{
					flag = true;
				}
			}
			if (flag)
			{
				if (bulletModelDataComponent.bulletModelBehavior.OnBulletTweenBehaviorList != null)
				{
					for (int m = 0; m < bulletModelDataComponent.bulletModelBehavior.OnBulletTweenBehaviorList.Count; m++)
					{
						if (bulletModelDataComponent.bulletModelBehavior.OnBulletTweenBehaviorList[m] != null)
						{
							FBulletOnHitResult fBulletOnHitResult = bulletModelDataComponent.bulletModelBehavior.OnBulletTweenBehaviorList[m].DoPreOnHit();
							list.Add(fBulletOnHitResult.bIsNeedDestroyThisHit);
							if (fBulletOnHitResult.bIsInterruptOnHit)
							{
								break;
							}
						}
					}
				}
				if (bulletModelDataComponent.bulletModelBehavior.BulletBehaviorDic.TryGetValue(EBulletBehaviorType.EBulletOnHit, out List<BulletBenchMarkBehaviorBase> value3) && value3 != null)
				{
					for (int n = 0; n < value3.Count; n++)
					{
						value3[n]?.DoExecute(EBulletBehaviorType.EBulletOnHit);
					}
				}
				if (bulletModelDataComponent.bulletModelBehavior.OnBulletTweenBehaviorList != null)
				{
					for (int num = 0; num < bulletModelDataComponent.bulletModelBehavior.OnBulletTweenBehaviorList.Count; num++)
					{
						if (bulletModelDataComponent.bulletModelBehavior.OnBulletTweenBehaviorList[num] != null)
						{
							bulletModelDataComponent.bulletModelBehavior.OnBulletTweenBehaviorList[num].DoAfterOnHit();
						}
					}
				}
				PlayHitEffectAndDecal(GetWorld(), bullet, bulletDataComponent, bulletModelDataComponent);
			}
		}
		bulletDataComponent.AccumulateDistance += math.distance(bulletDataComponent.Position, bulletDataComponent.LastPosition);
		bulletDataComponent.existTime += currentFrameCommandFrameInterval;
		bool flag2 = false;
		if (BDUtils.CheckNan(bulletDataComponent.Position))
		{
			flag2 = true;
			bulletDataComponent.Position = float3.zero;
			bulletDataComponent.ForwardVector = float3.forward;
			Log.Error($"[Bullet] found Position nan, reset to 0,0,0 and remove!!! Bullet ID:{bulletDataComponent.BulletId}, Position:{bulletDataComponent.Position}");
		}
		if ((bulletDataComponent.existTime >= bulletModelDataComponent.Model.MaxDuration || (!list.Contains(item: false) && list.Count > 0) || (bulletModelDataComponent.Model.bIsOpenMaxMoveDistanceCheck && bulletDataComponent.AccumulateDistance >= (float)bulletModelDataComponent.Model.MaxMoveDistance) || bulletDataComponent.bIsBindLifeEnd) | flag2)
		{
			if (bulletModelDataComponent.bulletModelBehavior.BulletBehaviorDic.TryGetValue(EBulletBehaviorType.EBulletOnRemoved, out List<BulletBenchMarkBehaviorBase> value4) && value4 != null)
			{
				if (flag && bulletDataComponent.hitResultList.Count > 0 && bulletDataComponent.hitResultList[0].Distance >= 0.01f)
				{
					bulletDataComponent.Position = bulletDataComponent.hitResultList[0].HitLocation + BDUtils.NormalizeSafe(bulletDataComponent.hitResultList[0].HitNormal) * 0.05f;
				}
				for (int num2 = 0; num2 < value4.Count; num2++)
				{
					value4[num2]?.DoExecute(EBulletBehaviorType.EBulletOnRemoved);
				}
			}
			bulletDataComponent.bIsNeedToRemove = true;
			GetWorld()?.GetEntityActor<IBulletActor>(bullet)?.OnLogicEntityDestroy(bulletDataComponent.Position);
		}
		if (!world.IsStandalone)
		{
			SendBulletInfoReliableImpl(bullet, world, bulletDataComponent);
		}
		CollectionPool<List<bool>, bool>.Release(list);
	}

	private static void SendBulletInfoReliableImpl(Entity bullet, World world, BulletDataComponent bulletDataComp)
	{
		if ((bulletDataComp.bIsNeedTransportInfo || (bulletDataComp.bIsNeedToRemove && bulletDataComp.bIsOtherLifeBinded)) && ReliableMsgManager.Alloc(ReliableEventIndex<SendBulletInfoReliable>.Index) is SendBulletInfoReliable sendBulletInfoReliable)
		{
			sendBulletInfoReliable.RequestFrame = 0u;
			sendBulletInfoReliable.BulletEntityId = bullet.ID;
			sendBulletInfoReliable.Position = bulletDataComp.Position;
			sendBulletInfoReliable.bIsNeedDestory = bulletDataComp.bIsNeedToRemove;
			ReliableEventUtil.ClientSendReliableEvent(world, sendBulletInfoReliable);
		}
	}

	public void PlayHitEffectAndDecal(World OwnerWorld, Entity bulletEntity, BulletDataComponent bulletData, BulletModelDataComponent modelData)
	{
		ImpactInfo impactInfo = bulletData.hitResultList[0];
		int materialId = (int)impactInfo.materialId;
		int hitMaterialEffectID = modelData.Model.HitMaterialEffectID;
		TbPhysicsMaterialEffectConfig tbPhysicsMaterialEffectConfig = OwnerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPhysicsMaterialEffectConfig;
		if (tbPhysicsMaterialEffectConfig.DataMap.ContainsKey(hitMaterialEffectID) && tbPhysicsMaterialEffectConfig.DataMap[hitMaterialEffectID].MaterialEffectIDMap.TryGetValue(materialId, out var value))
		{
			if (OwnerWorld.IsRunningClient() && ImpactDecalUtil.CanSpawnHitEffect(OwnerWorld, impactInfo.HitLocation))
			{
				VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
				oneObject.VFXIndexId = value;
				oneObject.VFXTypeId = 3u;
				oneObject.ReceiverEntityId = impactInfo.HitEntityId;
				oneObject.SpawnerEntityId = bulletEntity.ID;
				oneObject.Position = impactInfo.HitLocation;
				oneObject.Scale = new float3(1f, 1f, 1f);
				oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
				{
					Source = EVFXSpawnSource.Hit,
					HintID = bulletData.BulletId
				};
				VFXUtils.SpawnAsyncVFX(OwnerWorld, oneObject);
			}
		}
		else if (OwnerWorld.IsRunningClient())
		{
			(bulletEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor as CombatActorBullet)?.BulletActor.PlayHitAndDecalEffectOptional(bulletData.hitResultList[0]);
		}
	}
}
