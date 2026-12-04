using CSnap.Core;
using CSnap.HFSM;
using Entitas;

namespace CustomGamePlay;

internal class EntranceStageFsmState_Waiting : EntranceStageFsmState_Base
{
	public EntranceStageFsmState_Waiting(Entity entity, World w, bool isAutonomous)
		: base(entity, w, isAutonomous)
	{
		EntranceStageFsmComponent.CustomFSM.AddTransition(new Transition<byte>(0, 1, (Transition<byte> t) => EnterEntrance()));
	}

	private bool EnterEntrance()
	{
		if (World.IsRunningClient() && EntranceStageFsmComponent.LoadComplete)
		{
			ICameraActor cameraEntityActor = CameraUtil.GetCameraEntityActor(World);
			if (cameraEntityActor != null && PawnEntity.GetEntityActor<IEntityActor>() is IKinematicCharacterControllerProxy kinematicCharacterControllerProxy)
			{
				kinematicCharacterControllerProxy.GetKccBounds(out var center, out var size);
				return cameraEntityActor.BoundsIsVisible(center, size);
			}
		}
		return false;
	}
}
