namespace Azur.Gameplay.World.Service;

public enum EServiceEvent
{
	None,
	OnEntityBasicInfoUpdate,
	OnEntityHrtSync,
	OnEntityThreatSync,
	OnAirWallAdd,
	OnAirWallRemove,
	C2SMsg,
	C2SCallbackMsg,
	S2CMsg
}
