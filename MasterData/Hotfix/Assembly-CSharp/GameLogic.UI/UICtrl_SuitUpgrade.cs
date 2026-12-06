using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_SuitUpgrade : MonoBehaviour
{
	private static readonly int _ONEKEY_FILTER_MAX = 3;

	[Header("魂迹")]
	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_rarity;

	public UITexture uiTexture_rarityPoint;

	public UI2DSprite uiSprite_lock;

	public UI2DSprite uiSprite_unlock;

	public UILabel uiLabel_name;

	public UILabel uiLabel_level;

	public UILabel uiLabel_seat;

	public GameObject[] arrObj_stars = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	[Header("弃置")]
	public UI2DSprite uiSprite_discardRarity;

	public GameObject uiObj_discardActive;

	public GameObject uiObj_discardInactive;

	[Header("魂迹等级")]
	public UILabel uiLabel_levelFrom;

	public UILabel uiLabel_levelTo;

	public GameObject uiObj_levelArrow;

	public UI2DSprite uiSprite_exp;

	public UI2DSprite uiSprite_expAdd;

	public UILabel uiLabel_exp;

	public UILabel uiLabel_expAdd;

	[Header("主属性")]
	public UILabel uiLabel_mainKey;

	public UILabel uiLabel_mainVal;

	[Header("额外属性")]
	public GameObject[] arrObj_attr = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraKey = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraVal = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILayoutTable uiLayout_attr;

	[Header("回响属性")]
	public GameObject uiObj_echoTitle;

	public GameObject[] arrObj_echoAttr = new GameObject[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoKey = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoVal = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	[Header("套装效果")]
	public UILabel[] arrLabel_effectContent = new UILabel[GlobalConfig.SUIT_GROUP_EFFECT_MAX];

	[Header("选择材料")]
	public UILabel uiLabel_selectMode;

	public UIComponent_suitSelect[] arrCom_select = new UIComponent_suitSelect[UI_SuitUpgrade.SUIT_UPGRADE_SELECT_MAX];

	[Header("筛选弹窗")]
	public UIInst_OneKeyFilter uiInst_filter;

	[Header("道具消耗")]
	public UILabel uiLabel_consum;

	public UINode_Coin uiNode_coin;

	public UIPanel uiPanel_select;

	public void InitFilter(List<string> listEntry, Action<int> actionFilt, Action<int> actionSelect, int initIndex)
	{
		uiInst_filter.InitData(listEntry, actionFilt, actionSelect, initIndex);
	}

	public void RefreshSuit(CompSuitData compData)
	{
		if (!compData.Valid())
		{
			return;
		}
		uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(compData.Item.icon);
		Color rarity = CommonColor.GetRarity(compData.Item.rare);
		uiSprite_rarity.color = rarity;
		rarity.a = 0.4f;
		uiTexture_rarityPoint.color = rarity;
		uiLabel_name.text = compData.Item.name;
		uiLabel_level.text = "+" + Mathf.Max(compData.Proto.level - 1, 0);
		uiLabel_seat.text = string.Format(Localization.Get("UI_SuitUpgrade_Seat"), compData.Suit.seat);
		RefreshLock(compData.Proto.locked == 1);
		uiSprite_discardRarity.color = CommonColor.GetRarity(compData.Rarity);
		bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(compData.Proto.itemId);
		RefreshDiscard(discardFlag);
		for (int i = 0; i < arrObj_stars.Length; i++)
		{
			if (i < compData.Rarity)
			{
				GLMisc.SetActive(arrObj_stars[i], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(arrObj_stars[i], in_enable: false);
			}
		}
	}

	public void RefreshSelectMode(bool stageMode)
	{
		if (stageMode)
		{
			uiLabel_selectMode.text = Localization.Get("UI_SuitUpgrade_Stage");
		}
		else
		{
			uiLabel_selectMode.text = Localization.Get("UI_SuitUpgrade_All");
		}
	}

	public void RefreshExp(int current, float fill, int add, int max, int currentLevel, int newLevel, int maxLevel)
	{
		bool flag = currentLevel == maxLevel && current >= max;
		if (flag)
		{
			uiSprite_exp.fillAmount = 1f;
		}
		else
		{
			uiSprite_exp.fillAmount = ((currentLevel == newLevel) ? ((float)current / (float)max) : 0f);
		}
		uiSprite_expAdd.fillAmount = fill;
		uiLabel_expAdd.text = ((add > 0) ? ("+" + add) : string.Empty);
		uiLabel_exp.text = current + "/" + max;
		uiLabel_levelFrom.text = (flag ? Localization.Get("UI_Common_Max") : ("+" + Mathf.Max(0, currentLevel - 1)));
		if (newLevel > currentLevel)
		{
			uiLabel_levelTo.text = "+" + Mathf.Max(newLevel - 1, currentLevel - 1);
			GLMisc.SetActive(uiObj_levelArrow, in_enable: true);
		}
		else
		{
			uiLabel_levelTo.text = string.Empty;
			GLMisc.SetActive(uiObj_levelArrow, in_enable: false);
		}
	}

	public void RefreshMain(VecInt2 attr)
	{
		uiLabel_mainKey.text = GLMisc.GetAttributeTitle(attr.x);
		uiLabel_mainVal.text = GLMisc.GetAttributeValueText(attr.x, attr.y);
	}

	public void RefreshMainAdd(VecInt2 attr)
	{
	}

	public void RefreshExtra(List<VecInt2> listAttr, List<VecInt2> echoAttr = null, ProtoData_SuitEntry[] echoEntries = null)
	{
		for (int i = 0; i < GlobalConfig.SUIT_ATTR_ONE_MAX; i++)
		{
			if (listAttr != null && i < listAttr.Count)
			{
				GLMisc.SetActive(arrObj_attr[i], in_enable: true);
				if (listAttr.get_Item(i).y > 0)
				{
					arrLabel_extraKey[i].text = GLMisc.GetAttributeTitle(listAttr.get_Item(i).x);
					arrLabel_extraVal[i].text = GLMisc.GetAttributeValueText(listAttr.get_Item(i).x, listAttr.get_Item(i).y);
					arrLabel_extraKey[i].ProcessText();
					arrLabel_extraVal[i].ProcessText();
				}
				else
				{
					GLMisc.SetActive(arrObj_attr[i], in_enable: false);
				}
			}
			else
			{
				GLMisc.SetActive(arrObj_attr[i], in_enable: false);
			}
		}
		SuitEchoUIBinder.Refresh(uiObj_echoTitle, arrObj_echoAttr, arrLabel_echoKey, arrLabel_echoVal, echoAttr ?? listAttr, echoEntries);
		uiLayout_attr.Reposition();
	}

	public void RefreshGroupEffect(CompSuitGroupData comGroup)
	{
		if (!comGroup.Valid())
		{
			return;
		}
		string[] suitGroupEffectText = GLMisc.GetSuitGroupEffectText(comGroup.Group);
		for (int i = 0; i < GlobalConfig.SUIT_GROUP_EFFECT_MAX; i++)
		{
			if (i < GlobalConfig.SuitEffectStage.Count)
			{
				GLMisc.SetActive(arrLabel_effectContent[i].gameObject, in_enable: true);
				if (i < suitGroupEffectText.Length && !string.IsNullOrEmpty(suitGroupEffectText[i]) && i < GlobalConfig.SuitEffectStage.Count)
				{
					arrLabel_effectContent[i].text = string.Format(Localization.Get("UI_SuitGroupDescCommon"), GlobalConfig.SuitEffectStage.get_Item(i), suitGroupEffectText[i]);
					arrLabel_effectContent[i].ProcessText();
				}
				else
				{
					GLMisc.SetActive(arrLabel_effectContent[i].gameObject, in_enable: false);
				}
			}
			else
			{
				GLMisc.SetActive(arrLabel_effectContent[i].gameObject, in_enable: false);
			}
		}
		uiLayout_attr.Reposition();
	}

	public void RefreshSelect(List<IDynamicData> selects, bool resetPanel)
	{
		for (int i = 0; i < arrCom_select.Length; i++)
		{
			if (i < selects.Count && selects.get_Item(i).Valid())
			{
				if (selects.get_Item(i).GetDataType() == DyncDataType.Suit)
				{
					arrCom_select[i].RefreshData((CompSuitData)(object)selects.get_Item(i), showLevel: true, () =>
					{
						if (MonoSingleton<UIMgr>.Valid())
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitUpgradeSelect });
						}
					});
					continue;
				}
				if (selects.get_Item(i).GetDataType() == DyncDataType.Item)
				{
					arrCom_select[i].RefreshData((CompItemData)(object)selects.get_Item(i), () =>
					{
						if (MonoSingleton<UIMgr>.Valid())
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitUpgradeSelect });
						}
					});
					continue;
				}
				arrCom_select[i].RefreshData(CompSuitData.Default, showLevel: true, () =>
				{
					if (MonoSingleton<UIMgr>.Valid())
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitUpgradeSelect });
					}
				});
				continue;
			}
			arrCom_select[i].RefreshData(CompSuitData.Default, showLevel: true, () =>
			{
				if (MonoSingleton<UIMgr>.Valid())
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitUpgradeSelect });
				}
			});
		}
		if (resetPanel)
		{
			GLMisc.ResetDraggablePanelPosition_hori(uiPanel_select);
		}
	}

	public void RefreshConsum(int count, VectItemInt consum)
	{
		if (consum != null && consum.item != null)
		{
			uiNode_coin.RefreshCoin(consum.item.ID);
			if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(consum.item.ID) >= consum.count)
			{
				GLMisc.SetText(uiLabel_consum, GLMisc.DealItemNum(consum.count));
			}
			else
			{
				GLMisc.SetText(uiLabel_consum, CommonColor.WRed(GLMisc.DealItemNum(consum.count)));
			}
		}
		else
		{
			uiNode_coin.RefreshCoin(0);
			uiLabel_consum.text = string.Empty;
		}
	}

	public void RefreshLock(bool locked)
	{
		GLMisc.SetActive(uiSprite_lock.gameObject, locked);
		GLMisc.SetActive(uiSprite_unlock.gameObject, !locked);
	}

	public void RefreshDiscard(bool discard)
	{
		GLMisc.SetActive(uiObj_discardActive, discard);
		GLMisc.SetActive(uiObj_discardInactive, !discard);
	}
}
