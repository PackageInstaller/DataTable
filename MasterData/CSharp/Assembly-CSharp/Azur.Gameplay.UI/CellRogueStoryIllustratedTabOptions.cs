using System;
using Azur.Gameplay.Rogue;

namespace Azur.Gameplay.UI;

public class CellRogueStoryIllustratedTabOptions : UIOptions
{
	public Action<RogueStoryIllustrated> onClick;

	public RogueStoryIllustrated data;

	public override void OnReset()
	{
		base.OnReset();
		onClick = null;
		data = null;
	}
}
