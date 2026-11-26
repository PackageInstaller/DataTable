using System.Collections.Generic;

namespace Azur.Gameplay.UI;

public class RouletteSwitcherParams : UIOptions
{
	public Dictionary<string, UIOptions> RouletteOptions;

	public int SelectedRouletteIdx;

	public ERouletteSwitcherLeaveType LeaveType;

	public override void OnReset()
	{
		base.OnReset();
		RouletteOptions = null;
		SelectedRouletteIdx = 0;
		LeaveType = ERouletteSwitcherLeaveType.ReleaseKey;
	}
}
