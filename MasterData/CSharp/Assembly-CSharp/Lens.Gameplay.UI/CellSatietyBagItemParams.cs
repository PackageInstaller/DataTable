using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellSatietyBagItemParams : UIOptions
{
	public int itemId;

	public int itemType;

	public int itemNum;

	public string itemName;

	public int satietyScore;

	public bool isEmpty;

	public bool isDisableBuff;

	public override void OnReset()
	{
		base.OnReset();
		itemId = 0;
		itemType = 0;
		itemNum = 0;
		itemName = "";
		satietyScore = 0;
		isEmpty = false;
		isDisableBuff = false;
	}
}
