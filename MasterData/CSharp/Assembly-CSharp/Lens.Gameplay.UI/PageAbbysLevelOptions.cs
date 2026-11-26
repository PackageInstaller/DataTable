using Azur.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class PageAbbysLevelOptions : UIOptions
{
	public AbyssModeType levelMode = AbyssModeType.AbyssModeNewer;

	public override void OnReset()
	{
		base.OnReset();
		levelMode = AbyssModeType.AbyssModeNewer;
	}
}
