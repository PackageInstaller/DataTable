using CSnap.Core;
using CSnap.HFSM;
using Entitas;

namespace CustomGamePlay;

internal class EntranceStageFsmState_End : EntranceStageFsmState_Base
{
	public EntranceStageFsmState_End(Entity entity, World w, bool isAutonomous)
		: base(entity, w, isAutonomous)
	{
		EntranceStageFsmComponent.CustomFSM.AddTransitionFromAny(new Transition<byte>(0, 2, (Transition<byte> t) => EntranceIsEnd()));
	}

	protected override void OnEnterState()
	{
		if (World.IsRunningClient() && PawnEntity.IsAutonomousEntity(World))
		{
			World.GetSingletonComponent<FastToolComponent>().EntranceIsEnd = true;
		}
	}

	protected bool EntranceIsEnd()
	{
		if (World.IsRunningClient())
		{
			return World.GetSingletonComponent<FastToolComponent>().EntranceIsEnd;
		}
		return false;
	}
}
