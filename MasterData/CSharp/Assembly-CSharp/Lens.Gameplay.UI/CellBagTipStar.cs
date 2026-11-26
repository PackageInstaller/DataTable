using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellBagTipStar : UILuaModule
{
	public new void Initialize(GameObject go)
	{
		base.Initialize(go);
	}

	public override void SetUiName()
	{
		uiName = "cellBagTipStar";
	}
}
