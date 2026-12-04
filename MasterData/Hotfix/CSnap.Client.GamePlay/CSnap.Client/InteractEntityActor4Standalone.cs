using CSnap.Core;
using Entitas;

namespace CSnap.Client;

public class InteractEntityActor4Standalone : InteractEntityActor4Client
{
	protected override void OnInit(World world, Entity ownerEntity)
	{
		base.OnInit(world, ownerEntity);
		RealCombatActor.ChangeHandleState(RealCombatActor.GetInstanceXls().InitialHandleState, world.CommandFrameTime, _silently: true);
	}
}
