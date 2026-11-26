using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellFurnitureHeadParams : UIModuleOptions
{
	public int id;

	public int goodsId;

	public bool isSelected;

	public bool isSoldOut;

	public override void OnReset()
	{
		base.OnReset();
		id = 0;
		goodsId = 0;
		isSelected = false;
		isSoldOut = false;
	}
}
