using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class PlayableFlyCond : WorldCondBase
{
	protected override ECondType OnGetCondType()
	{
		return ECondType.PlayableFly;
	}

	protected override void OnInit(List<int> cond)
	{
	}

	protected override bool OnCheckCond()
	{
		WorldAdapter.ShowFlyMsg("puzzle_rule_iscanfly_1", isWordsKey: true);
		return false;
	}

	protected override void OnClear()
	{
	}
}
