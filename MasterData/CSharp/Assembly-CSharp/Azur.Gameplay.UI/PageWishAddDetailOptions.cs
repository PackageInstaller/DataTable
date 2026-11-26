using System.Collections.Generic;

namespace Azur.Gameplay.UI;

public class PageWishAddDetailOptions : UIOptions
{
	public int productId;

	public bool isMutiQua;

	public Dictionary<int, int> selects;

	public List<List<int>> materials;

	public override void OnReset()
	{
		base.OnReset();
		productId = 0;
		isMutiQua = false;
		selects = null;
		materials = null;
	}
}
