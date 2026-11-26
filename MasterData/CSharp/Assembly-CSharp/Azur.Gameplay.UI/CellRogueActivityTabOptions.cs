using System;
using Azur.Gameplay.Rogue;

namespace Azur.Gameplay.UI;

public class CellRogueActivityTabOptions : UIModuleOptions
{
	public RogueChallengeTurnData data;

	public Action<RogueChallengeTurnData> onClickTab;

	public override void OnReset()
	{
		base.OnReset();
		data = null;
	}
}
