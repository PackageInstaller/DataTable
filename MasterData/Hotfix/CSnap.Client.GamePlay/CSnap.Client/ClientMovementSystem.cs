using CSnap.Core;
using CustomGamePlay;
using Entitas;
using KinematicCharacterController;

namespace CSnap.Client;

public class ClientMovementSystem : MovementSystem
{
	protected override IKinematicCharacterControllerSystem GetKccSystem()
	{
		return KinematicCharacterSystem.GetInstance();
	}

	protected override void ExecuteDriftPlatformByFrameInterval(World world, Entity[] driftPlatformEntities, float currentTime, float dt)
	{
		ITimeService service = world.GetService<ITimeService>(EServiceType.TimeService);
		world.GetSingletonComponent<FastToolComponent>().LastExecuteTime = service.CurrentTime();
		foreach (Entity entity in driftPlatformEntities)
		{
			ClientMoveUtil.UpdateDriftPlatformInterpolation(world, entity, currentTime);
			MoveUtil.TryMoveCarriedEntity(world, entity);
		}
	}
}
