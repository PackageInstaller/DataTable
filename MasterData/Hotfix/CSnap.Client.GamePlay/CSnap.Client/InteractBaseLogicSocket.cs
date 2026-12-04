using CSnap.Gameplay;

namespace CSnap.Client;

public class InteractBaseLogicSocket : EntityActorLogicSocket
{
	protected InteractEntityActor4Client interactEntityActor => (InteractEntityActor4Client)EntityActor;

	protected override void OnInit()
	{
	}

	protected override void OnShutDown()
	{
	}
}
