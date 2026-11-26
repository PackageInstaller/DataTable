using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class pageSoulEssencePreviewOptions : UIOptions
{
	public int soulEssenceGuid;

	public override void OnReset()
	{
		base.OnReset();
		soulEssenceGuid = 0;
	}
}
