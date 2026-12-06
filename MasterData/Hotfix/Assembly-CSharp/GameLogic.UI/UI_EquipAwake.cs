using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_EquipAwake : UIBase
{
	private static readonly int ATTR_COUNT = 2;

	private static readonly string WEAPON_CARD_PATH = "WeaponCard";

	private static readonly string ATTR_TYPE_ICON = "AttrType";

	[Header("珖影列表")]
	public DList_EquipAwake dList_equipAwake;

	[Header("珖影信息")]
	public UITexture uiTexture_core;

	public UI2DSprite uiSprite_trait;

	public GameObject[] arrObj_stars = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	public UILabel uiLabel_name;

	[Header("觉醒状态")]
	public GameObject uiObj_spare;

	public GameObject uiObj_full;

	public GameObject uiObj_itemList;

	public GameObject uiObj_fullTip;

	[Header("觉醒等级")]
	public UI2DSprite[] arrSprite_awakeOri = new UI2DSprite[GlobalConfig.WEAPON_AWAKE_MAX];

	public UI2DSprite[] arrSprite_awakeAft = new UI2DSprite[GlobalConfig.WEAPON_AWAKE_MAX];

	[Header("觉醒属性")]
	public UI2DSprite[] arrSprite_attrIcon = new UI2DSprite[ATTR_COUNT];

	public UILabel[] arrLabel_attrKey = new UILabel[ATTR_COUNT];

	public UILabel[] arrLabel_attrValCurrent = new UILabel[ATTR_COUNT];

	public UILabel[] arrLabel_attrValAdd = new UILabel[ATTR_COUNT];

	[Header("觉醒技能")]
	public UILabel uiLabel_skill;

	[Header("按钮")]
	public GameObject uiObj_btnSelect;

	public GameObject uiObj_btnAwake;

	private Ctrl_EquipAwake _ctrl_awake;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipAwake_UpdateBaseData>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipAwake_UpdateAwakeOri>(CallBack_RefreshAwakeOri);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipAwake_UpdateAttrOri>(CallBack_RefreshAttrOri);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipAwake_UpdateSkill>(CallBack_RefreshSkill);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipAwake_UpdateAwakeAft>(CallBack_RefreshAwakeAft);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipAwake_UpdateAttrAft>(CallBack_RefreshAttrAft);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipAwake_UpdateItemList>(CallBack_RefreshItemList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipAwake_UpdateAwakeState>(Callback_RefreshAwakeState);
		_ctrl_awake = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_EquipAwake>();
		dList_equipAwake.InitList();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_awake.RP_GetEquipAwakeData();
		dList_equipAwake.RefreshList();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipAwake_UpdateBaseData>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipAwake_UpdateAwakeOri>(CallBack_RefreshAwakeOri);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipAwake_UpdateAttrOri>(CallBack_RefreshAttrOri);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipAwake_UpdateSkill>(CallBack_RefreshSkill);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipAwake_UpdateAwakeAft>(CallBack_RefreshAwakeAft);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipAwake_UpdateAttrAft>(CallBack_RefreshAttrAft);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipAwake_UpdateItemList>(CallBack_RefreshItemList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipAwake_UpdateAwakeState>(Callback_RefreshAwakeState);
	}

	public void CB_QuickSelect()
	{
		_ctrl_awake.RP_QuickSelect();
	}

	public void CB_Awake()
	{
		_ctrl_awake.RP_Awake();
	}

	private void CallBack_RefreshBaseInfo(CompWeaponData data)
	{
		if (data.Valid())
		{
			uiTexture_core.mainTexture = GLMisc.LoadUITexture(data.Item.icon, WEAPON_CARD_PATH);
			uiLabel_name.text = data.Item.name;
			for (int i = 0; i < arrObj_stars.Length; i++)
			{
				GLMisc.SetActive(arrObj_stars[i], i < data.Item.rare);
			}
			uiSprite_trait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Equip.GetSprite(GlobalConfig.CHARACTER_TRAIT + data.Weapon.charType);
			uiSprite_trait.color = ((data.Weapon.charType > 0) ? CommonColor.C_TRAITS[data.Weapon.charType - 1] : CommonColor.C_666666);
		}
	}

	private void CallBack_RefreshAwakeOri(int awake)
	{
		for (int i = 0; i < GlobalConfig.WEAPON_AWAKE_MAX; i++)
		{
			if (i < awake)
			{
				arrSprite_awakeOri[i].color = CommonColor.C_F3CC47;
			}
			else
			{
				arrSprite_awakeOri[i].color = CommonColor.C_151416;
			}
		}
	}

	private void CallBack_RefreshAwakeAft(int awake)
	{
		for (int i = 0; i < GlobalConfig.WEAPON_AWAKE_MAX; i++)
		{
			if (i < awake)
			{
				arrSprite_awakeAft[i].color = CommonColor.C_F3CC47;
			}
			else
			{
				arrSprite_awakeAft[i].color = CommonColor.C_151416;
			}
		}
	}

	private void CallBack_RefreshAttrOri(CharacterAttribute attr)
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

	private void CallBack_RefreshAttrAft(CharacterAttribute attrOri, CharacterAttribute attrAft)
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

	private void CallBack_RefreshSkill(CompWeaponData data)
	{
		if (data.Valid())
		{
			uiLabel_skill.text = "[151416]" + ((data.WeaponAwake != null) ? data.WeaponAwake.effectDesc : "") + "[-]";
		}
	}

	private void CallBack_RefreshItemList()
	{
		dList_equipAwake.RefreshList();
	}

	private void Callback_RefreshAwakeState(EnumEquipProcess state)
	{
		GLMisc.SetActive(uiObj_spare, state != EnumEquipProcess.Peak);
		GLMisc.SetActive(uiObj_full, state == EnumEquipProcess.Peak);
		GLMisc.SetActive(uiObj_itemList, state != EnumEquipProcess.Peak);
		GLMisc.SetActive(uiObj_fullTip, state == EnumEquipProcess.Peak);
		GLMisc.SetActive(uiObj_btnSelect, state != EnumEquipProcess.Peak);
		GLMisc.SetActive(uiObj_btnAwake, state != EnumEquipProcess.Peak);
	}
}
