using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageHomeCollectionTypeSelectOptions : UIOptions
{
	public uint buildGuid;

	public override void OnReset()
	{
		base.OnReset();
		buildGuid = 0u;
	}
}
