using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPage_CoreUpgrade : MonoBehaviour
{
	[Header("未满级")]
	public Transform[] trans_noMax;

	public UILabel label_currLevel;

	public UILabel label_nextLevel;

	public Transform trans_arrow;

	public UILabel label_addExp;

	public UILabel label_exp;

	public UI2DSprite sprite_expPro;

	public UI2DSprite sprite_addExpPro;

	public UIComponent_item[] expItemList = new UIComponent_item[20];

	public UIGrid grid_expItem;

	public UILabel label_costCoin;

	public UINode_Coin uINode_Coin;

	public UIInst_OneKeyFilter uIInst_OneKey;

	public UILabel label_btnSelect;

	public UILabel label_btnUnselect;

	[Header("满级")]
	public Transform[] trans_max;

	public UILabel label_levelMax;

	public GameObject uiObj_upgradeInfo;

	private Ctrl_CoreStrength _ctrl_CoreStrength;

	public void ShowPage(bool isShow)
	{
		GLMisc.SetActive(transform, isShow);
		GLMisc.SetActive(uiObj_upgradeInfo, isShow);
	}

	public void InitFilter(List<string> listEntry, Action<int> actionFilt, Action<int> actionSelect, int initIndex)
	{
		uIInst_OneKey.InitData(listEntry, actionFilt, actionSelect, initIndex);
	}

	public void RefreshPanel(List<ProtoData_Item> dataList, CompWeaponData coreData)
	{
		_ctrl_CoreStrength = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CoreStrength>();
		if (!coreData.Valid())
		{
			return;
		}
		int level = coreData.Proto.level;
		int curexp = coreData.Proto.curexp;
		int totalAddExp = GetTotalAddExp(dataList);
		int iD = coreData.Item.ID;
		int level_break = coreData.Proto.level_break;
		int coreMaxExp = GetCoreMaxExp(coreData);
		int equipMaxLevel = DataMisc.GetEquipMaxLevel(iD);
		if (level == equipMaxLevel)
		{
			GLMisc.SetText(label_levelMax, equipMaxLevel.ToString());
			GLMisc.SetActive(trans_max, in_enable: true);
			GLMisc.SetActive(trans_noMax, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_max, in_enable: false);
		GLMisc.SetActive(trans_noMax, in_enable: true);
		GLMisc.SetText(label_btnUnselect, GLMisc.StringText("UI_CoreText19"));
		GLMisc.SetText(label_btnSelect, GLMisc.StringText("UI_CoreText19"));
		GLMisc.SetText(label_currLevel, level.ToString());
		GLMisc.SetText(label_addExp, (totalAddExp == 0) ? string.Empty : ("+" + totalAddExp));
		GLMisc.SetText(label_exp, curexp + "/" + coreMaxExp);
		int equipLv = DataMisc.GetEquipLv(iD, level, curexp + totalAddExp);
		if (equipLv > level)
		{
			GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(iD, level_break);
			equipLv = ((equipLv >= equipLevelLimit.levelLimit) ? equipLevelLimit.levelLimit : equipLv);
			GLMisc.SetText(label_nextLevel, equipLv.ToString());
			GLMisc.SetActive(trans_arrow, in_enable: true);
		}
		else
		{
			GLMisc.SetText(label_nextLevel, string.Empty);
			GLMisc.SetActive(trans_arrow, in_enable: false);
		}
		sprite_addExpPro.fillAmount = (float)(curexp + totalAddExp) / (float)coreMaxExp;
		sprite_expPro.fillAmount = (float)curexp / (float)coreMaxExp;
		uINode_Coin.RefreshCoin(2);
		int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(2);
		int totalCostCoin = GetTotalCostCoin(totalAddExp);
		if (itemNumber >= totalCostCoin)
		{
			GLMisc.SetText(label_costCoin, GLMisc.DealItemNum(totalCostCoin));
		}
		else
		{
			GLMisc.SetText(label_costCoin, CommonColor.WRed(GLMisc.DealItemNum(totalCostCoin)));
		}
		for (int i = 0; i < expItemList.Length; i++)
		{
			if (dataList.Count > i)
			{
				ProtoData_Item itemData = dataList.get_Item(i);
				expItemList[i].ShowBlank(isShow: false);
				expItemList[i].RefreshData(itemData, (GameObject obj) =>
				{
					_ctrl_CoreStrength.RP_CoreUpgradeSelect();
				}, null, (GameObject obj) =>
				{
					_ctrl_CoreStrength.RP_ReduceSelectItem(itemData);
				});
				expItemList[i].RefreshSelect(isSelected: false);
				expItemList[i].RefreshReduce(isReduce: true);
				if (itemData.Csv.itemType == 23)
				{
					expItemList[i].RefreshCount(itemData.selectNum);
				}
				GLMisc.SetActive(expItemList[i], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(expItemList[i], in_enable: true);
				expItemList[i].ShowBlank(isShow: true);
				expItemList[i].SetFunc((GameObject obj) =>
				{
					_ctrl_CoreStrength.RP_CoreUpgradeSelect();
				});
			}
		}
		grid_expItem.Reposition();
	}

	private int GetTotalAddExp(List<ProtoData_Item> dataList)
	{
		int num = 0;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) != null)
			{
				if (dataList.get_Item(i).Csv.itemType == 102)
				{
					CompWeaponData compData = new CompWeaponData(dataList.get_Item(i));
					num += DataMisc.GetEquipSupplyExp(compData);
				}
				else
				{
					num += DataMisc.GetItemEffectValue(dataList.get_Item(i).cItemId) * dataList.get_Item(i).selectNum;
				}
			}
		}
		return num;
	}

	private int GetTotalCostCoin(int totalExp)
	{
		float num = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_EXP_CONVERT_GOLD_CORE);
		return (int)((float)totalExp * num);
	}

	private int GetCoreMaxExp(CompWeaponData coreData)
	{
		if (!coreData.Valid())
		{
			return 0;
		}
		return DataMisc.GetEquipLevelData(coreData.Proto.cItemId, coreData.Proto.level)?.needExp ?? 0;
	}
}
