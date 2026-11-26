using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellFurnitureItemParam : UIOptions
{
	public int itemId;

	public int itemType;

	public int itemNum;

	public string name;

	public int furnitureState;

	public string qualityIcon;

	public string reddotKey;

	public Action<int> clickCallBack;

	public override void OnReset()
	{
		base.OnReset();
		itemId = 0;
		itemType = 0;
		itemNum = 0;
		name = "";
		furnitureState = 0;
	}
}
