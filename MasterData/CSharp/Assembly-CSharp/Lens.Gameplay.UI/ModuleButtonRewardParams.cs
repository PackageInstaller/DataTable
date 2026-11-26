using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleButtonRewardParams : UIOptions
{
	public string reddotKey;

	public Action clickCallback;

	public bool canReward;

	public int allNum;

	public int receivedNum;

	public override void OnReset()
	{
		base.OnReset();
		reddotKey = "";
		clickCallback = null;
		canReward = false;
		allNum = 0;
		receivedNum = 0;
	}
}
