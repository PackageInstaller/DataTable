using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class CombatActorAoe : CombatActor
{
	public CombatActorAoe(World world, Entity attachedEntity)
		: base(world, attachedEntity)
	{
	}

	public override void OnInitialize(params object[] args)
	{
		if (AttachedWorld.IsRunningDedicatedServer())
		{
			AllAoeDataComponent singletonComponent = AttachedWorld.GetSingletonComponent<AllAoeDataComponent>();
			AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(AttachedEntity.ID);
			if (singletonComponent.GetAoeModelInfoWithEntity(AttachedEntity.ID).bIsNeedCreateOnGround)
			{
				float3 position = aoeDataInfoWithEntity.Position;
				position.y += 0.05f;
				float3 endTrace = position + float3.down * 50f;
				ImpactInfo impactInfo = new ImpactInfo();
				if (AttachedWorld.GetService<IPhysicsService>(EServiceType.PhysicsService).SingleLineCheck(AttachedWorld, position, endTrace, PhysicsLayerDefine.GetAoeGroundCheckFlag(), ref impactInfo))
				{
					aoeDataInfoWithEntity.Position = impactInfo.HitLocation + impactInfo.HitNormal * 0.08f;
				}
			}
		}
		else if (AttachedWorld.IsRunningClient())
		{
			GamePlayTagComponent component = AttachedEntity.GetComponent<GamePlayTagComponent, Game>();
			AoeNetDataComponent component2 = AttachedEntity.GetComponent<AoeNetDataComponent, Game>();
			if (component != null && component2 != null && AttachedWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoe.DataMap.TryGetValue(component2.AoeId, out var value))
			{
				for (int i = 0; i < value.AoeTagList.Count; i++)
				{
					component.m_GamePlayTagContainer.AddTag(AttachedWorld, value.AoeTagList[i]);
				}
			}
		}
		AoeTransformLerpComponent component3 = AttachedEntity.GetComponent<AoeTransformLerpComponent, Game>();
		if (component3 != null)
		{
			component3.FinishInit = true;
		}
	}

	public void DestroyAoeImmediately()
	{
		AoeDataInfo aoeDataInfoWithEntity = AttachedWorld.GetSingletonComponent<AllAoeDataComponent>().GetAoeDataInfoWithEntity(AttachedEntity.ID);
		if (aoeDataInfoWithEntity != null)
		{
			aoeDataInfoWithEntity.bIsNeedForceRemove = true;
		}
	}

	public void DestroyAoeDelay(float delay)
	{
		AoeDataInfo aoeDataInfoWithEntity = AttachedWorld.GetSingletonComponent<AllAoeDataComponent>().GetAoeDataInfoWithEntity(AttachedEntity.ID);
		if (aoeDataInfoWithEntity != null && (aoeDataInfoWithEntity.TimeDelayDestroy == 0f || aoeDataInfoWithEntity.TimeDelayDestroy > delay))
		{
			aoeDataInfoWithEntity.TimeDelayDestroy = delay;
		}
	}

	public override void OnExecute()
	{
	}

	public override void OnShutDown()
	{
		DestroyAoeImmediately();
	}

	public override float3 GetLogicPos()
	{
		return AttachedEntity.GetComponent<AoeNetDataComponent, Game>().Position;
	}

	public override quaternion GetLogicRotation()
	{
		return quaternion.LookRotation(AttachedEntity.GetComponent<AoeNetDataComponent, Game>().ForwardVector, float3.up);
	}

	public override float3 GetLogicForwardVector()
	{
		return AttachedEntity.GetComponent<AoeNetDataComponent, Game>().ForwardVector;
	}
}
