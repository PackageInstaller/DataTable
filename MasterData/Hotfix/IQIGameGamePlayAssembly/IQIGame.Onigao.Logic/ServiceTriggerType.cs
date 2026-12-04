namespace IQIGame.Onigao.Logic;

public enum ServiceTriggerType
{
	None,
	Interact,
	MoveInRange,
	UnderAttack,
	EntityStopNavigation,
	NoServiceTiggeredWhenInteract,
	EntityState,
	EntityBorn,
	SwitchPhysicalArea,
	TeleportArrive,
	EnterOrLeaveArea,
	EndBattle,
	ElevatorArrive,
	EnterRegion,
	Custom
}
