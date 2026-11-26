using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class moduleLimitTimeOptions : UIOptions
{
	public ulong guid;

	public int itemId;

	public double deadTime;

	public bool bShowLimitTxt;

	public Action bExpiredCallback;

	public override void OnReset()
	{
		guid = 0uL;
		itemId = 0;
		deadTime = 0.0;
		bShowLimitTxt = false;
		bExpiredCallback = null;
		base.OnReset();
	}
}
