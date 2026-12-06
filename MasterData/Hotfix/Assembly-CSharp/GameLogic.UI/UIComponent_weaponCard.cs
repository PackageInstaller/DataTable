using System;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_weaponCard : UIComponentBase
{
	private static readonly string WEAPON_CARD_PATH = "WeaponCard";

	[Header("礼装图标")]
	public UITexture uiTexture_icon;

	[Header("礼装特质")]
	public UI2DSprite uiSprite_trait;

	[Header("星级")]
	public UI2DSprite[] arrSprite_star = new UI2DSprite[GlobalConfig.ITEM_RARITY_MAX];

	[Header("觉醒")]
	public GameObject uiObj_awake;

	public UI2DSprite[] arrSprite_awake = new UI2DSprite[GlobalConfig.WEAPON_AWAKE_MAX];

	[Header("武器属性")]
	public Transform uiTrans_attr;

	public GameObject[] arrObj_mainTip = new GameObject[GlobalConfig.WEAPON_ATTR_MAX];

	public UILabel[] arrLabel_attrKey = new UILabel[GlobalConfig.WEAPON_ATTR_MAX];

	public UILabel[] arrLabel_attrVal = new UILabel[GlobalConfig.WEAPON_ATTR_MAX];

	[Header("技能")]
	public GameObject uiObj_skill;

	public UILabel uiLabel_skillName;

	public UILabel uiLabel_skillLevel;

	public override void Reset()
	{
		uiTexture_icon.mainTexture = null;
		for (int i = 0; i < arrSprite_star.Length; i++)
		{
			GLMisc.SetActive(arrSprite_star[i].gameObject, in_enable: false);
		}
		for (int j = 0; j < GlobalConfig.WEAPON_AWAKE_MAX; j++)
		{
			arrSprite_awake[j].color = CommonColor.C_151416;
		}
	}

	public void RefreshData(CompWeaponData data, Action<UIComponent_weapon> callback = null)
	{
		if (!data.Valid())
		{
			Reset();
			return;
		}
		uiTexture_icon.mainTexture = GLMisc.LoadUITexture(data.Item.icon, WEAPON_CARD_PATH);
		for (int i = 0; i < arrSprite_star.Length; i++)
		{
			GLMisc.SetActive(arrSprite_star[i].gameObject, i < data.Item.rare);
		}
		GLMisc.SetActive(uiObj_awake, data.Proto.awake > 0);
		for (int j = 0; j < GlobalConfig.WEAPON_AWAKE_MAX; j++)
		{
			if (j < data.Proto.awake)
			{
				arrSprite_awake[j].color = CommonColor.C_F3CC47;
			}
			else
			{
				arrSprite_awake[j].color = CommonColor.C_151416;
			}
		}
		uiSprite_trait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Equip.GetSprite(GlobalConfig.CHARACTER_TRAIT + data.Weapon.charType);
		switch (data.Weapon.charType)
		{
		case 0:
			uiSprite_trait.color = CommonColor.C_666666;
			break;
		case 1:
			uiSprite_trait.color = CommonColor.C_TRAIT1;
			break;
		case 2:
			uiSprite_trait.color = CommonColor.C_TRAIT2;
			break;
		case 3:
			uiSprite_trait.color = CommonColor.C_TRAIT3;
			break;
		}
		RefreshAttr(data.Attribute);
		RefreshSkill(data);
	}

	public void RefreshAttr(CharacterAttribute attr)
	{
		if (attr == null)
		{
			return;
		}
		int num = 60;
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			CharacterAttribKey characterAttribKey = (CharacterAttribKey)i;
			switch (characterAttribKey)
			{
			case CharacterAttribKey.HP:
				GLMisc.SetActive(arrObj_mainTip[0], in_enable: true);
				arrLabel_attrKey[0].text = GLMisc.GetAttributeKeyText((int)characterAttribKey);
				arrLabel_attrVal[0].text = GLMisc.GetAttributeValueText((int)characterAttribKey, attr.Get(characterAttribKey));
				continue;
			case CharacterAttribKey.Attack:
				GLMisc.SetActive(arrObj_mainTip[1], in_enable: true);
				arrLabel_attrKey[1].text = GLMisc.GetAttributeKeyText((int)characterAttribKey);
				arrLabel_attrVal[1].text = GLMisc.GetAttributeValueText((int)characterAttribKey, attr.Get(characterAttribKey));
				continue;
			}
			int num3 = attr.Get(characterAttribKey);
			if (num3 > 0 && num2 < GlobalConfig.WEAPON_EXT_ATTR_MAX)
			{
				GLMisc.SetActive(arrObj_mainTip[num2 + GlobalConfig.WEAPON_EXT_ATTR_MAX], in_enable: false);
				arrLabel_attrKey[num2 + GlobalConfig.WEAPON_EXT_ATTR_MAX].text = GLMisc.GetAttributeKeyText((int)characterAttribKey);
				arrLabel_attrVal[num2 + GlobalConfig.WEAPON_EXT_ATTR_MAX].text = GLMisc.GetAttributeValueText((int)characterAttribKey, num3);
				num2++;
			}
		}
		for (int j = num2 + GlobalConfig.WEAPON_EXT_ATTR_MAX; j < GlobalConfig.WEAPON_ATTR_MAX; j++)
		{
			GLMisc.SetActive(arrObj_mainTip[j], in_enable: false);
			arrLabel_attrKey[j].text = string.Empty;
			arrLabel_attrVal[j].text = string.Empty;
		}
	}

	public void RefreshSkill(CompWeaponData weaponData)
	{
		if (weaponData.Valid())
		{
			if (weaponData.Skill == null)
			{
				GLMisc.SetActive(uiObj_skill, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_skill, in_enable: true);
			}
		}
	}
}
