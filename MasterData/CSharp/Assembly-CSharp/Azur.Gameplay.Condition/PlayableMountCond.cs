using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class PlayableMountCond : WorldCondBase
{
	protected override ECondType OnGetCondType()
	{
		return ECondType.PlayableMount;
	}

	protected override void OnInit(List<int> cond)
	{
	}

	protected override bool OnCheckCond()
	{
		WorldAdapter.ShowFlyMsg("puzzle_rule_iscanmounts_1", isWordsKey: true);
		return false;
	}

	protected override void OnClear()
	{
	}
}
