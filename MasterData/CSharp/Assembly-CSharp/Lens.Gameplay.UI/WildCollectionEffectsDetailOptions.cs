using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class WildCollectionEffectsDetailOptions : UIOptions
{
	public int homeCollectionId;

	public int wildCollectionType;

	public override void OnReset()
	{
		homeCollectionId = 0;
		wildCollectionType = 0;
		base.OnReset();
	}
}
