using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_WeaponWear : MonoBehaviour
{
	[Header("穿戴界面")]
	public GameObject uiObj_wear;

	public GameObject uiObj_unwear;

	[Header("珖影等级")]
	public UILabel uiLabel_level;

	[Header("武器详情")]
	public UIComponent_weaponCard uiCom_card;

	[Header("武器战力")]
	public UILabel uiLabel_power;

	[Header("武器名称")]
	public UILabel uiLabel_name;

	[Header("武器属性")]
	public UILabel[] arrLabel_attrKey = new UILabel[GlobalConfig.WEAPON_ATTR_MAX];

	public UILabel[] arrLabel_attrVal = new UILabel[GlobalConfig.WEAPON_ATTR_MAX];

	[Header("技能")]
	public GameObject uiObj_skill;

	public UILabel uiLabel_skillName;

	public UILabel uiLabel_skillLevel;

	public UILabel uiLabel_skillState;

	[Header("状态")]
	public UILabel uiLabel_status;

	public UILabel uiLabel_tip;

	public UI2DSprite uiSprite_statusBg;

	private CompWeaponData _compWeaponData;

	public void RefreshWeapon(CompWeaponData comWeapon, Character current)
	{
		if (comWeapon.Valid() && comWeapon.WeaponLevel != null)
		{
			_compWeaponData = comWeapon;
			GLMisc.SetActive(uiObj_wear, in_enable: true);
			GLMisc.SetActive(uiObj_unwear, in_enable: false);
			uiLabel_level.text = comWeapon.WeaponLevel.level.ToString();
			if (comWeapon.Wear != null)
			{
				if (comWeapon.Wear != current)
				{
					uiLabel_status.text = Localization.Get("UI_OtherWear");
					uiSprite_statusBg.color = CommonColor.C_151416;
				}
				else
				{
					uiLabel_status.text = Localization.Get("UI_Wearing");
					uiSprite_statusBg.color = CommonColor.C_76C477;
				}
			}
			else
			{
				uiLabel_status.text = Localization.Get("UI_Wearable");
				uiSprite_statusBg.color = CommonColor.C_151416;
			}
			uiCom_card.RefreshData(comWeapon);
			uiLabel_name.text = comWeapon.Item.name;
		}
		else
		{
			GLMisc.SetActive(uiObj_wear, in_enable: false);
			GLMisc.SetActive(uiObj_unwear, in_enable: true);
			uiLabel_status.text = Localization.Get("UI_UnWear");
			uiSprite_statusBg.color = CommonColor.C_959595;
		}
	}

	public void RefreshPower(int power)
	{
		uiLabel_power.text = power.ToString();
	}

	public void CB_ClickDetail()
	{
		EquipWearModel model = Singleton<DataModelManager>.Get().GetModel<EquipWearModel>();
		model.SelectEquip = _compWeaponData.Proto;
		if (model.SelectEquip != null)
		{
			Singleton<DataModelManager>.Get().GetModel<WeaponModel>().referModel = ReferModel.Wear;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipDetail });
		}
	}

	public void RefreshAttr(CharacterAttribute attrCurrent, CharacterAttribute attrCompare)
	{
		if (attrCurrent == null)
		{
			return;
		}
		int num = 60;
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			CharacterAttribKey characterAttribKey = (CharacterAttribKey)i;
			int num3 = attrCurrent.Get(characterAttribKey);
			switch (characterAttribKey)
			{
			case CharacterAttribKey.HP:
				arrLabel_attrKey[0].text = GLMisc.GetAttributeKeyText((int)characterAttribKey);
				arrLabel_attrVal[0].text = GLMisc.GetAttributeValueText((int)characterAttribKey, num3);
				if (attrCompare != null)
				{
					int num5 = attrCompare.Get(characterAttribKey);
					if (num3 < num5)
					{
						arrLabel_attrVal[0].color = CommonColor.C_FF0000;
					}
					else if (num3 == num5)
					{
						arrLabel_attrVal[0].color = CommonColor.C_FFFFFF;
					}
					else
					{
						arrLabel_attrVal[0].color = CommonColor.C_76C477;
					}
				}
				else
				{
					arrLabel_attrVal[0].color = CommonColor.C_76C477;
				}
				continue;
			case CharacterAttribKey.Attack:
				arrLabel_attrKey[1].text = GLMisc.GetAttributeKeyText((int)characterAttribKey);
				arrLabel_attrVal[1].text = GLMisc.GetAttributeValueText((int)characterAttribKey, num3);
				if (attrCompare != null)
				{
					int num4 = attrCompare.Get(characterAttribKey);
					if (num3 < num4)
					{
						arrLabel_attrVal[1].color = CommonColor.C_FF0000;
					}
					else if (num3 == num4)
					{
						arrLabel_attrVal[1].color = CommonColor.C_FFFFFF;
					}
					else
					{
						arrLabel_attrVal[1].color = CommonColor.C_76C477;
					}
				}
				else
				{
					arrLabel_attrVal[1].color = CommonColor.C_76C477;
				}
				continue;
			}
			if (num3 <= 0 || num2 >= GlobalConfig.WEAPON_EXT_ATTR_MAX)
			{
				continue;
			}
			int num6 = num2 + GlobalConfig.WEAPON_EXT_ATTR_MAX;
			arrLabel_attrKey[num6].text = GLMisc.GetAttributeKeyText((int)characterAttribKey);
			arrLabel_attrVal[num6].text = GLMisc.GetAttributeValueText((int)characterAttribKey, num3);
			if (attrCompare != null)
			{
				int num7 = attrCompare.Get(characterAttribKey);
				if (num3 < num7)
				{
					arrLabel_attrVal[num6].color = CommonColor.C_FF0000;
				}
				else if (num3 == num7)
				{
					arrLabel_attrVal[num6].color = CommonColor.C_FFFFFF;
				}
				else
				{
					arrLabel_attrVal[num6].color = CommonColor.C_76C477;
				}
			}
			else
			{
				arrLabel_attrVal[num6].color = CommonColor.C_76C477;
			}
			num2++;
		}
		for (int j = num2 + GlobalConfig.WEAPON_EXT_ATTR_MAX; j < GlobalConfig.WEAPON_ATTR_MAX; j++)
		{
			arrLabel_attrKey[j].text = string.Empty;
			arrLabel_attrVal[j].text = string.Empty;
		}
	}

	public void RefreshSkill(CompWeaponData weaponData, bool isWear, Buddy currentBuddy)
	{
		if (!weaponData.Valid())
		{
			return;
		}
		if (weaponData.Skill == null)
		{
			GLMisc.SetActive(uiObj_skill, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_skill, in_enable: true);
		if (weaponData.Wear != null)
		{
			int attackType = currentBuddy.BindChar.Data.attackType;
			if (isWear)
			{
				showSkillLevel(show: true);
				if (weaponData.Weapon.charType == attackType)
				{
					uiLabel_skillName.color = CommonColor.C_151416;
					uiLabel_skillLevel.color = CommonColor.C_151416;
				}
				else
				{
					uiLabel_skillName.color = CommonColor.C_959595;
					uiLabel_skillLevel.color = CommonColor.C_959595;
				}
			}
			else if (weaponData.Weapon.charType == attackType)
			{
				uiLabel_skillName.color = CommonColor.C_76C477;
				showSkillLevel(show: false);
			}
			else
			{
				showSkillLevel(show: true);
				uiLabel_skillName.color = CommonColor.C_151416;
				uiLabel_skillLevel.color = CommonColor.C_151416;
			}
		}
		else
		{
			int attackType2 = currentBuddy.BindChar.Data.attackType;
			if (weaponData.Weapon.charType == attackType2)
			{
				uiLabel_skillName.color = CommonColor.C_76C477;
				showSkillLevel(show: false);
			}
			else
			{
				showSkillLevel(show: true);
				uiLabel_skillName.color = CommonColor.C_959595;
				uiLabel_skillLevel.color = CommonColor.C_959595;
			}
		}
	}

	private void showSkillLevel(bool show)
	{
		if (show)
		{
			GLMisc.SetActive(uiLabel_skillLevel, in_enable: true);
			GLMisc.SetActive(uiLabel_tip, in_enable: true);
			GLMisc.SetActive(uiLabel_skillState, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiLabel_skillState, in_enable: true);
			GLMisc.SetActive(uiLabel_skillLevel, in_enable: false);
			GLMisc.SetActive(uiLabel_tip, in_enable: false);
		}
	}
}
