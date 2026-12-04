using CSnap.Core;

namespace CustomGamePlay;

public class ReqStoreCancelPreorderC2SReliableMsg : BaseReliableMsg
{
	public uint playerId;

	public bool isRole;

	public int paramA;

	public int paramB;

	public override void OnReset()
	{
		playerId = 0u;
		isRole = false;
		paramA = 0;
		paramB = 0;
	}
}
