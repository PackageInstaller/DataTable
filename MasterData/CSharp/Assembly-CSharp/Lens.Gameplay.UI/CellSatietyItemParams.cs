using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellSatietyItemParams : UIOptions
{
	public int buildGuid;

	public int guid;

	public int itemId;

	public int itemType;

	public int itemNum;

	public bool isPlayAnim;

	public bool isEmpty;

	public override void OnReset()
	{
		base.OnReset();
		guid = 0;
		itemId = 0;
		itemType = 0;
		itemNum = 0;
		isPlayAnim = false;
		isEmpty = false;
	}
}
