using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class CameraEntityFactory : EntityFactory
{
	public CameraEntityFactory()
	{
		SpawnParametersType = typeof(BaseSceneEntitySpawnParameters);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EEntityArchetype.Camera;
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		base.OnInitComponent_Common(world, entity);
		entity.AddTag(1010);
	}

	protected override void OnInitComponent_OnlyClient(World world, Entity entity)
	{
		entity.AddComponent<CameraInfoComponent, Game>(1);
		world.GetSingletonComponent<FastToolComponent>().CameraEntityId = entity.ID;
	}
}
