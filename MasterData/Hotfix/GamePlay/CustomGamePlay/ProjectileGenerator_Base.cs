using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class ProjectileGenerator_Base : IProjectileGenerator
{
	public Entity GenerateProjectileEntity(World world, Entity ownerEntity, float3 pos, float3 rot)
	{
		ProjectileSpawnParameter projectileSpawnParameter = world.AcquireEntitySpawnParameters<ProjectileEntityFactory, ProjectileSpawnParameter>(0u);
		projectileSpawnParameter.SpawnPosition = pos;
		projectileSpawnParameter.SpawnRotation = rot;
		projectileSpawnParameter.MasterEntityId = ownerEntity.ID;
		projectileSpawnParameter.MasterPlayerId = ownerEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerId;
		return world.CreateEntity<Game>(EEntityUsage.ClientOnly, projectileSpawnParameter);
	}

	public Entity[] GenerateProjectileEntities()
	{
		return null;
	}
}
