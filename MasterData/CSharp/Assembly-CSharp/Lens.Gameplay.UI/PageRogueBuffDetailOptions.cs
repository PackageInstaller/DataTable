using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageRogueBuffDetailOptions : UIOptions
{
	public TDRogueActivity cfg;

	public override void OnReset()
	{
		base.OnReset();
		cfg = default;
	}
}
