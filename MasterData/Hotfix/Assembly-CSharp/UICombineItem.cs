using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UICombineItem : MonoBehaviour
{
	public UIController ui_ctrl;

	public UILabel label_itemName;

	public UILabel label_itemDes;

	public UILabel label_num;

	public UIComponent_RewardItem rewardItem;

	public void RefreshItem(GameData_ItemCombine itemCombineData)
	{
		bool isCanCombine = itemCombineData.IsCanCombine;
		ColorUtility.TryParseHtmlString(isCanCombine ? "#85D6E4" : "#919191", out var color);
		label_itemName.effectColor = color;
		ui_ctrl.Switch((!isCanCombine) ? 1 : 0);
		GLMisc.SetText(label_itemName, itemCombineData.ItemData.name);
		GLMisc.SetText(label_itemDes, itemCombineData.ItemData.intro);
		int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(itemCombineData.ItemId);
		GLMisc.SetText(label_num, Localization.Format("UI_Synthetic_ItemNum1", itemNumber.ToString()));
		rewardItem.RefreshData(itemCombineData.ItemData, 0, () =>
		{
			CommonUI.ShowCommonItemTips(itemCombineData.ItemData);
		});
		GLMisc.SetSpriteGray(rewardItem.gameObject, !isCanCombine);
	}
}
