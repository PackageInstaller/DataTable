using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIPage_EquipCore : UIPageBase
{
	private static readonly int EQUIP_ATTR_COUNT = 3;

	public SimpleModelEquip uiScript_simpleModel;

	public Transform uiTrans_model;

	public GameObject uiObj_core;

	public GameObject uiObj_noCore;

	public GameObject uiObj_btnUpgrade;

	public GameObject uiObj_btnOverstep;

	public GameObject[] arrObj_star = new GameObject[6];

	public UI2DSprite uiSprite_rarity;

	public UI2DSprite uiSprite_awake;

	public UI2DSprite uiSprite_class;

	public UILabel uiLabel_name;

	public UILabel uiLabel_power;

	public GameObject[] arrObj_attr = new GameObject[EQUIP_ATTR_COUNT];

	public UILabel[] arrLabel_attrText = new UILabel[EQUIP_ATTR_COUNT];

	public UILabel[] arrLabel_attr = new UILabel[EQUIP_ATTR_COUNT];

	public GameObject uiObj_skill;

	public GameObject uiObj_noSkill;

	public UI2DSprite uiSprite_skill;

	public UILabel uiLabel_skillName;

	public UILabel uiLabel_skillLevel;

	public GameObject uiObj_owner;

	public UI2DSprite uiSprite_ownerPortrait;

	public UILabel uiLabel_owner;

	public GameObject uiObj_levelText;

	public GameObject uiObj_expSign;

	public UI2DSprite uiSprite_exp;

	public GameObject uiObj_expMax;

	public UILabel uiLabel_exp;

	public GameObject uiObj_lock;

	public GameObject uiObj_unLock;

	public UILabel uiLabel_intensifyMode;

	public override byte UniqueID => 2;

	public override string PageLabel => Localization.Get("CS_AutoExportText117");

	public override void CutIn()
	{
		base.CutIn();
		uiScript_simpleModel.ShowModel(isShow: true);
		uiScript_simpleModel.Activate();
	}

	public override void CutOut()
	{
		base.CutOut();
		uiScript_simpleModel.ShowModel(isShow: false);
	}

	public override void Init()
	{
		base.Init();
		uiScript_simpleModel.ShowModel(isShow: false);
	}

	public void CB_Wear()
	{
	}

	public void CB_SetLock()
	{
	}

	public void CB_Awake()
	{
	}

	public void CB_Intensify()
	{
	}

	public void RefreshWear(bool isWear)
	{
		GLMisc.SetActive(uiObj_core, isWear);
		GLMisc.SetActive(uiObj_noCore, !isWear);
	}

	public void RefreshBaseInfo(GameData_Equip equipData, GameData_Item itemData)
	{
		if (equipData != null)
		{
			uiSprite_class.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(GlobalConfig.CLASS_TYPE + equipData.charType);
		}
		else
		{
			uiSprite_class.sprite2D = null;
		}
		if (itemData != null)
		{
			uiLabel_name.text = itemData.name;
		}
		else
		{
			uiLabel_name.text = string.Empty;
		}
	}

	public void RefreshAwake(int awake)
	{
		uiSprite_awake.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Equip.GetSprite(GlobalConfig.EQUIP_AWAKE + awake);
	}

	public void RefreshRarity(int star)
	{
		uiSprite_rarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Equip.GetSprite(GlobalConfig.EQUIP_RARITY + star);
		for (int i = 0; i < arrObj_star.Length; i++)
		{
			GLMisc.SetActive(arrObj_star[i], i < star);
		}
	}

	public void RefreshPower(CharacterAttribute attr)
	{
		uiLabel_power.text = attr.ToPower(0).ToString();
		List<VecStr2> list = attr.ToString();
		for (int i = 0; i < EQUIP_ATTR_COUNT; i++)
		{
			if (i < list.Count)
			{
				GLMisc.SetActive(arrObj_attr[i], in_enable: true);
				arrLabel_attrText[i].text = list.get_Item(i).x;
				arrLabel_attr[i].text = list.get_Item(i).y;
			}
			else
			{
				GLMisc.SetActive(arrObj_attr[i], in_enable: false);
			}
		}
	}

	public void RefreshSkill(Skill skill)
	{
		if (skill != null)
		{
			GLMisc.SetActive(uiObj_skill, in_enable: true);
			GLMisc.SetActive(uiObj_noSkill, in_enable: false);
			uiSprite_skill.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Skill.GetSprite(skill.Data.icon);
			uiLabel_skillName.text = skill.Data.name;
			uiLabel_skillLevel.text = "LV." + skill.RawLevel;
		}
		else
		{
			GLMisc.SetActive(uiObj_skill, in_enable: false);
			GLMisc.SetActive(uiObj_noSkill, in_enable: true);
		}
	}

	public void RefreshOwner(Character owner)
	{
		if (owner != null)
		{
			GLMisc.SetActive(uiObj_owner, in_enable: true);
			uiSprite_ownerPortrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(owner.Avatar.Data.icon);
			uiLabel_owner.text = owner.name + Localization.Get("CS_AutoExportText118");
		}
		else
		{
			GLMisc.SetActive(uiObj_owner, in_enable: false);
		}
	}

	public void RefreshLockState(bool isLock)
	{
		GLMisc.SetActive(uiObj_lock, isLock);
		GLMisc.SetActive(uiObj_unLock, !isLock);
	}

	public void RefreshExp(ProtoData_Item protoData, GameData_EquipLevel levelData, GameData_EquipLevelBreak levelBreakData)
	{
		if (protoData == null || levelData == null || levelBreakData == null)
		{
			GLMisc.SetActive(uiObj_levelText, in_enable: false);
			GLMisc.SetActive(uiObj_expSign, in_enable: false);
			uiSprite_exp.fillAmount = 0f;
			return;
		}
		GLMisc.SetActive(uiObj_levelText, in_enable: true);
		if (protoData.level < levelBreakData.levelLimit)
		{
			GLMisc.SetActive(uiObj_expSign, in_enable: true);
			GLMisc.SetActive(uiObj_expMax, in_enable: false);
			uiSprite_exp.fillAmount = (float)protoData.curexp / (float)levelData.needExp;
		}
		else
		{
			GLMisc.SetActive(uiObj_expSign, in_enable: false);
			GLMisc.SetActive(uiObj_expMax, in_enable: true);
			uiSprite_exp.fillAmount = 1f;
		}
		uiLabel_exp.text = protoData.level + "/" + levelBreakData.levelLimit;
	}

	public void RefreshCoreModel(int modelId)
	{
		uiScript_simpleModel.SetEquip(modelId);
		uiScript_simpleModel.SetTransform(uiTrans_model);
	}

	public void RefreshPromoteButton(EnumEquipProcess process)
	{
		switch (process)
		{
		case EnumEquipProcess.Null:
		case EnumEquipProcess.Peak:
			GLMisc.SetActive(uiObj_btnUpgrade, in_enable: true);
			GLMisc.SetButtonEnable(uiObj_btnUpgrade, in_enable: false);
			GLMisc.SetActive(uiObj_btnOverstep, in_enable: false);
			break;
		case EnumEquipProcess.Spare:
			GLMisc.SetActive(uiObj_btnUpgrade, in_enable: true);
			GLMisc.SetButtonEnable(uiObj_btnUpgrade, in_enable: true);
			GLMisc.SetActive(uiObj_btnOverstep, in_enable: false);
			break;
		case EnumEquipProcess.Limit:
			GLMisc.SetActive(uiObj_btnUpgrade, in_enable: false);
			GLMisc.SetButtonEnable(uiObj_btnUpgrade, in_enable: true);
			GLMisc.SetActive(uiObj_btnOverstep, in_enable: true);
			break;
		}
	}
}
