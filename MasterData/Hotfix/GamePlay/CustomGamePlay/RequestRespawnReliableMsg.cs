using CSnap.Core;

namespace CustomGamePlay;

public class RequestRespawnReliableMsg : BaseReliableMsg
{
	public uint RequestEntityID;

	public uint RespawnEntityID;

	public bool FreeRespawn;

	public bool IsJumpPOI;

	public override void OnReset()
	{
		RequestEntityID = 0u;
		RespawnEntityID = 0u;
		FreeRespawn = false;
		IsJumpPOI = false;
	}
}
