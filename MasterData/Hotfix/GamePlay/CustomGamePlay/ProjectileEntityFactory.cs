using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ProjectileEntityFactory : EntityFactory
{
	public ProjectileEntityFactory()
	{
		SpawnParametersType = typeof(ProjectileSpawnParameter);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("Projectile");
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		base.OnInitComponent_Common(world, entity);
		InitCombatActorProjectileComponent(world, entity);
		entity.AddTag(1012);
	}

	protected override void OnInitComponent_Authority(World world, Entity entity)
	{
		base.OnInitComponent_Authority(world, entity);
		entity.AddComponent(0, (VelocityComponent comp) =>
		{
		});
		entity.AddComponent(0, (ProjectileTagComponent comp) =>
		{
		});
		entity.AddComponent(0, (EntityLifeTimeComponent comp) =>
		{
			comp.DestroyAtFrame = world.CommandFrame + 300;
		});
	}

	protected override void OnInitComponent_OnlyClient(World world, Entity entity)
	{
	}

	private void InitCombatActorProjectileComponent(World world, Entity entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = entity.GetComponent<BaseCombatActorComponent>();
		if (baseCombatActorComponent == null)
		{
			baseCombatActorComponent = entity.AddComponent<BaseCombatActorComponent>(1);
		}
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new CombatActorProjectile(world, entity);
		}
	}
}
