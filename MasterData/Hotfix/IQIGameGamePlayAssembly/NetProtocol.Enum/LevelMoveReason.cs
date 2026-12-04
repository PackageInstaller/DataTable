namespace NetProtocol.Enum;

public enum LevelMoveReason : sbyte
{
	MoveFail = 1,
	Teleport,
	Move,
	JumpFail,
	TakeElevator,
	ShortTeleport,
	TeleportNoEffect
}
