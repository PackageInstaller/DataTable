using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_SuitMergeSelect : UIBase
{
	private static readonly float _STAR_OFSSET_X = 15f;

	[Header("魂迹")]
	public UI2DSprite uiSprite_currentSuit;

	public UI2DSprite uiSprite_currentRarity;

	public Transform uiTrans_currentStar;

	public GameObject[] arrObj_currentStars = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	[Header("魂迹主属性")]
	public UILabel uiLabel_mainKey;

	public UILabel uiLabel_mainVal;

	[Header("魂迹额外属性")]
	public GameObject[] arrObj_attr = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject[] arrObj_attrActive = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject[] arrObj_attrInactive = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraKey = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraVal = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UI2DSprite[] arrSprite_merging = new UI2DSprite[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraEmpty = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject uiObj_echoTitle;

	public GameObject[] arrObj_echoAttr = new GameObject[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoKey = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoVal = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	[Header("魂迹提示")]
	public GameObject uiObj_tip;

	[Header("材料")]
	public GameObject uiObj_suit;

	public GameObject uiObj_empty;

	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_rarity;

	public Transform uiTrans_star;

	public GameObject[] arrObj_stars = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	public UILabel uiLabel_name;

	public UILabel uiLabel_level;

	[Header("材料主属性")]
	public UILabel uiLabel_mainKeySelect;

	public UILabel uiLabel_mainValSelect;

	[Header("材料额外属性")]
	public GameObject[] arrObj_attrSelect = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraKeySelect = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraValSelect = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject uiObj_echoTitleSelect;

	public GameObject[] arrObj_echoAttrSelect = new GameObject[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoKeySelect = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoValSelect = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	[Header("材料套装效果")]
	public UILabel[] arrLabel_effect = new UILabel[GlobalConfig.SUIT_GROUP_MAX];

	[Header("材料提示")]
	public UILabel uilabel_tipSelect;

	[Header("锁定状态")]
	public GameObject uiObj_lock;

	public GameObject uiObj_unlock;

	[Header("转移列表")]
	public DList_SuitMerge dList_merge;

	[Header("排序列表")]
	public UIInst_Sort uIInst_Sort;

	private Ctrl_SuitUpgradeSelect _ctrl_merge;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitMergeSelect_UpdateCurrentInfo>(CallBack_RefreshCurrentInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgradeSelect_UpdateSelectInfo>(CallBack_RefreshSelectInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitMergeSelect_UpdateItemList>(CallBack_RefreshMergeList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgradeSelect_UpdateSelectLock>(CallBack_RefreshLock);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitMergeSelect_SetSortOrder>(CallBack_InitSort);
		_ctrl_merge = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_SuitUpgradeSelect>();
		dList_merge.InitList();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_merge.RP_RequestMergeData();
		_ctrl_merge.RP_SetSortOrder();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitMergeSelect_UpdateCurrentInfo>(CallBack_RefreshCurrentInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgradeSelect_UpdateSelectInfo>(CallBack_RefreshSelectInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitMergeSelect_UpdateItemList>(CallBack_RefreshMergeList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgradeSelect_UpdateSelectLock>(CallBack_RefreshLock);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitMergeSelect_SetSortOrder>(CallBack_InitSort);
	}

	public void CB_SetFilter()
	{
		_ctrl_merge.RP_OpenMergeFilter();
	}

	public void CallBack_InitSort(SortType type, SortOrder order)
	{
		List<SortType> list = new List<SortType>
		{
			SortType.Level,
			SortType.Star
		};
		int initSortTypeIndex = list.IndexOf(type);
		uIInst_Sort.Init(list, new List<string>
		{
			GLMisc.GetSortTypeText(SortType.Level),
			GLMisc.GetSortTypeText(SortType.Star, isSuit: true)
		}, CallBack_SelectSortType, order, initSortTypeIndex);
	}

	public void CallBack_SelectSortType(SortType type, SortOrder order)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitPromote_ItemSorterClick>()?.Invoke(new List<SortType> { type }, order);
	}

	public void CB_Confirm()
	{
		_ctrl_merge.RP_ConfirmMerge();
	}

	public void CB_Lock()
	{
		_ctrl_merge.RP_Lock();
	}

	public void CB_Back()
	{
		_ctrl_merge.RP_BackMerge();
	}

	private void CallBack_RefreshCurrentInfo(CompSuitData compData)
	{
		if (!compData.Valid())
		{
			return;
		}
		uiSprite_currentSuit.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(compData.Item.icon);
		uiSprite_currentRarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG + ((compData.Rarity == 0) ? 1 : compData.Rarity));
		for (int i = 0; i < arrObj_currentStars.Length; i++)
		{
			if (i < compData.Rarity)
			{
				GLMisc.SetActive(arrObj_currentStars[i], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(arrObj_currentStars[i], in_enable: false);
			}
		}
		Vector3 localPosition = uiTrans_currentStar.localPosition;
		localPosition.x = _STAR_OFSSET_X * (float)(GlobalConfig.ITEM_RARITY_MAX - compData.Rarity);
		uiTrans_currentStar.localPosition = localPosition;
		int attr = compData.Proto.attr;
		int level = compData.Proto.level;
		int rare = compData.Item.rare;
		VecInt2 suitMainAttribute = Singleton<EquipManager>.Get().GetSuitMainAttribute(attr, level, rare);
		uiLabel_mainKey.text = GLMisc.GetAttributeTitle(suitMainAttribute.x);
		uiLabel_mainVal.text = GLMisc.GetAttributeValueText(suitMainAttribute.x, suitMainAttribute.y);
		List<VecInt2> suitExtraAttribute = Singleton<EquipManager>.Get().GetSuitExtraAttribute(compData.Proto.entrys, compData.Item.rare, compData.Proto.level, 0);
		List<VecInt2> suitEchoAttribute = Singleton<EquipManager>.Get().GetSuitEchoAttribute(compData.Proto.entrys_echo, compData.Item.rare, compData.Proto.level, 0);
		bool flag = true;
		for (int j = 0; j < GlobalConfig.SUIT_ATTR_ONE_MAX; j++)
		{
			if (suitExtraAttribute != null && j < suitExtraAttribute.Count)
			{
				GLMisc.SetActive(arrObj_attr[j], in_enable: true);
				if (suitExtraAttribute.get_Item(j).y > 0)
				{
					GLMisc.SetActive(arrObj_attrActive[j], in_enable: true);
					GLMisc.SetActive(arrObj_attrInactive[j], in_enable: false);
					arrLabel_extraKey[j].text = GLMisc.GetAttributeTitle(suitExtraAttribute.get_Item(j).x);
					arrLabel_extraVal[j].text = GLMisc.GetAttributeValueText(suitExtraAttribute.get_Item(j).x, suitExtraAttribute.get_Item(j).y);
					continue;
				}
				GLMisc.SetActive(arrObj_attrActive[j], in_enable: false);
				GLMisc.SetActive(arrObj_attrInactive[j], in_enable: true);
				if (flag)
				{
					GLMisc.SetActive(arrSprite_merging[j], in_enable: true);
					arrLabel_extraEmpty[j].text = Localization.Get("UI_SuitUpgrade_Ready");
					flag = false;
				}
				else
				{
					GLMisc.SetActive(arrSprite_merging[j], in_enable: false);
					arrLabel_extraEmpty[j].text = Localization.Get("UI_SuitUpgrade_Empty");
				}
			}
			else
			{
				GLMisc.SetActive(arrObj_attr[j], in_enable: false);
			}
		}
		SuitEchoUIBinder.Refresh(uiObj_echoTitle, arrObj_echoAttr, arrLabel_echoKey, arrLabel_echoVal, suitEchoAttribute, compData.Proto.entrys_echo);
	}

	private void CallBack_RefreshSelectInfo(IDynamicData compData)
	{
		if (compData.Valid() && compData.GetDataType() == DyncDataType.Suit)
		{
			CompSuitData compSuitData = (CompSuitData)(object)compData;
			GLMisc.SetActive(uiObj_suit, in_enable: true);
			GLMisc.SetActive(uiObj_empty, in_enable: false);
			bool flag = compSuitData.Proto.locked == 1;
			GLMisc.SetActive(uiObj_lock, flag);
			GLMisc.SetActive(uiObj_unlock, !flag);
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(compSuitData.Item.icon);
			uiSprite_rarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG + ((compSuitData.Rarity == 0) ? 1 : compSuitData.Rarity));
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
			Vector3 localPosition = uiTrans_star.localPosition;
			localPosition.x = _STAR_OFSSET_X * (float)(GlobalConfig.ITEM_RARITY_MAX - compSuitData.Rarity);
			uiTrans_star.localPosition = localPosition;
			uiLabel_name.text = compSuitData.Item.name;
			int suitMaxLevel = DataMisc.GetSuitMaxLevel(compSuitData.Item.rare);
			string text = ((compSuitData.Proto.level < suitMaxLevel) ? compSuitData.Proto.level.ToString() : Localization.Get("UI_Common_Max"));
			uiLabel_level.text = text + "/" + suitMaxLevel;
			int attr = compSuitData.Proto.attr;
			int level = compSuitData.Proto.level;
			int rare = compSuitData.Item.rare;
			VecInt2 suitMainAttribute = Singleton<EquipManager>.Get().GetSuitMainAttribute(attr, level, rare);
			uiLabel_mainKeySelect.text = GLMisc.GetAttributeTitle(suitMainAttribute.x);
			uiLabel_mainValSelect.text = GLMisc.GetAttributeValueText(suitMainAttribute.x, suitMainAttribute.y);
			List<VecInt2> suitExtraAttribute = Singleton<EquipManager>.Get().GetSuitExtraAttribute(compSuitData.Proto.entrys);
			List<VecInt2> suitEchoAttribute = Singleton<EquipManager>.Get().GetSuitEchoAttribute(compSuitData.Proto.entrys_echo);
			for (int j = 0; j < GlobalConfig.SUIT_ATTR_ONE_MAX; j++)
			{
				if (suitExtraAttribute != null && j < suitExtraAttribute.Count)
				{
					if (suitExtraAttribute.get_Item(j).y > 0)
					{
						GLMisc.SetActive(arrObj_attrSelect[j], in_enable: true);
						arrLabel_extraKeySelect[j].text = GLMisc.GetAttributeTitle(suitExtraAttribute.get_Item(j).x);
						arrLabel_extraValSelect[j].text = GLMisc.GetAttributeValueText(suitExtraAttribute.get_Item(j).x, suitExtraAttribute.get_Item(j).y);
					}
					else
					{
						GLMisc.SetActive(arrObj_attrSelect[j], in_enable: false);
					}
				}
				else
				{
					GLMisc.SetActive(arrObj_attrSelect[j], in_enable: false);
				}
			}
			SuitEchoUIBinder.Refresh(uiObj_echoTitleSelect, arrObj_echoAttrSelect, arrLabel_echoKeySelect, arrLabel_echoValSelect, suitEchoAttribute, compSuitData.Proto.entrys_echo);
			string[] suitGroupEffectText = GLMisc.GetSuitGroupEffectText(compSuitData.Group);
			for (int k = 0; k < arrLabel_effect.Length; k++)
			{
				if (k < suitGroupEffectText.Length)
				{
					arrLabel_effect[k].text = suitGroupEffectText[k];
				}
				else
				{
					arrLabel_effect[k].text = string.Empty;
				}
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_suit, in_enable: false);
			GLMisc.SetActive(uiObj_empty, in_enable: true);
		}
	}

	private void CallBack_RefreshMergeList()
	{
		dList_merge.ResetDList();
	}

	private void CallBack_RefreshLock(long itemId, bool locked)
	{
		GLMisc.SetActive(uiObj_lock, locked);
		GLMisc.SetActive(uiObj_unlock, !locked);
		dList_merge.RefreshLock(itemId);
	}
}
