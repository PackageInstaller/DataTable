using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_CatalogTipsCore : UIBase
{
	public UILabel uilabel_title;

	[Header("背景底")]
	public UI2DSprite sprite_bg;

	[Header("记忆信息")]
	public UITexture texture_core;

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

	public DEffect_Toggle toggle;

	private GameData_Item _itemData;

	private int _level;

	private int _breakLevel;

	private int _awakeLevel;

	public override void Init()
	{
		base.Init();
		GameData_Equip selectEquip = Singleton<CatalogMgr>.Get().SelectEquip;
		_itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(selectEquip.ID);
		CallBack_ClickMinLevel();
	}

	public override void Term()
	{
		base.Term();
	}

	public void RefreshCoreData()
	{
		if (_itemData != null)
		{
			RefreshCoreItem(_itemData);
			RefreshCoreLevel(_itemData.ID, _level, _breakLevel);
			RefreshCoreAwake(_awakeLevel);
			GameData_EquipAwake equipAwakeData = DataMisc.GetEquipAwakeData(_itemData.ID, _awakeLevel);
			GameData_Equip equipDataOfItemCsvId = DataMisc.GetEquipDataOfItemCsvId(_itemData.ID);
			if (equipDataOfItemCsvId != null)
			{
				RefreshCoreType(equipDataOfItemCsvId.charType);
				RefreshCoreSkillDesc((equipAwakeData != null) ? equipAwakeData.effectDesc : "");
			}
			CharacterAttribute weaponAttribute = Singleton<EquipManager>.Get().GetWeaponAttribute(_itemData.ID, _level);
			RefreshCoreAttr(weaponAttribute);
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

	public void CallBack_ClickMinLevel()
	{
		toggle.SwitchTo(0);
		_level = 1;
		_breakLevel = 0;
		_awakeLevel = 0;
		RefreshCoreData();
	}

	public void CallBack_ClickMaxLevel()
	{
		toggle.SwitchTo(1);
		_breakLevel = DataMisc.GetEquipMaxBreakLv(_itemData.ID);
		_level = DataMisc.GetEquipLevelLimit(_itemData.ID, _breakLevel).levelLimit;
		_awakeLevel = GlobalConfig.WEAPON_AWAKE_MAX;
		RefreshCoreData();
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
