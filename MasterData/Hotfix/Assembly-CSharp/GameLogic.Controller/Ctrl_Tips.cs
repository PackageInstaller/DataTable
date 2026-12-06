using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_Tips : UIController<EmptyModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TipSkill_SelectWeaponType>(CallBack_ClickWeaponTypeList);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TipSkill_SelectWeaponType>(CallBack_ClickWeaponTypeList);
	}

	public void RP_CloseTipSkill()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_TipSkill });
	}

	public void RP_CloseTipUniSkill()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_TipUniSkill });
	}

	public void RP_CloseTipWeaponType()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_TipWeaponType });
	}

	public void RP_CloseTipUpgradeResult()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_TipUpgradeResult });
	}

	public void RP_GetSuitUpgradeResult()
	{
		FlushData_RefreshSuitUpgradeResult();
	}

	public void RP_GetSuitMergeResult()
	{
		List<VecInt2> suitMergeOld = Singleton<TipsManager>.Get().SuitMergeOld;
		List<VecInt2> suitMergeNew = Singleton<TipsManager>.Get().SuitMergeNew;
		Singleton<SignalManager>.Get().Find<Signal_Flush_TipMergeResult_RefreshExtraAttr>()?.Invoke(suitMergeOld, suitMergeNew);
	}

	public void RP_GetSkillData()
	{
		FlushData_RefreshSkill();
	}

	public void RP_GetUniSkillData()
	{
		FlushData_RefreshUniSkill();
	}

	public void RP_GetSuitInfo()
	{
		FlushData_RefreshSuitInfo();
	}

	public void RP_GetSuitSelect()
	{
		FlushData_RefreshSuitSelect();
	}

	public void RP_CheckCurrentDetail()
	{
		SuitUpgradeModel model = Singleton<DataModelManager>.Get().GetModel<SuitUpgradeModel>();
		CompSuitData currentSuitData = Singleton<TipsManager>.Get().GetCurrentSuitData();
		long itemId = (currentSuitData.Valid() ? currentSuitData.Proto.itemId : 0);
		model.UpdateCurrentSuit(itemId);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitDetail });
	}

	public void RP_CheckSelectDetail()
	{
		SuitUpgradeModel model = Singleton<DataModelManager>.Get().GetModel<SuitUpgradeModel>();
		CompSuitData selectSuitData = Singleton<TipsManager>.Get().GetSelectSuitData();
		long itemId = (selectSuitData.Valid() ? selectSuitData.Proto.itemId : 0);
		model.UpdateCurrentSuit(itemId);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitDetail });
	}

	public void RP_WearSelectSuit()
	{
		CompSuitData select = Singleton<TipsManager>.Get().GetSelectSuitData();
		if (!select.Valid())
		{
			return;
		}
		GrowupModel model = Singleton<DataModelManager>.Get().GetModel<GrowupModel>();
		if (model != null)
		{
			Singleton<EquipManager>.Get().WearEquip(model.CurrentBuddy.ID, select.Proto.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitSelect_UpdateSelectSuit>()?.Invoke();
			}, () =>
			{
				UnityEngine.Debug.LogError($"Wear Suit Fail :: Item --> {select.Proto.itemId}");
			});
		}
	}

	public void RP_TakeOffCurrentSuit()
	{
		CompSuitData current = Singleton<TipsManager>.Get().GetCurrentSuitData();
		if (!current.Valid())
		{
			return;
		}
		GrowupModel model = Singleton<DataModelManager>.Get().GetModel<GrowupModel>();
		if (model != null)
		{
			Singleton<EquipManager>.Get().UnwearEquip(model.CurrentBuddy.ID, current.Proto.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitSelect_UpdateSelectSuit>()?.Invoke();
			}, () =>
			{
				UnityEngine.Debug.LogError($"Wear Suit Fail :: Item --> {current.Proto.itemId}");
			});
		}
	}

	public void RP_GrowUpCurrent()
	{
		Singleton<SignalManager>.Get().Find<Signal_UI_ClosePop>()?.Invoke(Name_UI.UI_PopSuitSelect);
		SuitUpgradeModel model = Singleton<DataModelManager>.Get().GetModel<SuitUpgradeModel>();
		CompSuitData currentSuitData = Singleton<TipsManager>.Get().GetCurrentSuitData();
		if (currentSuitData.Valid())
		{
			model.UpdateCurrentSuit(currentSuitData.Proto.itemId);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitUpgrade });
		}
	}

	public void RP_GrowUpSelect()
	{
		Singleton<SignalManager>.Get().Find<Signal_UI_ClosePop>()?.Invoke(Name_UI.UI_PopSuitSelect);
		SuitUpgradeModel model = Singleton<DataModelManager>.Get().GetModel<SuitUpgradeModel>();
		CompSuitData selectSuitData = Singleton<TipsManager>.Get().GetSelectSuitData();
		if (selectSuitData.Valid())
		{
			model.UpdateCurrentSuit(selectSuitData.Proto.itemId);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitUpgrade });
		}
	}

	public void RP_GetSuitView()
	{
		FlushData_RefreshSuitView();
	}

	public void RP_GetSuitFilterData()
	{
		FlushData_RefreshSuitFilter();
	}

	public void RP_SelectSuitSeat(int seat)
	{
		Singleton<TipsManager>.Get().SetSuitSeatFilter(seat);
		bool[] suitSeatFilter = Singleton<TipsManager>.Get().GetSuitSeatFilter();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitFilter_FiltSeat>()?.Invoke(suitSeatFilter);
	}

	public void RP_SelectSuitStar(int star)
	{
		Singleton<TipsManager>.Get().SetSuitStarFilter(star);
		bool[] suitStarFilter = Singleton<TipsManager>.Get().GetSuitStarFilter();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitFilter_FiltStar>()?.Invoke(suitStarFilter);
	}

	public void RP_SetSuitHideWear()
	{
		Singleton<TipsManager>.Get().SetSuitHideWear();
		bool suitHideWear = Singleton<TipsManager>.Get().GetSuitHideWear();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitFilter_HideWear>()?.Invoke(suitHideWear);
	}

	public void RP_ResetSuitFilter()
	{
		Singleton<TipsManager>.Get().ResetSuitFilter();
	}

	public void RP_UseSuitFilter()
	{
		Singleton<TipsManager>.Get().ConfirmSuitFilter();
	}

	public void RP_RequestItemData()
	{
		GameData_Item currentItem = Singleton<TipsManager>.Get().GetCurrentItem();
		if (currentItem != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_TipItem_RefreshData>()?.Invoke(currentItem);
			Vector3 clickPos = Singleton<TipsManager>.Get().GetClickPos();
			Singleton<SignalManager>.Get().Find<Signal_Flush_TipItem_SetTipPos>()?.Invoke(clickPos);
		}
	}

	public void RP_CancelSuitStorageSelect()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitSelect_CancelSelect>()?.Invoke();
	}

	public void RP_SetCharacterFilter()
	{
		TipsManager tipsManager = Singleton<TipsManager>.Get();
		for (int i = 0; i < tipsManager.ListCharacterSortType.Count; i++)
		{
			if (tipsManager.CharacterSortType == tipsManager.ListCharacterSortType.get_Item(i))
			{
				Singleton<SignalManager>.Get().Find<Signal_Pop_CharacterFilter_RefreshFilterType>()?.Invoke(i);
				break;
			}
		}
		bool descend = tipsManager.CharacterSortOrder == SortOrder.Descend;
		Singleton<SignalManager>.Get().Find<Signal_Pop_CharacterFilter_RefreshFilterTrait>()?.Invoke(tipsManager.CharacterTraits);
		Singleton<SignalManager>.Get().Find<Signal_Pop_CharacterFilter_RefreshFilterOrder>()?.Invoke(descend);
		Singleton<SignalManager>.Get().Find<Signal_Pop_CharacterFilter_RefreshFilterExclude>()?.Invoke(tipsManager.CharacterExclude);
	}

	public void RP_SetCharacterTrait(int trait)
	{
		Singleton<TipsManager>.Get().SetCharacterFilterTrait(trait);
		Singleton<SignalManager>.Get().Find<Signal_Pop_CharacterFilter_RefreshFilterTrait>()?.Invoke(Singleton<TipsManager>.Get().CharacterTraits);
	}

	public void RP_SetCharacterOrder()
	{
		Singleton<TipsManager>.Get().SetCharacterSortOrder();
		bool descend = Singleton<TipsManager>.Get().CharacterSortOrder == SortOrder.Descend;
		Singleton<SignalManager>.Get().Find<Signal_Pop_CharacterFilter_RefreshFilterOrder>()?.Invoke(descend);
	}

	public void RP_SetCharacterType(int type)
	{
		Singleton<TipsManager>.Get().SetCharacterOrderType(type);
		TipsManager tipsManager = Singleton<TipsManager>.Get();
		for (int i = 0; i < tipsManager.ListCharacterSortType.Count; i++)
		{
			if (tipsManager.CharacterSortType == tipsManager.ListCharacterSortType.get_Item(i))
			{
				Singleton<SignalManager>.Get().Find<Signal_Pop_CharacterFilter_RefreshFilterType>()?.Invoke(i);
				break;
			}
		}
	}

	public void RP_SetCharacterExclude()
	{
		Singleton<TipsManager>.Get().SetCharacterExclude();
		Singleton<SignalManager>.Get().Find<Signal_Pop_CharacterFilter_RefreshFilterExclude>()?.Invoke(Singleton<TipsManager>.Get().CharacterExclude);
	}

	public void RP_ResetCharacterSetting()
	{
		Singleton<TipsManager>.Get().ResetCharacterSetting();
		RP_SetCharacterFilter();
	}

	public void RP_UseCharacterSetting()
	{
		Singleton<TipsManager>.Get().UseCharacterSetting();
		Singleton<SignalManager>.Get().Find<Signal_Pop_CharacterFilter_UseSetting>()?.Invoke();
	}

	public void RP_AbandonCharacterSetting()
	{
		Singleton<TipsManager>.Get().AbandonCharacterSetting();
	}

	public void RP_RequestRenameData()
	{
		string[] array = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_RENAME_ITEM).Split('|');
		VecInt2 zero = VecInt2.zero;
		if (array != null && array.Length >= 2)
		{
			zero.x = Convert.ToInt32(array[0]);
			zero.y = Convert.ToInt32(array[1]);
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_PlayerInfo_Rename>()?.Invoke(zero, Singleton<PlayerManager>.Get().Master.Name);
	}

	public void RP_Rename(string name)
	{
		string[] array = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_RENAME_ITEM).Split('|');
		VecInt2 zero = VecInt2.zero;
		if (array != null && array.Length >= 2)
		{
			zero.x = Convert.ToInt32(array[0]);
			zero.y = Convert.ToInt32(array[1]);
		}
		if (zero.x > 0 && Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(zero.x) < zero.y)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.NotEnoughItem,
				string.Empty
			});
			return;
		}
		string url = Proto_Player_rename.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_rename proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.Name = name;
				Singleton<PlayerManager>.Get().Master.NameUpdateAt = Misc.GetServerTime_tsMs();
				Singleton<SignalManager>.Get().Find<Signal_PlayerInfo_RenameSuccess>()?.Invoke();
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIPop_EditName });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					"UI_Set_Success",
					string.Empty
				});
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, name);
	}

	public void RP_RequestSearchIDData()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_SearchID>()?.Invoke(Singleton<PlayerManager>.Get().Master.Code);
	}

	public void RP_SearchFriend(string code)
	{
		if (string.IsNullOrEmpty(code))
		{
			return;
		}
		Singleton<FriendManager>.Get().Proto_Friend_searchUser(code, (ProtoData_Friend__brief brief) =>
		{
			if (brief != null)
			{
				Singleton<DataModelManager>.Get().GetModel<FriendDetailModel>().Brief = brief;
			}
		});
	}

	private void CallBack_ClickWeaponTypeList(WeaponType type)
	{
		Singleton<TipsManager>.Get().SelectWeaponType = type;
		Singleton<SignalManager>.Get().Find<Signal_Flush_TipSkill_RefreshWeaponTypeData>()?.Invoke();
	}

	private void FlushData_RefreshSuitUpgradeResult()
	{
		ProtoData_Item beforeUpgradeSuit = Singleton<TipsManager>.Get().GetBeforeUpgradeSuit();
		ProtoData_Item latestUpgradeSuit = Singleton<TipsManager>.Get().GetLatestUpgradeSuit();
		SetSuitLevel(beforeUpgradeSuit, latestUpgradeSuit);
		SetSuitMainAttr(beforeUpgradeSuit, latestUpgradeSuit);
		SetSuitExtraAttr(beforeUpgradeSuit, latestUpgradeSuit);
	}

	private void SetSuitLevel(ProtoData_Item ori, ProtoData_Item aft)
	{
		int ori2 = 0;
		int aft2 = 0;
		if (ori != null)
		{
			ori2 = ori.level;
		}
		if (aft != null)
		{
			aft2 = aft.level;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_TipUpgradeResult_RefreshLevel>()?.Invoke(ori2, aft2);
	}

	private void SetSuitMainAttr(ProtoData_Item ori, ProtoData_Item aft)
	{
		VecInt2 ori2 = VecInt2.zero;
		VecInt2 aft2 = VecInt2.zero;
		if (ori != null)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(ori.cItemId);
			if (data != null)
			{
				ori2 = Singleton<EquipManager>.Get().GetSuitMainAttribute(ori.attr, ori.level, data.rare);
			}
		}
		if (aft != null)
		{
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(aft.cItemId);
			if (data2 != null)
			{
				aft2 = Singleton<EquipManager>.Get().GetSuitMainAttribute(aft.attr, aft.level, data2.rare);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_TipUpgradeResult_RefreshMainAttr>()?.Invoke(ori2, aft2);
	}

	private void SetSuitExtraAttr(ProtoData_Item ori, ProtoData_Item aft)
	{
		List<VecInt2> ori2 = null;
		List<VecInt2> aft2 = null;
		if (ori != null)
		{
			ori2 = Singleton<EquipManager>.Get().GetSuitExtraAttribute(ori.entrys);
		}
		if (aft != null)
		{
			aft2 = Singleton<EquipManager>.Get().GetSuitExtraAttribute(aft.entrys);
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_TipUpgradeResult_RefreshExtraAttr>()?.Invoke(ori2, aft2);
	}

	private void FlushData_RefreshSkill()
	{
		Skill tipSkillData = Singleton<TipsManager>.Get().GetTipSkillData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_TipSkill_RefreshSkillData>()?.Invoke(tipSkillData);
	}

	private void FlushData_RefreshUniSkill()
	{
		UniSkill tipUniSkillData = Singleton<TipsManager>.Get().GetTipUniSkillData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_TipSkill_RefreshUniSkillData>()?.Invoke(tipUniSkillData.Skill, tipUniSkillData.CharData, tipUniSkillData.Active);
	}

	private void FlushData_RefreshSuitInfo()
	{
		CompSuitData currentSuitData = Singleton<TipsManager>.Get().GetCurrentSuitData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitInfo_RefreshSuitInfo>()?.Invoke(currentSuitData);
		int activeEffect = 0;
		List<VecInt2> listAttr = null;
		if (currentSuitData.Valid())
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitInfo_SetPopPos>()?.Invoke(currentSuitData.Suit.seat);
			listAttr = Singleton<EquipManager>.Get().GetSuitExtraAttribute(currentSuitData.Proto.entrys);
			if (currentSuitData.Valid() && currentSuitData.Owner != null)
			{
				List<VecInt2> suitGroupState = currentSuitData.Owner.OwnerBuddy.EquipWear.GetSuitGroupState();
				for (int i = 0; i < suitGroupState.Count; i++)
				{
					if (suitGroupState.get_Item(i).x == currentSuitData.Group.ID)
					{
						activeEffect = suitGroupState.get_Item(i).y;
						break;
					}
				}
			}
		}
		CompSuitGroupData compData = new CompSuitGroupData(currentSuitData.Group, activeEffect, 0);
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitInfo_RefreshSuitEffect>()?.Invoke(compData);
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitInfo_RefreshSuitExtraAttrs>()?.Invoke(listAttr);
	}

	private void FlushData_RefreshSuitSelect()
	{
		CompSuitData currentSuitData = Singleton<TipsManager>.Get().GetCurrentSuitData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitSelect_RefreshSuitInfoL>()?.Invoke(currentSuitData);
		CompSuitData selectSuitData = Singleton<TipsManager>.Get().GetSelectSuitData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitSelect_RefreshSuitInfoR>()?.Invoke(selectSuitData);
		VecInt2 zero = VecInt2.zero;
		List<VecInt2> list = null;
		VecInt2 zero2 = VecInt2.zero;
		List<VecInt2> list2 = null;
		int activeEffect = 0;
		if (currentSuitData.Valid())
		{
			list = Singleton<EquipManager>.Get().GetSuitExtraAttribute(currentSuitData.Proto.entrys);
			if (currentSuitData.Owner != null)
			{
				List<VecInt2> suitGroupState = currentSuitData.Owner.OwnerBuddy.EquipWear.GetSuitGroupState();
				for (int i = 0; i < suitGroupState.Count; i++)
				{
					if (suitGroupState.get_Item(i).x == currentSuitData.Group.ID)
					{
						activeEffect = suitGroupState.get_Item(i).y;
						break;
					}
				}
			}
			CompSuitGroupData compData = new CompSuitGroupData(currentSuitData.Group, activeEffect, 0);
			Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitSelect_RefreshSuitEffectL>()?.Invoke(compData);
			Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitSelect_RefreshSelectStatusL>()?.Invoke(currentSuitData.Owner != null);
			Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitSelect_RefreshSuitExtraAttrsL>()?.Invoke(list);
			Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitSelect_RefreshSuitMainAttrL>()?.Invoke(zero);
		}
		if (!selectSuitData.Valid())
		{
			return;
		}
		list2 = Singleton<EquipManager>.Get().GetSuitExtraAttribute(selectSuitData.Proto.entrys);
		if (selectSuitData.Owner != null)
		{
			List<VecInt2> suitGroupState2 = selectSuitData.Owner.OwnerBuddy.EquipWear.GetSuitGroupState();
			for (int j = 0; j < suitGroupState2.Count; j++)
			{
				if (suitGroupState2.get_Item(j).x == selectSuitData.Group.ID)
				{
					activeEffect = suitGroupState2.get_Item(j).y;
					break;
				}
			}
		}
		CompSuitGroupData compData2 = new CompSuitGroupData(selectSuitData.Group, activeEffect, 0);
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitSelect_RefreshSuitEffectR>()?.Invoke(compData2);
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitSelect_RefreshSelectStatusR>()?.Invoke(selectSuitData.Owner != null);
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitSelect_RefreshSuitExtraAttrsR>()?.Invoke(list2, list);
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitSelect_RefreshSuitMainAttrR>()?.Invoke(zero2, zero);
	}

	private void FlushData_RefreshSuitView()
	{
		CompSuitData currentSuitData = Singleton<TipsManager>.Get().GetCurrentSuitData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitView_UpdateSuit>()?.Invoke(currentSuitData);
	}

	private void FlushData_RefreshSuitFilter()
	{
		bool[] suitSeatFilter = Singleton<TipsManager>.Get().GetSuitSeatFilter();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitFilter_FiltSeat>()?.Invoke(suitSeatFilter);
		bool[] suitStarFilter = Singleton<TipsManager>.Get().GetSuitStarFilter();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitFilter_FiltStar>()?.Invoke(suitStarFilter);
		bool suitHideWear = Singleton<TipsManager>.Get().GetSuitHideWear();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopSuitFilter_HideWear>()?.Invoke(suitHideWear);
	}
}
