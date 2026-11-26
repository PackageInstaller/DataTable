using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class PageSoulEssenceDecomposeConfirmParams : UIOptions
{
	public List<SoulEssenceDecomposeData> soulEssenceList;

	public List<RewardData> rewards;

	public override void OnReset()
	{
		base.OnReset();
		soulEssenceList = null;
		rewards = null;
	}
}
