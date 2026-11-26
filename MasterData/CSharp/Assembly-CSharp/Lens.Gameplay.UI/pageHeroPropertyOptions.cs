using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class pageHeroPropertyOptions : UIOptions
{
	public int heroConfigId;

	public ulong heroGuid;

	public bool isPreview;

	public bool bTrail;

	public override void OnReset()
	{
		base.OnReset();
		heroConfigId = 0;
		heroGuid = 0uL;
		isPreview = false;
		bTrail = false;
	}
}
