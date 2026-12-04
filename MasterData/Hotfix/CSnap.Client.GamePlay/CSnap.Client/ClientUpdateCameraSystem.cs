using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientUpdateCameraSystem : MonoUpdateSystemBase<Game>
{
	public ClientUpdateCameraSystem()
		: base((IMatcher)null)
	{
	}

	public override void MonoUpdate(float deltaTime)
	{
		World world = GetWorld();
		FastToolComponent singletonComponent = world.GetSingletonComponent<FastToolComponent>();
		float timeScale = world.GetSingletonComponent<TimeScaleComponent>().TimeScale;
		float deltaTime2 = deltaTime * timeScale;
		Entity entity = world.GetEntity(singletonComponent.CameraEntityId);
		if (entity != null)
		{
			(entity.GetEntityActor<IEntityActor>() as ICameraActor)?.CameraMonoUpdate(deltaTime2);
		}
	}
}
