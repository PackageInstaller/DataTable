using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_SuitUpgradeSelect : UIBase
{
	[Header("材料列表")]
	public DList_SuitUpgrade dList_upgrade;

	[Header("材料")]
	public GameObject uiObj_empty;

	public GameObject uiObj_item;

	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_rarity;

	public UITexture uiTexture_rarityPoint;

	public Transform uiTrans_star;

	public GameObject[] arrObj_stars = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	public UILabel uiLabel_name;

	public UILabel uiLabel_level;

	public UILabel uiLabel_seat;

	[Header("魂迹")]
	public GameObject uiObj_suit;

	[Header("经验药")]
	public GameObject uiObj_food;

	public UILabel uiLabel_desc;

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

	[Header("锁定状态")]
	public GameObject uiObj_btnLock;

	public GameObject uiObj_lock;

	public GameObject uiObj_unlock;

	[Header("弃置")]
	public GameObject uiObj_discard;

	public UI2DSprite uiSprite_discardRarity;

	public GameObject uiObj_discardActive;

	public GameObject uiObj_discardInactive;

	[Header("套装效果")]
	public UILabel[] arrLabel_effect = new UILabel[GlobalConfig.SUIT_GROUP_MAX];

	[Header("已选数量")]
	public UILabel uiLabel_count;

	[Header("排序列表")]
	public UIInst_Sort uIInst_Sort;

	private Ctrl_SuitUpgradeSelect _ctrl_upgrade;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgradeSelect_UpdateSelectInfo>(CallBack_RefreshSuitInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgradeSelect_UpdateExp>(CallBack_RefreshExp);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgradeSelect_UpdateItemList>(CallBack_RefreshItemList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgradeSelect_UpdateSelectLock>(CallBack_RefreshLock);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgradeSelect_UpdateSelectDiscard>(CallBack_RefreshDiscard);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitMergeSelect_SetSortOrder>(CallBack_InitSort);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgradeSelect_UpdateSelectCount>(CallBack_RefreshSelectCount);
		_ctrl_upgrade = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_SuitUpgradeSelect>();
		dList_upgrade.InitList();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_upgrade.RP_RequestUpgradeData();
		_ctrl_upgrade.RP_SetSortOrder();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_SuitUpgrade_Title", PrefabName);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgradeSelect_UpdateSelectInfo>(CallBack_RefreshSuitInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgradeSelect_UpdateExp>(CallBack_RefreshExp);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgradeSelect_UpdateItemList>(CallBack_RefreshItemList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgradeSelect_UpdateSelectLock>(CallBack_RefreshLock);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgradeSelect_UpdateSelectDiscard>(CallBack_RefreshDiscard);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitMergeSelect_SetSortOrder>(CallBack_InitSort);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgradeSelect_UpdateSelectCount>(CallBack_RefreshSelectCount);
	}

	public void CB_Confirm()
	{
		_ctrl_upgrade.RP_ConfirmSelect();
	}

	public void CB_Back()
	{
		_ctrl_upgrade.RP_BackUpgrade();
	}

	public void CB_SetFilter()
	{
		_ctrl_upgrade.RP_OpenUpgradeFilter();
	}

	public void CallBack_InitSort(SortType type, SortOrder order)
	{
		List<SortType> list = new List<SortType>
		{
			SortType.Level,
			SortType.Star,
			SortType.Seat
		};
		int initSortTypeIndex = list.IndexOf(type);
		uIInst_Sort.Init(list, new List<string>
		{
			GLMisc.GetSortTypeText(SortType.Level),
			GLMisc.GetSortTypeText(SortType.Star, isSuit: true),
			GLMisc.GetSortTypeText(SortType.Seat)
		}, CallBack_SelectSortType, order, initSortTypeIndex);
	}

	public void CallBack_SelectSortType(SortType type, SortOrder order)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitPromote_ItemSorterClick>()?.Invoke(new List<SortType> { type }, order);
	}

	public void CallBack_RefreshSelectCount(int count)
	{
		UILabel uILabel = uiLabel_count;
		string text = count.ToString();
		int sUIT_UPGRADE_SELECT_MAX = UI_SuitUpgrade.SUIT_UPGRADE_SELECT_MAX;
		uILabel.text = text + "/" + sUIT_UPGRADE_SELECT_MAX;
	}

	public void CB_Lock()
	{
		_ctrl_upgrade.RP_Lock();
	}

	public void CB_Discard()
	{
		_ctrl_upgrade.RP_Discard();
	}

	private void CallBack_RefreshSuitInfo(IDynamicData compData)
	{
		if (compData.Valid())
		{
			GLMisc.SetActive(uiObj_item, in_enable: true);
			GLMisc.SetActive(uiObj_empty, in_enable: false);
			if (compData.GetDataType() == DyncDataType.Suit)
			{
				GLMisc.SetActive(uiObj_suit, in_enable: true);
				GLMisc.SetActive(uiObj_food, in_enable: false);
				CompSuitData compSuitData = (CompSuitData)(object)compData;
				bool flag = compSuitData.Proto.locked == 1;
				GLMisc.SetActive(uiObj_btnLock, in_enable: true);
				GLMisc.SetActive(uiObj_lock, flag);
				GLMisc.SetActive(uiObj_unlock, !flag);
				GLMisc.SetActive(uiObj_discard, in_enable: true);
				uiSprite_discardRarity.color = CommonColor.GetRarity(compSuitData.Rarity);
				bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(compSuitData.Proto.itemId);
				GLMisc.SetActive(uiObj_discardActive, discardFlag);
				GLMisc.SetActive(uiObj_discardInactive, !discardFlag);
				uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(compSuitData.Item.icon);
				uiSprite_rarity.color = CommonColor.GetRarity(compSuitData.Rarity);
				uiTexture_rarityPoint.color = CommonColor.GetRarity(compSuitData.Rarity);
				uiTexture_rarityPoint.alpha = 0.4f;
				for (int i = 0; i < arrObj_stars.Length; i++)
				{
					if (i < compSuitData.Rarity)
					{
						GLMisc.SetActive(arrObj_stars[i], in_enable: true);
					}
					else
					{
						GLMisc.SetActive(arrObj_stars[i], in_enable: false);
					}
				}
				uiLabel_name.text = compSuitData.Item.name;
				uiLabel_seat.text = string.Format(Localization.Get("UI_SuitUpgrade_Seat"), compSuitData.Suit.seat);
				int suitMaxLevel = DataMisc.GetSuitMaxLevel(compSuitData.Item.rare);
				string text = ((compSuitData.Proto.level < suitMaxLevel) ? ("+" + Mathf.Max(0, compSuitData.Proto.level - 1)) : Localization.Get("UI_Common_Max"));
				uiLabel_level.text = text;
				int attr = compSuitData.Proto.attr;
				int level = compSuitData.Proto.level;
				int rare = compSuitData.Item.rare;
				VecInt2 suitMainAttribute = Singleton<EquipManager>.Get().GetSuitMainAttribute(attr, level, rare);
				uiLabel_mainKey.text = GLMisc.GetAttributeTitle(suitMainAttribute.x);
				uiLabel_mainVal.text = GLMisc.GetAttributeValueText(suitMainAttribute.x, suitMainAttribute.y);
				List<VecInt2> suitExtraAttribute = Singleton<EquipManager>.Get().GetSuitExtraAttribute(compSuitData.Proto.entrys);
				List<VecInt2> suitEchoAttribute = Singleton<EquipManager>.Get().GetSuitEchoAttribute(compSuitData.Proto.entrys_echo);
				for (int j = 0; j < GlobalConfig.SUIT_ATTR_ONE_MAX; j++)
				{
					if (suitExtraAttribute != null && j < suitExtraAttribute.Count)
					{
						if (suitExtraAttribute.get_Item(j).y > 0)
						{
							GLMisc.SetActive(arrObj_attr[j], in_enable: true);
							arrLabel_extraKey[j].text = GLMisc.GetAttributeTitle(suitExtraAttribute.get_Item(j).x);
							arrLabel_extraVal[j].text = GLMisc.GetAttributeValueText(suitExtraAttribute.get_Item(j).x, suitExtraAttribute.get_Item(j).y);
						}
						else
						{
							GLMisc.SetActive(arrObj_attr[j], in_enable: false);
						}
					}
					else
					{
						GLMisc.SetActive(arrObj_attr[j], in_enable: false);
					}
				}
				SuitEchoUIBinder.Refresh(uiObj_echoTitle, arrObj_echoAttr, arrLabel_echoKey, arrLabel_echoVal, suitEchoAttribute, compSuitData.Proto.entrys_echo);
				string[] suitGroupEffectText = GLMisc.GetSuitGroupEffectText(compSuitData.Group);
				for (int k = 0; k < arrLabel_effect.Length; k++)
				{
					if (k < suitGroupEffectText.Length && k < GlobalConfig.SuitEffectStage.Count)
					{
						arrLabel_effect[k].text = string.Format(Localization.Get("UI_SuitGroupDescCommon"), GlobalConfig.SuitEffectStage.get_Item(k), suitGroupEffectText[k]);
					}
					else
					{
						arrLabel_effect[k].text = string.Empty;
					}
				}
			}
			else if (compData.GetDataType() == DyncDataType.Item)
			{
				GLMisc.SetActive(uiObj_suit, in_enable: false);
				GLMisc.SetActive(uiObj_food, in_enable: true);
				CompItemData compItemData = (CompItemData)(object)compData;
				GLMisc.SetActive(uiObj_btnLock, in_enable: false);
				GLMisc.SetActive(uiObj_discard, in_enable: false);
				uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(compItemData.Item.icon);
				uiSprite_rarity.color = CommonColor.GetRarity(compItemData.Item.rare);
				uiTexture_rarityPoint.color = CommonColor.GetRarity(compItemData.Item.rare);
				uiTexture_rarityPoint.alpha = 0.4f;
				for (int l = 0; l < arrObj_stars.Length; l++)
				{
					if (l < compItemData.Item.rare)
					{
						GLMisc.SetActive(arrObj_stars[l], in_enable: true);
					}
					else
					{
						GLMisc.SetActive(arrObj_stars[l], in_enable: false);
					}
				}
				uiLabel_name.text = compItemData.Item.name;
				GLMisc.SetText(uiLabel_seat, Localization.Get("UIPop_ItemType" + compItemData.Item.showType));
				uiLabel_level.text = string.Empty;
				uiLabel_desc.text = compItemData.Item.intro;
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_item, in_enable: false);
			GLMisc.SetActive(uiObj_empty, in_enable: true);
		}
		RefreshAttrScroll();
	}

	private void CallBack_RefreshExp(int current, float fill, int add, int max, int currentLevel, int newLevel, int maxLevel)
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
			uiLabel_levelTo.text = "+" + Mathf.Max(currentLevel - 1, newLevel - 1);
			GLMisc.SetActive(uiObj_levelArrow, in_enable: true);
		}
		else
		{
			uiLabel_levelTo.text = string.Empty;
			GLMisc.SetActive(uiObj_levelArrow, in_enable: false);
		}
	}

	private void CallBack_RefreshItemList()
	{
		dList_upgrade.ResetDList();
	}

	private void CallBack_RefreshLock(long itemId, bool locked)
	{
		GLMisc.SetActive(uiObj_lock, locked);
		GLMisc.SetActive(uiObj_unlock, !locked);
		dList_upgrade.RefreshLock(itemId);
	}

	public void CallBack_RefreshDiscard(long itemId, bool discard)
	{
		GLMisc.SetActive(uiObj_discardActive, discard);
		GLMisc.SetActive(uiObj_discardInactive, !discard);
		dList_upgrade.RefreshDiscard(itemId);
	}

	private void RefreshAttrScroll()
	{
		if (!(uiLayout_attr == null))
		{
			Transform transform = ((uiLayout_attr.transform.parent != null) ? uiLayout_attr.transform.parent : uiLayout_attr.transform);
			UIPanel componentInParent = transform.GetComponentInParent<UIPanel>();
			UIScrollView uIScrollView = ((componentInParent != null) ? componentInParent.GetComponent<UIScrollView>() : null);
			UIWidget component = transform.GetComponent<UIWidget>();
			if (component != null && component.enabled)
			{
				component.enabled = false;
			}
			uiLayout_attr.Reposition();
			if (componentInParent != null)
			{
				GLMisc.ResetDraggablePanelPosition_vert(componentInParent);
			}
			if (uIScrollView != null)
			{
				uIScrollView.InvalidateBounds();
				uIScrollView.ResetPosition();
				uIScrollView.UpdateScrollbars(recalculateBounds: true);
			}
		}
	}
}
