namespace CustomGamePlay.MessageService;

public enum EHighFrequencyEvent
{
	AIPreBorn = 1001,
	AIBorn = 1002,
	AIDeath = 1003,
	AIEnterCombat = 1015,
	AIExitCombat = 1016,
	MoveStateChange = 8000,
	OnEntityOnHit = 9000,
	OnEntityBeHit = 9001,
	OnEntityBeHurt = 9005,
	Interact_BoundaryNumChange = 31001
}
