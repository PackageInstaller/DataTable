#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class TurretEntityFactory : EntityFactory
{
	public TurretEntityFactory()
	{
		SpawnParametersType = typeof(TurretEntitySpawnParameters);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("Turret");
	}

	protected override void OnBeginPlayEntity(World world, Entity entity)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			entity.GetComponent<AIPerceptionSourceComponent, Game>().SourceType = (PerceptionSourceType)24;
			entity.ModifyComponent<AIPerceptionSourceComponent, Game>(1);
		}
	}

	protected override void OnInitComponent_OnlyServer(World world, Entity entity)
	{
		base.OnInitComponent_OnlyServer(world, entity);
		entity.AddComponent<PropertyComponent, Game>(0, (PropertyComponent comp) =>
		{
			comp.OwnerId = entity.ID;
		}).Initialize(world);
		entity.AddComponent<AIPerceptionSourceComponent, Game>(1);
		entity.AddComponent<HateTargetComponent, Game>(1);
		entity.AddComponent<PawnSetupParamComponent, Game>(1);
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		base.OnInitComponent_Common(world, entity);
		entity.AddTag(1018);
		entity.AddTag(36);
		InitBuffAndSkill(world, entity);
		InitCombatActorPlayerComponent(world, entity);
	}

	protected override void OnInitComponent_OnlyClient(World world, Entity entity)
	{
		base.OnInitComponent_OnlyClient(world, entity);
		PropertyComponent component = entity.GetComponent<PropertyComponent>();
		if (component != null)
		{
			component.Initialize(world);
		}
		else
		{
			Log.Error($"Entity {entity.ID} not have PropertyComponent");
		}
	}

	private void InitBuffAndSkill(World world, Entity entity)
	{
		entity.AddComponent<BuffComponent, Game>(1).Initialize();
		entity.AddComponent<PassiveSkillComponent, Game>(1).Initialize();
		entity.AddComponent<PassiveCommandIDComponent, Game>(0, (PassiveCommandIDComponent comp) =>
		{
			comp.OwnerEntityId = entity.ID;
			comp.initialize();
		});
		entity.AddComponent<RepPropertyComponent, Game>(1);
		entity.AddComponent(0, (StatusEffectComponent comp) =>
		{
			comp.OwnerEntityId = entity.ID;
		});
	}

	protected override void OnInitComponent_Authority(World world, Entity entity)
	{
		base.OnInitComponent_Authority(world, entity);
		TurretEntitySpawnParameters spawnparam = m_SpawnParameter as TurretEntitySpawnParameters;
		entity.AddComponent<TransformPositionComponent, Game>(0, (TransformPositionComponent comp) =>
		{
			comp.LogicPosition = spawnparam.SpawnPosition;
			comp.EnableInterpolate = true;
		});
		entity.AddComponent<TransformRotationComponent, Game>(0, (TransformRotationComponent comp) =>
		{
			comp.LogicRotation = spawnparam.SpawnRotation;
			comp.EnableInterpolate = true;
		});
		entity.AddComponent<TurretAvatarInfoComponent, Game>(0, (TurretAvatarInfoComponent comp) =>
		{
			comp.UniqueID = spawnparam.UniqueID;
			comp.GroupId = spawnparam.GroupId;
			comp.Index = spawnparam.Index;
			comp.IsMainBase = spawnparam.IsMainBase;
			comp.LinkIndexLst.AddRange(spawnparam.LinkIndexLst);
		});
		entity.AddComponent<ActorEventComponent, Game>(1);
	}

	private void InitCombatActorPlayerComponent(World world, Entity entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = entity.GetComponent<BaseCombatActorComponent>();
		if (baseCombatActorComponent == null)
		{
			baseCombatActorComponent = entity.AddComponent<BaseCombatActorComponent>(1);
		}
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new CombatActorTurret(world, entity);
		}
	}
}
