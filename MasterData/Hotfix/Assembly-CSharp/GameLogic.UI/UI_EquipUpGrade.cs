using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_EquipUpGrade : UIBase
{
	private static readonly int ATTR_COUNT = 2;

	private static readonly string TRAIT_BG_PREFIX = "Trait";

	private static readonly string WEAPON_RES_PATH = "Weapon";

	private static readonly string ATTR_TYPE_ICON = "AttrType";

	[Header("升级道具列表")]
	public DList_EquipUpgrade dList_equipUpgrade;

	[Header("突破道具列表")]
	public UICtrl_breakItemList uiCtrl_breakItemList;

	[Header("武器")]
	public UITexture uiTexture_weapon;

	public UITexture uiTexture_weaponBg;

	public UILabel uiLabel_name;

	public UI2DSprite uiSprite_own;

	[Header("突破等级")]
	public UILabel uiLabel_levelCurrentOri;

	public UILabel uiLabel_levelLimitOri;

	public UILabel uiLabel_levelCurrentAft;

	public UILabel uiLabel_levelLimitAft;

	[Header("经验条")]
	public UI2DSprite uiSprite_exp;

	public UI2DSprite uiSprite_expFade;

	public UILabel uiLabel_expCurrent;

	public UILabel uiLabel_expLimit;

	public UILabel uiLabel_levelCurrent;

	public UILabel uiLabel_levelLimit;

	[Header("属性")]
	public UI2DSprite[] arrSprite_attrIcon = new UI2DSprite[ATTR_COUNT];

	public UILabel[] arrLabel_attrKey = new UILabel[ATTR_COUNT];

	public UILabel[] arrLabel_attrValCurrent = new UILabel[ATTR_COUNT];

	public UILabel[] arrLabel_attrValAdd = new UILabel[ATTR_COUNT];

	[Header("升级/突破切页")]
	public GameObject uiObj_pageUpgrade;

	public GameObject uiObj_pageBreak;

	public GameObject uiObj_listUpgradeItem;

	public GameObject uiObj_listBreakItem;

	public GameObject uiObj_btnSelect;

	public GameObject uiObj_btnUpgrade;

	public GameObject uiObj_btnBreak;

	[Header("消耗")]
	public UILabel uiLabel_consum;

	private Ctrl_EquipUpgrade _ctrl_upgrade;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipUpgrade_UpdateBaseData>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipUpgrade_UpdateLevelState>(CallBack_RefreshLevelState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipUpgrade_UpdateExp>(CallBack_RefreshExp);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipUpgrade_UpdateLevelOri>(CallBack_RefreshLevelOri);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipUpgrade_UpdateAttrOri>(CallBack_RefreshAttrCurrent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipUpgrade_UpdateLevelAft>(CallBack_RefreshLevelAft);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipUpgrade_UpdateAttrAft>(CallBack_RefreshAttrAdd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipUpgrade_UpdateConsumData>(CallBack_RefreshConsumeCoin);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipUpgrade_UpdateItemList>(CallBack_RefreshItemList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipUpgrade_UpdateBreakItemList>(CallBack_RefreshBreakItemList);
		_ctrl_upgrade = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_EquipUpgrade>();
		dList_equipUpgrade.InitList();
		dList_equipUpgrade.RefreshList();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_upgrade.RP_GetEquipUpgradeData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipUpgrade_UpdateBaseData>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipUpgrade_UpdateLevelState>(CallBack_RefreshLevelState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipUpgrade_UpdateExp>(CallBack_RefreshExp);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipUpgrade_UpdateLevelOri>(CallBack_RefreshLevelOri);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipUpgrade_UpdateAttrOri>(CallBack_RefreshAttrCurrent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipUpgrade_UpdateLevelAft>(CallBack_RefreshLevelAft);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipUpgrade_UpdateAttrAft>(CallBack_RefreshAttrAdd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipUpgrade_UpdateConsumData>(CallBack_RefreshConsumeCoin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipUpgrade_UpdateItemList>(CallBack_RefreshItemList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipUpgrade_UpdateBreakItemList>(CallBack_RefreshBreakItemList);
	}

	public void CB_QuickSelect()
	{
		_ctrl_upgrade.RP_QuickSelect();
	}

	public void CB_Upgrade()
	{
		_ctrl_upgrade.RP_Upgrade();
	}

	public void CB_Break()
	{
		_ctrl_upgrade.RP_LevelBreak();
	}

	public void CB_ChangeBuddy()
	{
		_ctrl_upgrade.RP_ChangeBuddy();
	}

	private void CallBack_RefreshBaseInfo(CompWeaponData comData)
	{
		if (comData.Valid())
		{
			uiTexture_weapon.mainTexture = GLMisc.LoadUITexture(comData.Item.icon, WEAPON_RES_PATH);
			uiTexture_weaponBg.mainTexture = GLMisc.LoadUITexture(TRAIT_BG_PREFIX + comData.Weapon.charType, WEAPON_RES_PATH);
			uiLabel_name.text = comData.Item.name;
			if (comData.Wear != null)
			{
				uiSprite_own.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Equip.GetSprite(comData.Wear.Avatar.Data.icon);
			}
			else
			{
				uiSprite_own.sprite2D = null;
			}
		}
	}

	private void CallBack_RefreshLevelState(EnumEquipProcess state)
	{
		switch (state)
		{
		case EnumEquipProcess.Spare:
			GLMisc.SetActive(uiObj_pageUpgrade, in_enable: true);
			GLMisc.SetActive(uiObj_pageBreak, in_enable: false);
			GLMisc.SetActive(uiObj_listUpgradeItem, in_enable: true);
			GLMisc.SetActive(uiObj_listBreakItem, in_enable: false);
			GLMisc.SetActive(uiObj_btnSelect, in_enable: true);
			GLMisc.SetActive(uiObj_btnUpgrade, in_enable: true);
			GLMisc.SetActive(uiObj_btnBreak, in_enable: false);
			break;
		case EnumEquipProcess.Limit:
			GLMisc.SetActive(uiObj_pageUpgrade, in_enable: false);
			GLMisc.SetActive(uiObj_pageBreak, in_enable: true);
			GLMisc.SetActive(uiObj_listUpgradeItem, in_enable: false);
			GLMisc.SetActive(uiObj_listBreakItem, in_enable: true);
			GLMisc.SetActive(uiObj_btnSelect, in_enable: false);
			GLMisc.SetActive(uiObj_btnUpgrade, in_enable: false);
			GLMisc.SetActive(uiObj_btnBreak, in_enable: true);
			break;
		default:
			GLMisc.SetActive(uiObj_pageUpgrade, in_enable: true);
			GLMisc.SetActive(uiObj_pageBreak, in_enable: false);
			GLMisc.SetActive(uiObj_listUpgradeItem, in_enable: true);
			GLMisc.SetActive(uiObj_listBreakItem, in_enable: false);
			GLMisc.SetActive(uiObj_btnSelect, in_enable: false);
			GLMisc.SetActive(uiObj_btnUpgrade, in_enable: false);
			GLMisc.SetActive(uiObj_btnBreak, in_enable: false);
			break;
		}
	}

	private void CallBack_RefreshLevelOri(int level, int max)
	{
		uiLabel_levelCurrentOri.text = "Lv." + level + "/";
		uiLabel_levelLimitOri.text = max.ToString();
	}

	private void CallBack_RefreshLevelAft(int level, int max)
	{
		uiLabel_levelCurrentAft.text = "Lv." + level + "/";
		uiLabel_levelLimitAft.text = max.ToString();
	}

	private void CallBack_RefreshExp(int current, int fade, int max, int currentLevel, int newLevel, int maxLevel)
	{
		uiSprite_exp.fillAmount = ((currentLevel == newLevel) ? ((float)current / (float)max) : 0f);
		uiSprite_expFade.fillAmount = ((currentLevel == newLevel) ? ((float)(current + fade) / (float)max) : ((float)fade / (float)max));
		uiLabel_expCurrent.text = ((currentLevel == newLevel) ? (current + fade).ToString() : fade.ToString());
		uiLabel_expLimit.text = "/" + max;
		uiLabel_levelCurrent.text = newLevel.ToString();
		uiLabel_levelLimit.text = "/" + maxLevel;
	}

	private void CallBack_RefreshAttrCurrent(CharacterAttribute attr)
	{
		List<VecInt2> list = attr.ToValue();
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).y != 0)
			{
				if (num >= arrSprite_attrIcon.Length)
				{
					break;
				}
				arrLabel_attrKey[num].text = GLMisc.GetAttributeTitle(list.get_Item(i).x);
				arrLabel_attrValCurrent[num].text = GLMisc.GetAttributeValueText(list.get_Item(i).x, list.get_Item(i).y);
				arrSprite_attrIcon[num].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Attribute.GetSprite(ATTR_TYPE_ICON + list.get_Item(i).x);
				num++;
			}
		}
		if (num < arrLabel_attrKey.Length)
		{
			for (int num2 = arrLabel_attrKey.Length - 1; num2 >= num; num2--)
			{
				arrLabel_attrKey[num2].text = string.Empty;
				arrLabel_attrValCurrent[num2].text = string.Empty;
				arrSprite_attrIcon[num2].sprite2D = null;
			}
		}
	}

	private void CallBack_RefreshAttrAdd(CharacterAttribute attrOri, CharacterAttribute attrAft)
	{
		List<VecInt2> list = attrOri.ToValue();
		List<VecInt2> list2 = attrAft.ToValue();
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).y != 0)
			{
				if (num >= arrSprite_attrIcon.Length)
				{
					break;
				}
				int num2 = list2.get_Item(i).y - list.get_Item(i).y;
				if (num2 == 0)
				{
					arrLabel_attrValAdd[num].text = string.Empty;
				}
				else
				{
					arrLabel_attrValAdd[num].text = "+" + GLMisc.GetAttributeValueText(list.get_Item(i).x, num2);
				}
				num++;
			}
		}
		if (num < arrLabel_attrKey.Length)
		{
			for (int num3 = arrLabel_attrKey.Length - 1; num3 >= num; num3--)
			{
				arrLabel_attrValAdd[num3].text = string.Empty;
			}
		}
	}

	private void CallBack_RefreshConsumeCoin(VectItemInt itemData)
	{
		uiLabel_consum.text = itemData.count.ToString();
	}

	private void CallBack_RefreshItemList()
	{
		dList_equipUpgrade.RefreshList();
	}

	private void CallBack_RefreshBreakItemList(GameData_EquipLevelBreak breakData)
	{
		if (breakData == null)
		{
			return;
		}
		string[] array = breakData.useItem.Split('|');
		if (array == null || array.Length == 0 || string.IsNullOrEmpty(array[0]))
		{
			return;
		}
		List<VectItemIntInt> list = new List<VectItemIntInt>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(';');
			if (array2 == null || array2.Length < 2)
			{
				continue;
			}
			int num = Convert.ToInt32(array2[0]);
			int count = Convert.ToInt32(array2[1]);
			if (num == GlobalConfig.ITEM_CSV_ID_GOLD)
			{
				uiLabel_consum.text = array2[1];
				continue;
			}
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(num);
			if (data != null)
			{
				int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(num);
				list.Add(new VectItemIntInt(data, itemNumber, count));
			}
		}
		uiCtrl_breakItemList.RefreshData(list);
	}
}
