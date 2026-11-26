using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageDungeonMaterialEntrustDetailUIOption : UIOptions
{
	public int DungeonMaterialEntrustId;

	public Action<int> OnDungeonMaterialChanged;

	public override void OnReset()
	{
		DungeonMaterialEntrustId = 0;
		OnDungeonMaterialChanged = null;
	}
}
