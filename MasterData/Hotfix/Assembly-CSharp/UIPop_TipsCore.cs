using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

public class UIPop_TipsCore : UIBase
{
	public UILabel uilabel_title;

	[Header("背景底")]
	public UI2DSprite sprite_bg;

	[Header("珖影信息")]
	public UITexture texture_core;

	public Transform trans_locked;

	public Transform trans_unlock;

	public UI2DSprite sprite_element;

	public UI2DSprite sprite_element1;

	public UILabel uilabel_awakeLevel;

	public UILabel uilabel_levelNum;

	public UILabel uilabel_skillEffect;

	public UILabel uilabel_skillDesc;

	public UILabel uilabel_worldDesc;

	public UI2DSprite sprite_rarity;

	public Transform trans_starList;

	public Transform trans_attrList;

	public Transform trans_attrItem;

	[Header("穿戴者")]
	public UI2DSprite uiSprite_wear;

	public UILabel uiLabel_wear;

	public Transform trans_growUpBtn;

	public CompWeaponData _currComData;

	private GameData_Item _itemData;

	private TipsType _currType;

	private Action _leaveAction;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_TipsCore_RefreshCoreData>(RefreshCoreData);
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_TipsCore_RefreshItemData>(RefreshCoreData);
	}

	public override void Term()
	{
		base.Term();
		_leaveAction?.Invoke();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_TipsCore_RefreshCoreData>(RefreshCoreData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_TipsCore_RefreshItemData>(RefreshCoreData);
	}

	public void RefreshCoreData(CompWeaponData comData, Action leaveAction = null, TipsType type = TipsType.Package)
	{
		_currComData = comData;
		_itemData = _currComData.Item;
		_currType = type;
		if (_currComData.Valid())
		{
			_leaveAction = leaveAction;
			RefreshCoreItem(_currComData.Item);
			RefreshCoreLevel(_currComData.Item.ID, _currComData.Proto.level, _currComData.Proto.level_break);
			RefreshCoreAwake(_currComData.Proto.awake);
			RefreshCoreLock(_currComData.Proto.locked == 1);
			RefreshCoreType(_currComData.Weapon.charType);
			RefreshCoreSkillDesc((_currComData.WeaponAwake != null) ? _currComData.WeaponAwake.effectDesc : "");
			RefreshCoreAttr(_currComData.Attribute);
			RefreshWearData();
			RefreshGrowUpBtn(type == TipsType.Package);
		}
	}

	public void RefreshCoreData(GameData_Item itemData, Action leaveAction = null, TipsType type = TipsType.Preview)
	{
		_currType = type;
		_itemData = itemData;
		if (itemData != null)
		{
			_leaveAction = leaveAction;
			RefreshCoreItem(itemData);
			RefreshCoreLevel(itemData.ID, 1, 1);
			RefreshCoreAwake(0);
			RefreshCoreLock(type == TipsType.RewardGet);
			GameData_EquipAwake equipAwakeData = DataMisc.GetEquipAwakeData(itemData.ID, 0);
			GameData_Equip equipDataOfItemCsvId = DataMisc.GetEquipDataOfItemCsvId(itemData.ID);
			if (equipDataOfItemCsvId != null)
			{
				RefreshCoreType(equipDataOfItemCsvId.charType);
				RefreshCoreSkillDesc((equipAwakeData != null) ? equipAwakeData.effectDesc : "");
			}
			CharacterAttribute weaponAttribute = Singleton<EquipManager>.Get().GetWeaponAttribute(itemData.ID, 1);
			RefreshCoreAttr(weaponAttribute);
			RefreshWearData();
			RefreshGrowUpBtn(type == TipsType.Package);
		}
	}

	public void RefreshCoreItem(GameData_Item itemData)
	{
		if (itemData != null)
		{
			GLMisc.SetText(uilabel_title, itemData.name);
			GLMisc.SetUITexture(texture_core, GLMisc.LoadUITexture(itemData.icon, "TipsCore"));
			int rare = itemData.rare;
			Color rarity = CommonColor.GetRarity(rare);
			GLMisc.SetColor(sprite_rarity, rarity);
			for (int i = 0; i < 5; i++)
			{
				GLMisc.SetActive(trans_starList, "spriteStar" + (i + 1), i < rare);
			}
			GLMisc.SetText(uilabel_worldDesc, GLMisc.ReplaceSpace(itemData.desc));
		}
	}

	public void RefreshCoreLevel(int cItemId, int level, int breakLevel)
	{
		int equipLvEdge = DataMisc.GetEquipLvEdge(cItemId, breakLevel);
		GLMisc.SetText(uilabel_levelNum, level + "/" + equipLvEdge);
	}

	public void RefreshCoreAwake(int awakenLv)
	{
		GLMisc.SetText(uilabel_awakeLevel, awakenLv.ToString());
	}

	public void RefreshCoreLock(bool isLock)
	{
		if (_currType == TipsType.Preview)
		{
			GLMisc.SetActive(trans_locked, in_enable: false);
			GLMisc.SetActive(trans_unlock, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(trans_locked, isLock);
			GLMisc.SetActive(trans_unlock, !isLock);
		}
	}

	public void RefreshCoreType(int type)
	{
		Sprite sprite = MonoSingleton<UIAtlasMgr>.Get().Core.GetSprite("Trait" + type);
		GLMisc.SetUI2DSprite(sprite_element, sprite);
		GLMisc.SetUI2DSprite(sprite_element1, sprite);
		GLMisc.SetText(uilabel_skillEffect, string.Format(Localization.Get("UIPop_TipsCoreTraitEffect"), Localization.Get("UI_TraitDesc" + type)));
	}

	public void RefreshCoreSkillDesc(string in_desc)
	{
		if (in_desc != null)
		{
			GLMisc.SetText(uilabel_skillDesc, in_desc);
		}
	}

	public void RefreshCoreAttr(CharacterAttribute attribute)
	{
		GLMisc.HideAllChild(trans_attrList);
		Transform childWithClone = GLMisc.GetChildWithClone(trans_attrList, "HP", trans_attrItem);
		GLMisc.SetText(childWithClone, "label_Title", Localization.Get("UI_Attr_HP"));
		GLMisc.SetText(childWithClone, "label_Value", attribute.GetValue(CharacterAttribKey.HP).ToString());
		GLMisc.SetActive(childWithClone, "sprite_bg", in_enable: false);
		Transform childWithClone2 = GLMisc.GetChildWithClone(trans_attrList, "Attack", trans_attrItem);
		GLMisc.SetText(childWithClone2, "label_Title", Localization.Get("UI_Attr_Attack"));
		GLMisc.SetText(childWithClone2, "label_Value", attribute.GetValue(CharacterAttribKey.Attack).ToString());
		GLMisc.SetActive(childWithClone2, "sprite_bg", in_enable: true);
		Transform childWithClone3 = GLMisc.GetChildWithClone(trans_attrList, "Defence", trans_attrItem);
		GLMisc.SetText(childWithClone3, "label_Title", Localization.Get("UI_Attr_Defence"));
		GLMisc.SetText(childWithClone3, "label_Value", attribute.GetValue(CharacterAttribKey.Defence).ToString());
		GLMisc.SetActive(childWithClone3, "sprite_bg", in_enable: false);
		UIGrid component = trans_attrList.GetComponent<UIGrid>();
		if (component != null)
		{
			component.Reposition();
		}
		trans_attrList.parent.GetComponent<UIWidget>().height = 1;
		trans_attrList.parent.GetComponent<UIWidget>().height = (int)NGUIMath.CalculateRelativeWidgetBounds(trans_attrList.parent).size.y;
	}

	private void RefreshWearData()
	{
		if (_currType == TipsType.Package && _currComData.Wear != null)
		{
			GLMisc.SetActive(uiSprite_wear.transform.parent, in_enable: true);
			GLMisc.SetUI2DSprite(uiSprite_wear, MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite(_currComData.Wear.Avatar.Data.icon));
			GLMisc.SetText(uiLabel_wear, _currComData.Wear.Avatar.Data.name + Localization.Get("UI_Weared"));
		}
		else
		{
			GLMisc.SetActive(uiSprite_wear.transform.parent, in_enable: false);
		}
	}

	private void RefreshGrowUpBtn(bool isShow)
	{
		GLMisc.SetActive(trans_growUpBtn, isShow);
	}

	public void CallBack_ClickGrowUpBtn()
	{
		closeMe();
		CoreStrengthModel model = Singleton<DataModelManager>.Get().GetModel<CoreStrengthModel>();
		model.UpdateCurrentCore(_currComData);
		model.CurrSelectPage = CoreStrengthPage.Upgrade;
		model.SelectItemList.Clear();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CoreStrength });
	}

	public void CallBack_ClickLockBtn()
	{
		if (_currComData.Valid())
		{
			Singleton<EquipManager>.Get().UnlockEquip(_currComData.Proto.itemId, () =>
			{
				_currComData.Proto.locked = 0;
				RefreshCoreLock(isLock: false);
				Singleton<SignalManager>.Get().Find<Signal_BackPack_LockRefresh>()?.Invoke();
			}, () =>
			{
			});
		}
	}

	public void CallBack_ClickUnlockBtn()
	{
		if (_currComData.Valid())
		{
			Singleton<EquipManager>.Get().LockEquip(_currComData.Proto.itemId, () =>
			{
				_currComData.Proto.locked = 1;
				RefreshCoreLock(isLock: true);
				Singleton<SignalManager>.Get().Find<Signal_BackPack_LockRefresh>()?.Invoke();
			}, () =>
			{
			});
		}
	}

	public void CallBack_ClickViewBtn()
	{
		if (_itemData != null)
		{
			CommonUI.OpenCoreView(_itemData);
		}
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		SetContentToCenter();
	}

	private void SetContentToCenter()
	{
		float y = (float)(sprite_bg.height / 2) - sprite_bg.transform.localPosition.y;
		Vector3 localPosition = uiObj_UIContent.transform.localPosition;
		localPosition.y = y;
		uiObj_UIContent.transform.localPosition = localPosition;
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
