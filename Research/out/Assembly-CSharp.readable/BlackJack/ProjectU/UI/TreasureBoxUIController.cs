using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TreasureBoxUIController : UIControllerBase
{
	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void FillInfo(BagItem p1)
	{
		CommonItemIconUIController component = GetComponent<CommonItemIconUIController>();
		if (component == null)
		{
			CommonItemIconUIController.CreateItemIcon(GetComponent<RectTransform>(), p1, p3: true, p4: true);
		}
		else
		{
			component.SetItemInfo(p1);
		}
	}
}
