using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleSoulEssenceBasicInfoOptions : UIOptions
{
	public int soulEssenceConfigId;

	public int soulEssenceGuid;

	public bool isPreview;

	public bool isMaxPreview;

	public override void OnReset()
	{
		base.OnReset();
		soulEssenceConfigId = 0;
		soulEssenceGuid = 0;
		isPreview = false;
		isMaxPreview = false;
	}
}
