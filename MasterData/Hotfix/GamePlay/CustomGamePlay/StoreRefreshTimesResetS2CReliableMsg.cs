using CSnap.Core;

namespace CustomGamePlay;

public class StoreRefreshTimesResetS2CReliableMsg : BaseReliableMsg
{
	public int refresh_times;

	public uint refresh_addFrame;

	public int remainRoleBdBuyTimes;

	public int remainNormalBdBuyTimes;

	public override void OnReset()
	{
		refresh_times = 0;
		refresh_addFrame = 0u;
		remainRoleBdBuyTimes = 0;
		remainNormalBdBuyTimes = 0;
	}
}
