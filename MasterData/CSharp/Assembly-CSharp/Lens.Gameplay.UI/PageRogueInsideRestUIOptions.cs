using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageRogueInsideRestUIOptions : UIOptions
{
	public int hpRepairRatio;

	public int riseRepairRatio;

	public override void OnReset()
	{
		base.OnReset();
		hpRepairRatio = 0;
		riseRepairRatio = 0;
	}
}
