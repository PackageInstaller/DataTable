using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_TipsSuit : UIBase
{
	public UILabel label_title;

	public UI2DSprite bg;

	[Header("道具详情")]
	public UILabel uiLabel_seat;

	public UI2DSprite sprite_rarity;

	public UI2DSprite sprite_rarity1;

	public UI2DSprite sprite_icon;

	public Transform trans_starList;

	public UILabel label_itemName;

	public UILabel label_level;

	public Transform trans_lock;

	public Transform trans_unlock;

	[Header("弃置")]
	public GameObject uiObj_discard;

	public UI2DSprite uiSprite_discardRarity;

	public GameObject uiObj_discardActive;

	public GameObject uiObj_discardInactive;

	[Header("属性界面")]
	public GameObject hasAttr;

	public GameObject hasnAttr;

	public UIWidget widget_attrPanel;

	public UILabel label_mainAttrName;

	public UILabel label_mainAttrValue;

	public Transform trans_viceAttrGrid;

	public Transform trans_viceAttrItem;

	public GameObject uiObj_echoTitle;

	public GameObject[] arrObj_echoAttr = new GameObject[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoKey = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoValue = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	private Transform trans_groupEffectPanel;

	private UILabel uiLabel_groupName;

	private UILabel uiLabel_desc;

	[Header("穿戴者")]
	public UI2DSprite uiSprite_wear;

	public UILabel uiLabel_wear;

	public Transform trans_growUpBtn;

	public CompSuitData _currSuitData;

	private TipsType _currType;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_TipsSuit_RefreshItemData>(RefreshItemData);
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_TipsSuit_RefreshCompSuitData>(RefreshItemData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Suit_RefreshDiscard>(CallBack_DiscardSuit);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_TipsSuit_RefreshItemData>(RefreshItemData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_TipsSuit_RefreshCompSuitData>(RefreshItemData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Suit_RefreshDiscard>(CallBack_DiscardSuit);
	}

	public void RefreshItemData(CompSuitData compData, Action leaveAction = null, TipsType type = TipsType.Package)
	{
		_currSuitData = compData;
		_currType = type;
		if (!_currSuitData.Valid())
		{
			closeMe();
			return;
		}
		RefreshTypePanel();
		RefreshItemData(_currSuitData.Item, _currSuitData.Proto.level - 1);
		RefreshLock(_currSuitData.Proto.locked == 1);
		uiSprite_discardRarity.color = CommonColor.GetRarity(compData.Rarity);
		bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(compData.Proto.itemId);
		RefreshDiscard(discardFlag);
		RefreshAttr();
		RefreshGroupEffect(_currSuitData.Group);
		RefreshWear();
		GLMisc.SetActive(uiObj_discard, compData.Valid());
	}

	public void RefreshItemData(GameData_Item itemData, Action leaveAction = null, TipsType type = TipsType.Preview)
	{
		_currType = type;
		if (itemData == null)
		{
			closeMe();
			return;
		}
		RefreshTypePanel();
		RefreshItemData(itemData, 0);
		RefreshLock(isLock: false);
		RefreshDiscard(discard: false);
		RefreshGroupEffect(GetEquipSuitGroupData(itemData));
		RefreshWear();
		GLMisc.SetActive(uiObj_discard, in_enable: false);
	}

	private void RefreshItemData(GameData_Item itemData, int level)
	{
		int num = ((itemData.rare == 0) ? 1 : itemData.rare);
		GLMisc.SetActive(label_level, _currType != TipsType.Preview);
		GLMisc.SetText(label_level, "+" + level);
		Color rarity = CommonColor.GetRarity(num);
		rarity.a = sprite_rarity.color.a;
		GLMisc.SetColor(sprite_rarity, rarity);
		rarity.a = sprite_rarity1.color.a;
		GLMisc.SetColor(sprite_rarity1, rarity);
		for (int i = 0; i < 5; i++)
		{
			GLMisc.SetActive(trans_starList, "spriteStar" + (i + 1), i < num);
		}
		GLMisc.SetText(label_itemName, itemData.name);
		GLMisc.SetText(uiLabel_desc, GLMisc.ReplaceSpace(itemData.desc));
		if (itemData.itemType == 103)
		{
			GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(itemData.icon));
			GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(itemData.ID);
			GLMisc.SetText(uiLabel_seat, Localization.Format("UIPop_TipsSuitSeat", equipSuit.seat));
			GLMisc.SetText(label_title, Localization.Get("UIPop_TipsTitle2"));
			GLMisc.SetText(uiLabel_groupName, "");
		}
		else if (itemData.itemType == 105)
		{
			GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().SuitGroup.GetSprite(itemData.icon));
			GLMisc.SetText(uiLabel_seat, Localization.Get("UIPop_ItemType" + itemData.showType));
			GLMisc.SetText(label_title, Localization.Get("UIPop_TipsTitle4"));
			GLMisc.SetText(uiLabel_groupName, Localization.Get("UI_GroupEffect"));
		}
		GLMisc.SetActive(uiObj_discard, in_enable: false);
	}

	private void RefreshTypePanel()
	{
		GameObject gameObject = hasnAttr;
		if (_currType == TipsType.Package)
		{
			bg.height = 1484;
			GLMisc.SetActive(hasAttr, in_enable: true);
			GLMisc.SetActive(hasnAttr, in_enable: false);
			gameObject = hasAttr;
			GLMisc.SetActive(trans_growUpBtn, in_enable: true);
		}
		else if (_currType == TipsType.RewardGet)
		{
			bg.height = 1247;
			Vector3 localPosition = uiObj_UIContent.transform.localPosition;
			localPosition.y = -121f;
			GLMisc.SetActive(hasAttr, in_enable: true);
			GLMisc.SetActive(hasnAttr, in_enable: false);
			gameObject = hasAttr;
			GLMisc.SetActive(trans_growUpBtn, in_enable: false);
		}
		else if (_currType == TipsType.Preview)
		{
			GLMisc.SetActive(hasAttr, in_enable: false);
			GLMisc.SetActive(hasnAttr, in_enable: true);
			gameObject = hasnAttr;
			Vector3 localPosition2 = uiObj_UIContent.transform.localPosition;
			localPosition2.y = -316f;
			uiObj_UIContent.transform.localPosition = localPosition2;
			bg.height = 856;
			GLMisc.SetActive(trans_growUpBtn, in_enable: false);
		}
		GLMisc.SetActive(trans_growUpBtn, _currType == TipsType.Package);
		trans_groupEffectPanel = GLMisc.GetChild(gameObject.transform, "scroll/GroupEffectPanel");
		uiLabel_groupName = GLMisc.GetChild(trans_groupEffectPanel, "label_groupName").GetComponent<UILabel>();
		uiLabel_desc = GLMisc.GetChild(gameObject.transform, "scroll/world_desc").GetComponent<UILabel>();
	}

	private void RefreshLock(bool isLock)
	{
		if (_currType == TipsType.Preview)
		{
			GLMisc.SetActive(trans_lock, in_enable: false);
			GLMisc.SetActive(trans_unlock, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(trans_lock, isLock);
			GLMisc.SetActive(trans_unlock, !isLock);
		}
	}

	private void RefreshDiscard(bool discard)
	{
		GLMisc.SetActive(uiObj_discardActive, discard);
		GLMisc.SetActive(uiObj_discardInactive, !discard);
	}

	public void RefreshAttr()
	{
		RefreshMainAttr();
		RefreshViceAttr();
	}

	public void RefreshMainAttr()
	{
		VecInt2 suitMainAttribute = Singleton<EquipManager>.Get().GetSuitMainAttribute(_currSuitData.Proto.attr, _currSuitData.Proto.level, _currSuitData.Rarity);
		GLMisc.SetText(label_mainAttrName, GLMisc.GetAttributeTitle(suitMainAttribute.x));
		GLMisc.SetText(label_mainAttrValue, GLMisc.GetAttributeValueText(suitMainAttribute.x, suitMainAttribute.y));
	}

	public void RefreshViceAttr()
	{
		List<VecInt2> suitExtraAttribute = Singleton<EquipManager>.Get().GetSuitExtraAttribute(_currSuitData.Proto.entrys, _currSuitData.Rarity, _currSuitData.Proto.level, 0);
		List<VecInt2> suitEchoAttribute = Singleton<EquipManager>.Get().GetSuitEchoAttribute(_currSuitData.Proto.entrys_echo, _currSuitData.Rarity, _currSuitData.Proto.level, 0);
		GLMisc.HideAllChild(trans_viceAttrGrid);
		int num = 0;
		for (int i = 0; i < GlobalConfig.SUIT_ATTR_ONE_MAX; i++)
		{
			if (i >= suitExtraAttribute.Count)
			{
				continue;
			}
			VecInt2 vecInt = suitExtraAttribute.get_Item(i);
			if (vecInt.y > 0)
			{
				num++;
				Transform childWithClone = GLMisc.GetChildWithClone(trans_viceAttrGrid, i.ToString(), trans_viceAttrItem);
				if (childWithClone != null)
				{
					GLMisc.SetText(childWithClone, "label_attrName", GLMisc.GetAttributeTitle(vecInt.x));
					GLMisc.SetText(childWithClone, "label_attrValue", GLMisc.GetAttributeValueText(vecInt.x, vecInt.y));
					GLMisc.SetActive(childWithClone, "sprite_bg", i % 2 != 0);
				}
			}
		}
		SuitEchoUIBinder.SetAsLastSibling(uiObj_echoTitle, arrObj_echoAttr);
		SuitEchoUIBinder.Refresh(uiObj_echoTitle, arrObj_echoAttr, arrLabel_echoKey, arrLabel_echoValue, suitEchoAttribute, _currSuitData.Proto.entrys_echo);
		trans_viceAttrGrid.gameObject.SafeAddComponent<UIGrid>().Reposition();
		widget_attrPanel.height = 10;
		widget_attrPanel.height = (int)NGUIMath.CalculateRelativeWidgetBounds(widget_attrPanel.transform).size.y;
	}

	public void RefreshGroupEffect(GameData_EquipSuitGroup groupData)
	{
		if (groupData == null)
		{
			return;
		}
		if (uiLabel_groupName.text == "")
		{
			GLMisc.SetText(uiLabel_groupName, groupData.name);
		}
		string[] suitGroupEffectText = GLMisc.GetSuitGroupEffectText(groupData);
		for (int i = 0; i < 2; i++)
		{
			if (i < GlobalConfig.SuitEffectStage.Count)
			{
				UILabel uILabel = GLMisc.GetUILabel(GLMisc.GetChild(trans_groupEffectPanel, "GroupEffect" + i, isActive: true), "label_effectDesc");
				string text = "-";
				if (i < suitGroupEffectText.Length && !string.IsNullOrEmpty(suitGroupEffectText[i]))
				{
					switch (i)
					{
					case 0:
						text = string.Format(Localization.Get("UI_SuitGroupCount"), 2) + ":";
						break;
					case 1:
						text = string.Format(Localization.Get("UI_SuitGroupCount"), 4) + ":";
						break;
					}
					text += suitGroupEffectText[i];
				}
				GLMisc.SetText(uILabel, text);
			}
			else
			{
				GLMisc.SetActive(trans_groupEffectPanel, "GroupEffect" + i, in_enable: false);
			}
		}
	}

	public void RefreshWear()
	{
		if (uiSprite_wear == null)
		{
			return;
		}
		if (_currType != TipsType.Package)
		{
			GLMisc.SetActive(uiSprite_wear.transform.parent, in_enable: false);
			return;
		}
		GameData_ModelAvatar gameData_ModelAvatar = _currSuitData.Owner?.Avatar?.Data;
		if (gameData_ModelAvatar == null)
		{
			GLMisc.SetActive(uiSprite_wear.transform.parent, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiSprite_wear.transform.parent, in_enable: true);
		GLMisc.SetUI2DSprite(uiSprite_wear, MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite(gameData_ModelAvatar.icon));
		GLMisc.SetText(uiLabel_wear, gameData_ModelAvatar.name + Localization.Get("UI_Weared"));
	}

	public void CallBack_ClickGrowUpBtn()
	{
		if (_currSuitData.Valid())
		{
			HelperGotoUI.Go(18 + ";" + _currSuitData.Proto.itemId);
		}
	}

	public void CallBack_ClickLockBtn()
	{
		if (_currSuitData.Valid())
		{
			Singleton<EquipManager>.Get().UnlockEquip(_currSuitData.Proto.itemId, () =>
			{
				_currSuitData.Proto.locked = 0;
				RefreshLock(isLock: false);
				Singleton<SignalManager>.Get().Find<Signal_BackPack_LockRefresh>()?.Invoke();
			}, () =>
			{
			});
		}
	}

	public void CallBack_ClickUnlockBtn()
	{
		if (_currSuitData.Valid())
		{
			Singleton<EquipManager>.Get().LockEquip(_currSuitData.Proto.itemId, () =>
			{
				_currSuitData.Proto.locked = 1;
				RefreshLock(isLock: true);
				Singleton<SignalManager>.Get().Find<Signal_BackPack_LockRefresh>()?.Invoke();
			}, () =>
			{
			});
		}
	}

	public void CB_Discard()
	{
		if (_currSuitData.Valid())
		{
			long itemId = _currSuitData.Proto.itemId;
			bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(itemId);
			Singleton<EquipManager>.Get().SetDiscardFlag(_currSuitData.Proto.itemId, !discardFlag, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Suit_RefreshDiscard>()?.Invoke(_currSuitData);
			});
		}
	}

	private void CallBack_DiscardSuit(CompSuitData suit)
	{
		if (suit.Valid() && _currSuitData.Valid())
		{
			long itemId = suit.Proto.itemId;
			if (_currSuitData.Proto.itemId == itemId)
			{
				bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(itemId);
				RefreshDiscard(discardFlag);
			}
		}
	}

	private GameData_EquipSuitGroup GetEquipSuitGroupData(GameData_Item itemData)
	{
		if (itemData.itemType == 103)
		{
			GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(itemData.ID);
			if (equipSuit != null)
			{
				return DataMisc.GetEquipSuitGroupData(equipSuit.groupId);
			}
		}
		else if (itemData.itemType == 105)
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_EquipSuitGroup> dataList);
			string text = itemData.ID.ToString();
			for (int i = 0; i < dataList.Count; i++)
			{
				string[] array = dataList.get_Item(i).show_item.Split('|');
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j] == text)
					{
						return dataList.get_Item(i);
					}
				}
			}
		}
		return null;
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
