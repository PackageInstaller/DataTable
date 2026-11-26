using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageDungeonEntrustWeeklyBossSingleParam : UIOptions
{
	public int dungeonGroupId;

	public int curDifficultyId;

	public Action onClickStart;

	public override void OnReset()
	{
		dungeonGroupId = 0;
		curDifficultyId = 0;
		onClickStart = null;
	}
}
