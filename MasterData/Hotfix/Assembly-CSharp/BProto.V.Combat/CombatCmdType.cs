using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public enum CombatCmdType
{
	[OriginalName("VOID")]
	Void,
	[OriginalName("MOVE")]
	Move,
	[OriginalName("SHIFT")]
	Shift,
	[OriginalName("TURN")]
	Turn,
	[OriginalName("STOP")]
	Stop,
	[OriginalName("ATTACK")]
	Attack,
	[OriginalName("FAIL")]
	Fail,
	[OriginalName("SWITCH")]
	Switch,
	[OriginalName("RESPAWN")]
	Respawn
}
