using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UI_EquipWear : UIBase
{
	private static readonly int ATTR_COUNT = 2;

	private static readonly string WEAPON_CARD_PATH = "WeaponCard";

	private static readonly string ATTR_TYPE_ICON = "AttrType";

	public GameObject uiObj_core;

	public GameObject uiObj_none;

	public UITexture uiTexture_core;

	public UI2DSprite uiSprite_trait;

	public GameObject[] arrObj_stars = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	public UI2DSprite[] arrSprite_awake = new UI2DSprite[GlobalConfig.WEAPON_AWAKE_MAX];

	public UILabel uiLabel_name;

	public UI2DSprite uiSprite_recommand;

	public UI2DSprite uiSprite_current;

	public GameObject[] arrObj_attrs = new GameObject[ATTR_COUNT];

	public UI2DSprite[] arrSprite_attrType = new UI2DSprite[ATTR_COUNT];

	public UILabel[] arrLabel_attrKey = new UILabel[ATTR_COUNT];

	public UILabel[] arrLabel_attrVal = new UILabel[ATTR_COUNT];

	public UILabel uiLabel_skill;

	public GameObject uiObj_lock;

	public GameObject uiObj_unlock;

	public UILabel uiLabel_operate;

	public DList_EquipWear dList_equipWear;

	public UIPop_ItemSorter uiPop_sorter;

	private Ctrl_EquipWear _ctrl_wear;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipWear_IsEmpty>(CallBack_RefreshWearState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipWear_UpdateCharacter>(CallBack_RefreshCurrentWear);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipWear_UpdateBaseData>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipWear_UpdateAttrChange>(CallBack_RefreshAttrChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipWear_UpdateSkillData>(CallBack_RefreshSkill);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipWear_UpdateEquipList>(CallBack_RefreshEquipList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Sorter_RefreshText>(CallBack_RefreshSortText);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipWear_Replace>(Callback_Replace);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipWear_UpdateLock>(CallBack_RefreshLockState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipWear_UpdateOperate>(CallBack_RefreshOperate);
		_ctrl_wear = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_EquipWear>();
		uiPop_sorter.InitData(new List<SortType>
		{
			SortType.Level,
			SortType.Star,
			SortType.Power,
			SortType.Awake
		}, (List<SortType> type, SortOrder order) =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_ItemSorterClick>()?.Invoke(type, order);
		});
		dList_equipWear.InitList();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_wear.RP_InitBuddy();
		_ctrl_wear.RP_GetSelectData();
		dList_equipWear.RefreshList(-1L);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipWear_IsEmpty>(CallBack_RefreshWearState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipWear_UpdateCharacter>(CallBack_RefreshCurrentWear);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipWear_UpdateBaseData>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipWear_UpdateAttrChange>(CallBack_RefreshAttrChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipWear_UpdateSkillData>(CallBack_RefreshSkill);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipWear_UpdateEquipList>(CallBack_RefreshEquipList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Sorter_RefreshText>(CallBack_RefreshSortText);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipWear_Replace>(Callback_Replace);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipWear_UpdateLock>(CallBack_RefreshLockState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipWear_UpdateOperate>(CallBack_RefreshOperate);
	}

	public void CB_Replace()
	{
		_ctrl_wear.RP_Replace();
	}

	public void CB_Detail()
	{
		_ctrl_wear.RP_GotoDetail();
	}

	public void CB_GotoAwake()
	{
		_ctrl_wear.RP_GotoAwake();
	}

	public void CB_SetLock()
	{
		_ctrl_wear.RP_SetLock();
	}

	public void CB_ChangeBuddy()
	{
		_ctrl_wear.RP_ChangeBuddy();
	}

	public void CB_Filter()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CommonFilter });
		Singleton<SignalManager>.Get().Find<Signal_UI__CommonFilterActionRegist>()(_ctrl_wear.CallBack_FilterAction, _ctrl_wear.CallBack_ResetAction, _ctrl_wear.CallBack_SetHidden);
		_ctrl_wear.RP_InitCommonFilter();
	}

	private void Callback_Replace()
	{
		_ctrl_wear.RP_Replace();
	}

	private void CallBack_RefreshSortText(SortType sortType, SortOrder sortOrder)
	{
		uiPop_sorter.RP_RefreshSort(sortType, sortOrder);
	}

	private void CallBack_RefreshWearState(bool none)
	{
	}

	private void CallBack_RefreshBaseInfo(CompWeaponData data)
	{
		if (data.Valid())
		{
			RefreshBaseInfo(data);
			RefreshRarity(data);
			RefreshAwake(data);
			RefreshTrait(data);
			RefreshRecommand(data);
			RefreshLock(data.Proto);
			if (data.Attribute != null)
			{
				RefreshAttribute(data);
			}
		}
	}

	private void CallBack_RefreshCurrentWear(Character character)
	{
		if (!(character == null))
		{
			uiSprite_current.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Equip.GetSprite(character.Avatar.Data.icon);
		}
	}

	private void CallBack_RefreshAttrChange(CharacterAttribute ori, CharacterAttribute aft)
	{
	}

	private void CallBack_RefreshSkill(CompWeaponData data, Buddy currentBuddy)
	{
		if (data.Valid())
		{
			uiLabel_skill.text = "[151416]" + ((data.WeaponAwake != null) ? data.WeaponAwake.effectDesc : "") + "[-]";
		}
	}

	private void CallBack_RefreshEquipList(long currentEquip = -1L)
	{
		dList_equipWear.RefreshList(currentEquip);
	}

	private void CallBack_RefreshLockState(ProtoData_Item protoData)
	{
		if (protoData != null)
		{
			RefreshLock(protoData);
			dList_equipWear.SetLockState(protoData.itemId);
		}
	}

	private void CallBack_RefreshOperate(long current, long select)
	{
		if (current == 0L)
		{
			uiLabel_operate.text = Localization.Get("UI_Wear");
		}
		else if (current == select)
		{
			uiLabel_operate.text = Localization.Get("UI_TakeOff");
		}
		else
		{
			uiLabel_operate.text = Localization.Get("UI_Replace");
		}
	}

	private void RefreshBaseInfo(CompWeaponData data)
	{
		uiTexture_core.mainTexture = GLMisc.LoadUITexture(data.Item.icon, WEAPON_CARD_PATH);
		uiLabel_name.text = data.Item.name;
	}

	private void RefreshRarity(CompWeaponData data)
	{
		for (int i = 0; i < arrObj_stars.Length; i++)
		{
			GLMisc.SetActive(arrObj_stars[i], i < data.Item.rare);
		}
	}

	private void RefreshAwake(CompWeaponData data)
	{
		for (int i = 0; i < GlobalConfig.WEAPON_AWAKE_MAX; i++)
		{
			if (i < data.Proto.awake)
			{
				arrSprite_awake[i].color = CommonColor.C_F3CC47;
			}
			else
			{
				arrSprite_awake[i].color = CommonColor.C_151416;
			}
		}
	}

	private void RefreshTrait(CompWeaponData data)
	{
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
	}

	private void RefreshAttribute(CompWeaponData data)
	{
		List<VecInt2> list = data.Attribute.ToValue();
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).y != 0)
			{
				if (num >= arrSprite_attrType.Length)
				{
					break;
				}
				GLMisc.SetActive(arrObj_attrs[num], in_enable: true);
				arrLabel_attrKey[num].text = GLMisc.GetAttributeTitle(list.get_Item(i).x);
				arrLabel_attrVal[num].text = GLMisc.GetAttributeValueText(list.get_Item(i).x, list.get_Item(i).y);
				arrSprite_attrType[num].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Attribute.GetSprite(ATTR_TYPE_ICON + list.get_Item(i).x);
				num++;
			}
		}
		if (num < arrLabel_attrKey.Length)
		{
			for (int num2 = arrLabel_attrKey.Length - 1; num2 >= num; num2--)
			{
				GLMisc.SetActive(arrObj_attrs[num2], in_enable: false);
				arrLabel_attrKey[num2].text = string.Empty;
				arrLabel_attrVal[num2].text = string.Empty;
				arrSprite_attrType[num2].sprite2D = null;
			}
		}
	}

	private void RefreshRecommand(CompWeaponData data)
	{
		GameData_Character data2 = Singleton<DataHub>.Get().GetData<GameData_Character>(data.Weapon.recommand);
		if (data2 != null)
		{
			uiSprite_recommand.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Equip.GetSprite(data2.icon);
		}
	}

	private void RefreshLock(ProtoData_Item data)
	{
		GLMisc.SetActive(uiObj_lock, data.locked == 0);
		GLMisc.SetActive(uiObj_unlock, data.locked == 1);
	}
}
