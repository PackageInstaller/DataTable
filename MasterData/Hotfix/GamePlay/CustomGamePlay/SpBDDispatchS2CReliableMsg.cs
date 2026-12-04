using CSnap.Core;

namespace CustomGamePlay;

public class SpBDDispatchS2CReliableMsg : BaseReliableMsg
{
	public uint playerEntityId;

	public int spBDTimes;

	public override void OnReset()
	{
		playerEntityId = 0u;
		spBDTimes = 0;
	}
}
