using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class WildCollectionBuildingInfoOptions : UIOptions
{
	public int wildCollectionGuid;

	public override void OnReset()
	{
		wildCollectionGuid = 0;
	}
}
