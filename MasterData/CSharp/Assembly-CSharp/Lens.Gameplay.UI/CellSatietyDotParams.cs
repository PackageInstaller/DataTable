using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellSatietyDotParams : UIOptions
{
	public int itemIndex;

	public bool isWhite;

	public override void OnReset()
	{
		base.OnReset();
		itemIndex = 0;
		isWhite = false;
	}
}
