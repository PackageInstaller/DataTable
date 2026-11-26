using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ProductAccessorySelectOptions : UIModuleOptions
{
	public int dungeonOptionId;

	public int difficulty;

	public int productNum;

	public int lastSelectItemId;

	public int lastSelectItemType;

	public int heroId;

	public Action<int, int> onSelectedCallback;

	public override void OnReset()
	{
		base.OnReset();
		dungeonOptionId = 0;
		difficulty = 0;
		productNum = 0;
		lastSelectItemId = 0;
		heroId = 0;
		onSelectedCallback = null;
	}
}
