using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageSoulEssenceStarUpSuccessPopOptions : UIOptions
{
	public int soulEssenceConfigId;

	public int lastStarLv;

	public int curStarLv;

	public Action callback;

	public override void OnReset()
	{
		base.OnReset();
		soulEssenceConfigId = 0;
		lastStarLv = 0;
		curStarLv = 0;
		callback = null;
	}
}
