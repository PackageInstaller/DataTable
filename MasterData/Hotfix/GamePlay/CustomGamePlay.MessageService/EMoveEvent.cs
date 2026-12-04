namespace CustomGamePlay.MessageService;

public enum EMoveEvent
{
	MoveStateChange = 8000,
	SubMoveStateChange = 8001,
	AirStateChange = 8002,
	AdditiveMoveStateChange = 8003,
	AdditiveMoveStateRequestChange = 8004,
	EAimStateChange = 8005,
	EOnEnterJump = 8006,
	ELocomotionStateChange = 8010
}
