using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientUpdateAnimationSystem : MonoUpdateSystemBase<Game>
{
	public static bool RoleAnimationDisabled;

	private const int LOD1_HIGHFREQUENCY_QUALITYMODIFIER = 1;

	private const int LOD2_HIGHFREQUENCY_QUALITYMODIFIER = 2;

	private const int LOD3_HIGHFREQUENCY_QUALITYMODIFIER = 4;

	public ClientUpdateAnimationSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, AnimationDataComponent>.value);
	}

	protected override void OnCreate()
	{
		PuppetMasterDataSocket.IsPuppetMasterCfgOpen = GameExportDefine.CurrentQuality >= QualityForDevice.High;
	}

	public override void MonoUpdate(float deltaTime)
	{
		if (GetSingletonComponent<ReplicatedSessionComponent>().ConnectionState == EConnectionState.Connected)
		{
			World world = GetWorld();
			ITimeService service = world.GetService<ITimeService>(EServiceType.TimeService);
			Entity[] entities = m_Context.GetEntities(m_Matcher);
			int updateFrameCount = service.UpdateFrameExecuteCount();
			TimeScaleComponent singletonComponent = world.GetSingletonComponent<TimeScaleComponent>();
			deltaTime *= singletonComponent.TimeScale;
			UpdateEntitiesAnimation(world, entities, updateFrameCount, deltaTime);
		}
	}

	private void UpdateEntitiesAnimation(World world, Entity[] entities, int updateFrameCount, float deltaTime)
	{
		uint cameraOwnerEntityID = CameraUtil.GetCameraOwnerEntityID(world);
		foreach (Entity entity in entities)
		{
			if (entity.GetEntityActor<IEntityActor>() is IAnimatorProxy animProxy)
			{
				Entity entity2 = entity;
				if (WeaponUtil.IsWeaponEntity(world, entity))
				{
					entity2 = WeaponFireUtil.GetOwnerEntity(world, entity);
				}
				EAnimURO lodLevel = DetermineAnimationLOD(entity2, cameraOwnerEntityID);
				ApplyAnimationLOD(entity, animProxy, lodLevel, deltaTime, updateFrameCount);
			}
		}
	}

	private int GetUpdateFrequencyForLOD(IAnimatorProxy animProxy, AnimationDataComponent animationData, EAnimURO lodLevel, float deltaTime)
	{
		return lodLevel switch
		{
			EAnimURO.LOD1_HighFrequency => 1, 
			EAnimURO.LOD2_MediumFrequency => 2, 
			EAnimURO.LOD3_LowFrequency => 4, 
			_ => 1, 
		};
	}

	private EAnimURO DetermineAnimationLOD(Entity entity, uint cameraOwnerEntityId)
	{
		AnimationDataComponent component = entity.GetComponent<AnimationDataComponent, Game>();
		if (!(entity.GetEntityActor<IEntityActor>() is IVisibleProxy visibleProxy))
		{
			component.mVisibleState = IVisibleProxy.VisibleState.UnKnow;
			return EAnimURO.LOD6_UNKNOWN;
		}
		visibleProxy.UpdateVisibilityState();
		IVisibleProxy.VisibleState visibleState = visibleProxy.GetVisibleState();
		if (component.mVisibleState != visibleState)
		{
			component.mVisibleState = visibleState;
		}
		if (entity.ID == cameraOwnerEntityId)
		{
			return EAnimURO.LOD0_AlwaysUpdate;
		}
		if (entity.HasTag(1026) || entity.HasTag(1027))
		{
			return EAnimURO.LOD0_AlwaysUpdate;
		}
		bool flag = PawnUtil.IsRolePawn(entity);
		if (flag && (!entity.HasTag(46) || RoleAnimationDisabled))
		{
			return EAnimURO.LOD5_Frozen;
		}
		if (visibleProxy.JustBecameVisible)
		{
			return EAnimURO.LOD_ForceUpdate;
		}
		float coverageRatio = visibleProxy.CoverageRatio;
		bool flag2 = coverageRatio > 0.01f;
		int distanceLOD = component.distanceLOD;
		if ((visibleState & IVisibleProxy.VisibleState.Translucent) != 0)
		{
			if (flag)
			{
				if ((visibleState & IVisibleProxy.VisibleState.OutsideFrustum) != 0)
				{
					return EAnimURO.LOD4_TickOnly;
				}
				if ((visibleState & IVisibleProxy.VisibleState.Occluded) != 0)
				{
					return EAnimURO.LOD2_MediumFrequency;
				}
				if (distanceLOD < 2)
				{
					return EAnimURO.LOD1_HighFrequency;
				}
				return EAnimURO.LOD3_LowFrequency;
			}
		}
		else if ((visibleState & (IVisibleProxy.VisibleState.OutsideFrustum | IVisibleProxy.VisibleState.OutOfRange | IVisibleProxy.VisibleState.Occluded)) != 0)
		{
			if (!flag2)
			{
				return EAnimURO.LOD5_Frozen;
			}
			return EAnimURO.LOD4_TickOnly;
		}
		if (flag2)
		{
			if (coverageRatio > 0.4f || (flag && coverageRatio > 0.1f))
			{
				return EAnimURO.LOD1_HighFrequency;
			}
			if (coverageRatio > 0.1f)
			{
				return EAnimURO.LOD2_MediumFrequency;
			}
		}
		return distanceLOD switch
		{
			0 => EAnimURO.LOD1_HighFrequency, 
			1 => EAnimURO.LOD2_MediumFrequency, 
			2 => EAnimURO.LOD3_LowFrequency, 
			_ => EAnimURO.LOD4_TickOnly, 
		};
	}

	private void ApplyAnimationLOD(Entity entity, IAnimatorProxy animProxy, EAnimURO lodLevel, float deltaTime, int updateFrameCount)
	{
		AnimationDataComponent component = entity.GetComponent<AnimationDataComponent, Game>();
		component.openRagDoll = IsOpenRagDoll(entity, component);
		component.mEAnimURO = lodLevel;
		switch (lodLevel)
		{
		case EAnimURO.LOD0_AlwaysUpdate:
			animProxy.ChangeAnimatorCullingMode(CAnimatorCullingMode.AlwaysAnimate);
			animProxy.AnimationUpdate(deltaTime);
			component.timeSinceLastUpdate = 0f;
			break;
		case EAnimURO.LOD_ForceUpdate:
			animProxy.ChangeAnimatorCullingMode(CAnimatorCullingMode.AlwaysAnimate);
			animProxy.ForceRebindAndAnimate();
			animProxy.AnimationUpdate(deltaTime);
			component.timeSinceLastUpdate = 0f;
			break;
		case EAnimURO.LOD1_HighFrequency:
			animProxy.ChangeAnimatorCullingMode(CAnimatorCullingMode.CullUpdateTransforms);
			animProxy.AnimationUpdate(deltaTime);
			component.timeSinceLastUpdate = 0f;
			break;
		case EAnimURO.LOD2_MediumFrequency:
			animProxy.ChangeAnimatorCullingMode(CAnimatorCullingMode.CullUpdateTransforms);
			component.timeSinceLastUpdate += deltaTime;
			if (component.timeSinceLastUpdate > 0.1f)
			{
				animProxy.AnimationUpdate(component.timeSinceLastUpdate, lowUpdateRateEnabled: true);
				component.timeSinceLastUpdate = 0f;
			}
			break;
		case EAnimURO.LOD3_LowFrequency:
			animProxy.ChangeAnimatorCullingMode(CAnimatorCullingMode.CullUpdateTransforms);
			component.timeSinceLastUpdate += deltaTime;
			if (component.timeSinceLastUpdate > 0.17f)
			{
				animProxy.AnimationUpdate(component.timeSinceLastUpdate, lowUpdateRateEnabled: true);
				component.timeSinceLastUpdate = 0f;
			}
			break;
		case EAnimURO.LOD4_TickOnly:
			animProxy.ChangeAnimatorCullingMode(CAnimatorCullingMode.CullUpdateTransforms);
			animProxy.AnimationUpdate(0f, lowUpdateRateEnabled: true);
			break;
		case EAnimURO.LOD5_Frozen:
			animProxy.ChangeAnimatorCullingMode(CAnimatorCullingMode.CullCompletely);
			animProxy.AnimationUpdate(0f, lowUpdateRateEnabled: true);
			break;
		}
	}

	private bool IsOpenRagDoll(Entity entity, AnimationDataComponent animationDataComponent)
	{
		if (!PuppetMasterDataSocket.IsPuppetMasterCfgOpen || !PawnUtil.IsRolePawn(entity))
		{
			return false;
		}
		if ((animationDataComponent.mVisibleState & (IVisibleProxy.VisibleState.OutsideFrustum | IVisibleProxy.VisibleState.OutOfRange | IVisibleProxy.VisibleState.Occluded)) != 0)
		{
			return false;
		}
		return animationDataComponent.distanceLOD <= 0;
	}
}
