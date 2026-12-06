using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPage_CoreBreak : MonoBehaviour
{
	public UILabel label_currLevelLimit;

	public UILabel label_nextLevelLimit;

	public UILabel label_costCoin;

	public UINode_Coin uINode_Coin;

	public UIGrid grid_cost;

	public UILabel label_btnSelect;

	public UILabel label_btnUnselect;

	public UILabel label_lock;

	public GameObject uiObj_upgradeInfo;

	public UIController uIController;

	public void ShowPage(bool isShow)
	{
		GLMisc.SetActive(transform, isShow);
		GLMisc.SetActive(uiObj_upgradeInfo, isShow);
	}

	public void RefreshPanel(CompWeaponData coreData)
	{
		if (!coreData.Valid() || coreData.WeaponLevelBreak == null)
		{
			return;
		}
		GLMisc.SetText(label_btnUnselect, GLMisc.StringText("UI_CoreText18"));
		GLMisc.SetText(label_btnSelect, GLMisc.StringText("UI_CoreText18"));
		_ = coreData.Proto.level;
		_ = coreData.Proto.curexp;
		int iD = coreData.Item.ID;
		int level_break = coreData.Proto.level_break;
		GLMisc.SetText(label_currLevelLimit, DataMisc.GetEquipLvEdge(iD, level_break).ToString());
		GLMisc.SetText(label_nextLevelLimit, DataMisc.GetEquipLvEdge(iD, level_break + 1).ToString());
		GLMisc.HideAllChild(grid_cost.transform);
		GLMisc.ReleaseChildItems(grid_cost.transform);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(coreData.WeaponLevelBreak.useItem);
		for (int i = 0; i < list.Count; i++)
		{
			VecInt2 vecInt = list.get_Item(i);
			if (vecInt.x == 2)
			{
				int y = vecInt.y;
				if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(2) >= y)
				{
					GLMisc.SetText(label_costCoin, GLMisc.DealItemNum(y));
				}
				else
				{
					GLMisc.SetText(label_costCoin, CommonColor.WRed(GLMisc.DealItemNum(y)));
				}
				uINode_Coin.RefreshCoin(2);
				continue;
			}
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(vecInt.x);
			GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(vecInt.x);
			if (itemData != null)
			{
				UIComponent_item component = GLMisc.CreateItem(itemData, grid_cost.transform, (GameObject obj) =>
				{
					CommonUI.ShowCommonItemTips(itemData);
				}, 1f).GetComponent<UIComponent_item>();
				component.uiLabel_overlap.color = Color.white;
				string str = ((itemNumber >= vecInt.y) ? (itemNumber + "/" + vecInt.y) : (CommonColor.WRed(itemNumber) + "/" + vecInt.y));
				component.RefreshCount(CommonColor.WColor(str, "FFFFFF"));
				component.SetOffset(enabled: true);
			}
		}
		grid_cost.Reposition();
		if (Singleton<PlayerManager>.Get().Master.Level >= coreData.WeaponLevelBreak.playerLevel)
		{
			uIController.Switch(0);
			return;
		}
		uIController.Switch(1);
		GLMisc.SetText(label_lock, GLMisc.StringText("UI_Break_PlayerLevel", coreData.WeaponLevelBreak.playerLevel.ToString()));
	}
}
