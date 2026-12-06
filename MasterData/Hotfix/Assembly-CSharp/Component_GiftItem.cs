using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class Component_GiftItem : MonoBehaviour
{
	public Transform trans_item;

	public UILabel label_name;

	public UILabel label_num;

	private UIComponent_RewardItem _rewardItem;

	public void RefreshData(GameData_Item data_Item, int itemNum)
	{
		if (data_Item == null)
		{
			return;
		}
		if (_rewardItem != null)
		{
			GLMisc.ReleaseUIComponent(_rewardItem);
			_rewardItem = null;
		}
		_rewardItem = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, trans_item);
		if (_rewardItem != null)
		{
			_rewardItem.transform.localPosition = Vector3.zero;
			_rewardItem.RefreshData(data_Item, 0, () =>
			{
				CommonUI.ShowCommonItemTips(data_Item);
			});
		}
		GLMisc.SetText(label_name, data_Item.name);
		GLMisc.SetText(label_num, "x" + itemNum);
	}
}
