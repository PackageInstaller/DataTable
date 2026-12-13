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

	public void FillInfo(BagItem _1)
	{
		CommonItemIconUIController component = GetComponent<CommonItemIconUIController>();
		if (component == null)
		{
			CommonItemIconUIController.CreateItemIcon(GetComponent<RectTransform>(), _1, true, true);
		}
		else
		{
			component.SetItemInfo(_1);
		}
	}
}
