using CSnap.Core;
using CSnap.HFSM;
using Entitas;

namespace CustomGamePlay;

internal class EntranceStageFsmState_OnEntrance : EntranceStageFsmState_Base
{
	private bool entranceIsEnd;

	public EntranceStageFsmState_OnEntrance(Entity entity, World w, bool isAutonomous)
		: base(entity, w, isAutonomous)
	{
		EntranceStageFsmComponent.CustomFSM.AddTransition(new Transition<byte>(1, 2, (Transition<byte> t) => entranceIsEnd));
	}

	protected override void OnEnterState()
	{
		if (World.IsRunningClient())
		{
			entranceIsEnd = true;
			if (EntranceStageFsmComponent.OpenEntranceVFX && PawnEntity.GetEntityActor<IEntityActor>() is IPlayerPawnActor playerPawnActor)
			{
				playerPawnActor.PlayMaterialEffect(EMaterialEffectType.EntranceEffect);
			}
		}
	}
}
