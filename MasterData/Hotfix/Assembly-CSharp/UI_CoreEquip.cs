using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_CoreEquip : UIBase
{
	[Header("珖影信息")]
	public UITexture texture_core;

	public UI2DSprite sprite_rarity;

	public Transform[] trans_starList = new Transform[5];

	public UIGrid grid_star;

	public UILabel label_name;

	public UI2DSprite sprite_attackType;

	public UILabel label_attackType;

	public UILabel label_level;

	public UILabel label_awaken;

	public Transform trans_lock;

	public Transform trans_unlock;

	public UILabel label_attrHp;

	public UILabel label_attrAttack;

	public UILabel label_attrDefence;

	public UI2DSprite sprite_different;

	public UI2DSprite sprite_active;

	public UILabel label_activeDesc;

	public UILabel label_skillDesc;

	[Header("珖影列表")]
	public NewCommonLoopScrollList loopScrollList;

	private List<CompWeaponData> _showCompDataList = new List<CompWeaponData>();

	[Header("按钮")]
	public UILabel label_replace;

	[Header("排序")]
	public UIInst_Sort uIInst_Sort;

	private UIComponent_CoreEquip _currSelect;

	private Ctrl_CoreEquip _ctrl_coreEquip;

	public override void Init()
	{
		base.Init();
		loopScrollList.refreshFunc = RefreshCoreItem;
		_ctrl_coreEquip = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CoreEquip>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipCore_WearEquip>(CallBack_WearEquip);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipCore_UpdateCoreList>(CallBack_RefreshCoreList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipCore_UpdateCoreInfo>(CallBack_UpdateCoreInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipCore_UpdateCoreSorter>(CallBack_RefreshCoreSorter);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipCore_LockChange>(CallBack_CoreLock);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipCore_WearEquip>(CallBack_WearEquip);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipCore_UpdateCoreList>(CallBack_RefreshCoreList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipCore_UpdateCoreInfo>(CallBack_UpdateCoreInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipCore_UpdateCoreSorter>(CallBack_RefreshCoreSorter);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipCore_LockChange>(CallBack_CoreLock);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CoreText27", PrefabName);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_coreEquip.RP_RequestData();
	}

	private void CallBack_RefreshCoreSorter(List<SortType> listSort, List<string> listText, SortOrder order, int index)
	{
		uIInst_Sort.Init(listSort, listText, CallBack_SelectSortType, order, index);
	}

	public void CallBack_RefreshCoreList(List<CompWeaponData> coreDataList)
	{
		_showCompDataList.Clear();
		for (int i = 0; i < coreDataList.Count; i++)
		{
			_showCompDataList.Add(coreDataList.get_Item(i));
		}
		CheckCoreListNeedEmpty();
		loopScrollList.RefreshList(coreDataList.Count);
	}

	public void CallBack_WearEquip(CompWeaponData coreData, Buddy buddy)
	{
		SetBtnReplaceText(coreData, buddy);
	}

	public void CallBack_UpdateCoreInfo(CompWeaponData coreData, Buddy buddy)
	{
		RefreshTopCoreInfo(coreData, buddy);
	}

	public void RefreshTopCoreInfo(CompWeaponData coreData, Buddy buddy)
	{
		if (coreData.Valid() && buddy != null)
		{
			GLMisc.SetText(label_name, coreData.Item.name);
			GLMisc.SetTexture_Core(texture_core, coreData.Item.icon);
			_ = coreData.Proto.level;
			int level_break = coreData.Proto.level_break;
			int equipLvEdge = DataMisc.GetEquipLvEdge(coreData.Item.ID, level_break);
			GLMisc.SetText(label_level, coreData.Proto.level + "/" + equipLvEdge);
			int awake = coreData.Proto.awake;
			GLMisc.SetText(label_awaken, (awake + 1).ToString());
			int rare = coreData.Item.rare;
			GLMisc.SetColor(sprite_rarity, CommonColor.GetRarity(rare));
			for (int i = 0; i < trans_starList.Length; i++)
			{
				GLMisc.SetActive(trans_starList[i], rare > i);
			}
			grid_star.Reposition();
			RefreshCoreLock(coreData.Proto.locked == 1);
			int charType = coreData.Weapon.charType;
			GLMisc.SetUI2DSprite_CoreTrait(sprite_attackType, charType);
			GLMisc.SetText(label_attackType, GLMisc.GetCareerName(charType));
			string text = GLMisc.StringText("UI_CoreText17", GLMisc.StringText("UI_TraitDesc" + charType));
			if (buddy.Trait == charType)
			{
				GLMisc.SetActive(sprite_active, in_enable: true);
				GLMisc.SetActive(sprite_different, in_enable: false);
				GLMisc.SetUI2DSprite_CoreTrait(sprite_active, charType, isGreen: true);
			}
			else
			{
				GLMisc.SetActive(sprite_active, in_enable: false);
				GLMisc.SetActive(sprite_different, in_enable: true);
				text = CommonColor.WRed(text);
			}
			GLMisc.SetText(label_activeDesc, text);
			GLMisc.SetText(label_skillDesc, (coreData.WeaponAwake != null) ? coreData.WeaponAwake.effectDesc : "");
			GLMisc.SetText(label_attrHp, coreData.Attribute.GetValue(CharacterAttribKey.HP).ToString());
			GLMisc.SetText(label_attrAttack, coreData.Attribute.GetValue(CharacterAttribKey.Attack).ToString());
			GLMisc.SetText(label_attrDefence, coreData.Attribute.GetValue(CharacterAttribKey.Defence).ToString());
			SetBtnReplaceText(coreData, buddy);
		}
	}

	public void SetBtnReplaceText(CompWeaponData coreData, Buddy buddy)
	{
		if (buddy != null && coreData.Valid())
		{
			long num = buddy.EquipWear[EnumEquipSlot.Core];
			if (num == 0L)
			{
				GLMisc.SetText(label_replace, GLMisc.StringText("UI_Wear"));
			}
			else if (num == coreData.Proto.itemId)
			{
				GLMisc.SetText(label_replace, GLMisc.StringText("UI_TakeOff"));
			}
			else
			{
				GLMisc.SetText(label_replace, GLMisc.StringText("UI_Replace"));
			}
		}
	}

	public void RefreshCoreLock(bool isLock)
	{
		GLMisc.SetActive(trans_lock, isLock);
		GLMisc.SetActive(trans_unlock, !isLock);
	}

	public void RefreshCoreItem(int dataIndex, Transform trans)
	{
		trans.name = "CoreItem" + dataIndex;
		UIComponent_CoreEquip comp = trans.GetComponent<UIComponent_CoreEquip>();
		CompWeaponData data = _showCompDataList.get_Item(dataIndex);
		if (!data.Valid())
		{
			comp.ShowEmpty(isShow: true);
			return;
		}
		Buddy currBuddy = _ctrl_coreEquip.GetCurrBuddy();
		CompWeaponData currSelectCore = _ctrl_coreEquip.GetCurrSelectCore();
		_ = currBuddy.EquipWear[EnumEquipSlot.Core];
		_ = data.Proto.itemId;
		bool flag = data.Equals(currSelectCore);
		if (flag)
		{
			_currSelect = comp;
		}
		comp.ShowEmpty(isShow: false);
		comp.RefreshItem(data, currBuddy, (GameObject obj) =>
		{
			_currSelect?.RefreshSelect(isSelect: false);
			_currSelect = comp;
			_currSelect?.RefreshSelect(isSelect: true);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_SelectCore>()?.Invoke(data);
		});
		comp.RefreshSelect(flag);
	}

	public void CallBack_SelectSortType(SortType type, SortOrder order)
	{
		_ctrl_coreEquip.RP_SetOrder(type, order);
	}

	public void CB_ClickBtnUpgrade()
	{
		_ctrl_coreEquip.RP_CoreUpgrade();
	}

	public void CB_ClickBtnReplace()
	{
		_ctrl_coreEquip.RP_CoreReplace(CB_BottomBack);
	}

	public void CallBack_ClickFilterBtn()
	{
		_ctrl_coreEquip.RP_OpenFilter();
	}

	public void CallBack_ClickViewBtn()
	{
		CompWeaponData currSelectCore = _ctrl_coreEquip.GetCurrSelectCore();
		if (currSelectCore.Valid())
		{
			CommonUI.OpenCoreView(currSelectCore.Item);
		}
	}

	public void CallBack_ClickLockBtn()
	{
		_ctrl_coreEquip.RP_CoreLock();
	}

	public void CallBack_CoreLock(ProtoData_Item protoData)
	{
		RefreshCoreLock(protoData.locked == 1);
		_currSelect.RefreshLock(protoData);
	}

	private void CheckCoreListNeedEmpty()
	{
		if (_showCompDataList.Count < 15)
		{
			int num = 15 - _showCompDataList.Count;
			for (int i = 0; i < num; i++)
			{
				_showCompDataList.Add(new CompWeaponData(null));
			}
		}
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
