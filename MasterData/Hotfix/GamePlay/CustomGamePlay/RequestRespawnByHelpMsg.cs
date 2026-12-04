using CSnap.Core;

namespace CustomGamePlay;

public class RequestRespawnByHelpMsg : BaseReliableMsg
{
	public uint RequestPlayerEntityID;

	public uint RequestRoleEntityID;

	public uint GroupId;

	public uint RescuedIconNum;

	public override void OnReset()
	{
		RequestPlayerEntityID = 0u;
		RequestRoleEntityID = 0u;
		GroupId = 0u;
		RescuedIconNum = 0u;
	}
}
