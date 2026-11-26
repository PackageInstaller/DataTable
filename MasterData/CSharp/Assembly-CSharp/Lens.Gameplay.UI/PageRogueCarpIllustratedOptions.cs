using Azur.Gameplay.Rogue;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageRogueCarpIllustratedOptions : UIOptions
{
	public ERogueCarpIllustratedMode showMode = ERogueCarpIllustratedMode.All;

	public int carpType;

	public override void OnReset()
	{
		base.OnReset();
		showMode = ERogueCarpIllustratedMode.All;
		carpType = 0;
	}
}
