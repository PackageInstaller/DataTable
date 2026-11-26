using System.Collections.Generic;
using Azur.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class HomeReapRewardsOptions : UIOptions
{
	public long DeltaExp;

	public uint OldLevel;

	public long OldExp;

	public bool IsMax;

	public Dictionary<WorldMapBuildType, List<CommonItem>> Rewards;
}
