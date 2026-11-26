using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageSoulEssenceStarUpSuccessOptions : UIOptions
{
	public int soulEssenceConfigId;

	public int lastStarLv;

	public int curStarLv;

	public override void OnReset()
	{
		base.OnReset();
		soulEssenceConfigId = 0;
		lastStarLv = 0;
		curStarLv = 0;
	}
}
