using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageGameActRedungeonRewardParams : UIOptions
{
	public int dungeonId;

	public int staminaChestId;

	public int openFromType;

	public Action callback;

	public override void OnReset()
	{
		base.OnReset();
		staminaChestId = 0;
		openFromType = 0;
		callback = null;
	}
}
