using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_CoreStrength : UIController<CoreStrengthModel>
{
	private static readonly int _MAX_SELECT_UPGRADE_COUNT = 20;

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SelectCore_SureSelect>(CallBack_UpdateSelectList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Item__Change>(CallBack_ItemChage);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SelectCore_SureSelect>(CallBack_UpdateSelectList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Item__Change>(CallBack_ItemChage);
	}

	public void CallBack_UpdateSelectList(List<ProtoData_Item> selectList)
	{
		Model.SelectItemList.Clear();
		for (int i = 0; i < selectList.Count; i++)
		{
			Model.SelectItemList.Add(selectList.get_Item(i));
		}
		FlushData_RefreshCurrPage();
	}

	public void CallBack_ItemChage(int citemId)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(citemId);
		if (data != null && (data.itemType == 2 || data.itemType == 99) && Model.CurrSelectPage == CoreStrengthPage.Upgrade)
		{
			FlushData_RefreshCurrPage();
		}
	}

	public void RP_RequestData()
	{
		RP_SwitchPage(CoreStrengthPage.Upgrade);
	}

	public Buddy GetCurrBuddy()
	{
		return Model.CurrentBuddy;
	}

	public CompWeaponData GetCurrSelectCore()
	{
		return Model.CurrSelectCore;
	}

	public void RP_CoreLock()
	{
		CompWeaponData coreData = Model.CurrSelectCore;
		if (!coreData.Valid())
		{
			return;
		}
		if (coreData.Proto.locked == 1)
		{
			Singleton<EquipManager>.Get().UnlockEquip(coreData.Proto.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_LockChange>()?.Invoke(coreData.Proto);
			}, null);
		}
		else
		{
			Singleton<EquipManager>.Get().LockEquip(coreData.Proto.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_LockChange>()?.Invoke(coreData.Proto);
			}, null);
		}
	}

	public void RP_SwitchPage(CoreStrengthPage page)
	{
		Model.CurrSelectPage = page;
		Model.SelectItemList.Clear();
		if (Model.CurrSelectCore.Valid())
		{
			FlushData_RefreshCurrPage();
		}
	}

	public void RP_SetOneKeyFilter(int index)
	{
		Model.OneKeyFilter = index;
	}

	public void RP_QuickSelect()
	{
		List<ProtoData_Item> coreExpItemList = GetCoreExpItemList();
		if (coreExpItemList.Count != 0)
		{
			Model.SelectItemList.Clear();
			int maxNeedExp = GetMaxNeedExp();
			if (maxNeedExp <= 0)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_ExpFull"));
				return;
			}
			Model.SelectItemList = GetQuickSelectList(coreExpItemList, maxNeedExp);
			FlushData_RefreshUpgradeData();
		}
	}

	public void RP_CoreUpgradeSelect()
	{
		CoreSelectModel model = Singleton<DataModelManager>.Get().GetModel<CoreSelectModel>();
		model.CurrStrengthPage = CoreStrengthPage.Upgrade;
		model.UpdateCurrentCore(Model.CurrSelectCore);
		model.SelectItemList.Clear();
		for (int i = 0; i < Model.SelectItemList.Count; i++)
		{
			model.SelectItemList.Add(Model.SelectItemList.get_Item(i));
		}
		model.UpdataMaxSelectCount(_MAX_SELECT_UPGRADE_COUNT);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CoreSelect });
	}

	public void RP_ReduceSelectItem(ProtoData_Item selectItem)
	{
		if (Model.SelectItemList.Contains(selectItem))
		{
			Model.SelectItemList.Remove(selectItem);
			FlushData_RefreshCurrPage();
		}
	}

	public void RP_TryUpgradeCore()
	{
		if (!Model.CurrSelectCore.Valid())
		{
			return;
		}
		if (Model.CurrSelectCore.Proto.level == DataMisc.GetEquipMaxLevel(Model.CurrSelectCore.Proto.cItemId))
		{
			CommonUI.ShowFloatText(GLMisc.StringText(Localization.Get("CS_AutoExportText131")));
			return;
		}
		if (Model.SelectItemList.Count <= 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_SelectCostTip"));
			return;
		}
		int totalCostCoin = GetTotalCostCoin(Model.SelectItemList);
		int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(2);
		if (totalCostCoin > itemNumber)
		{
			CommonUI.ShowFloatText(GLMisc.StringText(Localization.Get("CS_AutoExportText133")));
			return;
		}
		List<VecLongInt> list = new List<VecLongInt>();
		for (int i = 0; i < Model.SelectItemList.Count; i++)
		{
			int selectNum = Model.SelectItemList.get_Item(i).selectNum;
			selectNum = ((selectNum <= 0) ? 1 : selectNum);
			list.Add(new VecLongInt(Model.SelectItemList.get_Item(i).itemId, selectNum));
		}
		RP_UpgradeCoreLevel(Model.CurrSelectCore, list);
	}

	public void RP_UpgradeCoreLevel(CompWeaponData weaponData, List<VecLongInt> itemList)
	{
		if (!weaponData.Valid())
		{
			return;
		}
		int oriLevel = weaponData.Proto.level;
		List<VecInt2> oriAttr = weaponData.Attribute.ToValue();
		Singleton<EquipManager>.Get().UpgradeEquip(weaponData.Proto.itemId, itemList, (ProtoData_UseItem[] _, ProtoData_Item[] resetItems) =>
		{
			Model.ClearSelectList();
			int level = weaponData.Proto.level;
			List<VecInt2> attrAfter = weaponData.Attribute.ToValue();
			if (oriLevel != weaponData.Proto.level)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_UpgradeResult });
				Singleton<SignalManager>.Get().Find<Signal_UI_UpgradeResult_RefreshPanel>()?.Invoke(GLMisc.StringText("UI_CoreText26"), GLMisc.StringText("UI_CoreText25"), oriLevel, level, oriAttr, attrAfter);
				if (resetItems != null && resetItems.Length != 0)
				{
					Singleton<SignalManager>.Get().Find<Signal_UI_UpgradeResult_SetCloseAction>()?.Invoke(() =>
					{
						CommonUI.ShowRewardList(resetItems);
					});
				}
			}
			FlushData_RefreshCurrPage();
			Singleton<SignalManager>.Get().Find<Signal_Flush_StrengthCore_UpgradeCoreSuccess>()?.Invoke(weaponData);
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateCoreInfo>()?.Invoke(weaponData);
			Singleton<RedManager>.Get().UpdateAllCharacterCoreLevelUpRed();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreLevelUpRed>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(2);
		}, () =>
		{
			UnityEngine.Debug.Log($"Upgrade Equip Fail :: Item --> {Model.CurrSelectCore.Proto.itemId}");
		});
	}

	public void RP_TryBreakCore()
	{
		int cItemId = Model.CurrSelectCore.Proto.cItemId;
		int level_break = Model.CurrSelectCore.Proto.level_break;
		GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(cItemId, level_break);
		if (equipLevelLimit != null)
		{
			List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(equipLevelLimit.useItem);
			for (int i = 0; i < list.Count; i++)
			{
				VecInt2 vecInt = list.get_Item(i);
				if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(vecInt.x) < vecInt.y)
				{
					if (vecInt.x == 2)
					{
						CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText133"));
					}
					else
					{
						CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText136"));
					}
					return;
				}
			}
		}
		RP_CoreBreak(Model.CurrSelectCore);
	}

	public void RP_CoreBreak(CompWeaponData weaponData)
	{
		if (!weaponData.Valid())
		{
			return;
		}
		long itemId = weaponData.Proto.itemId;
		int cItemId = weaponData.Proto.cItemId;
		int level_break = weaponData.Proto.level_break;
		int oriLevelLimit = DataMisc.GetEquipLvEdge(cItemId, level_break);
		List<VecInt2> oriAttr = weaponData.Attribute.ToValue();
		if (Singleton<PlayerManager>.Get().Master.Level < weaponData.WeaponLevelBreak.playerLevel)
		{
			CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Break_PlayerLevel"), weaponData.WeaponLevelBreak.playerLevel));
			return;
		}
		Singleton<EquipManager>.Get().OverstepEquip(itemId, () =>
		{
			Model.ClearSelectList();
			int equipLvEdge = DataMisc.GetEquipLvEdge(cItemId, weaponData.Proto.level_break);
			List<VecInt2> attrAfter = weaponData.Attribute.ToValue();
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_UpgradeResult });
			Singleton<SignalManager>.Get().Find<Signal_UI_UpgradeResult_RefreshPanel>()?.Invoke(GLMisc.StringText("UI_CoreText24"), GLMisc.StringText("UI_CoreText4"), oriLevelLimit, equipLvEdge, oriAttr, attrAfter);
			FlushData_RefreshCurrPage();
			Singleton<SignalManager>.Get().Find<Signal_Flush_StrengthCore_BreakCoreSuccess>()?.Invoke(weaponData);
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateCoreInfo>()?.Invoke(weaponData);
			Singleton<RedManager>.Get().UpdateAllCharacterCoreLevelUpRed();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreLevelUpRed>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(2);
		}, () =>
		{
			UnityEngine.Debug.LogError($"Overstep Equip Fail :: Item --> {itemId}");
		});
	}

	public void RP_CoreAwakenSelect()
	{
		CoreSelectModel model = Singleton<DataModelManager>.Get().GetModel<CoreSelectModel>();
		model.CurrStrengthPage = CoreStrengthPage.Awaken;
		model.UpdateCurrentCore(Model.CurrSelectCore);
		model.SelectItemList.Clear();
		for (int i = 0; i < Model.SelectItemList.Count; i++)
		{
			model.SelectItemList.Add(Model.SelectItemList.get_Item(i));
		}
		int awake = Model.CurrSelectCore.Proto.awake;
		model.UpdataMaxSelectCount(GlobalConfig.WEAPON_AWAKE_MAX - awake);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CoreSelect });
	}

	public void RP_TryCoreAwaken()
	{
		if (!Model.CurrSelectCore.Valid())
		{
			return;
		}
		if (Model.SelectItemList.Count <= 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText(Name_FloatText.MaterialEmpty));
			return;
		}
		List<VecLongInt> list = new List<VecLongInt>();
		for (int i = 0; i < Model.SelectItemList.Count; i++)
		{
			int selectNum = Model.SelectItemList.get_Item(i).selectNum;
			selectNum = ((selectNum <= 0) ? 1 : selectNum);
			list.Add(new VecLongInt(Model.SelectItemList.get_Item(i).itemId, selectNum));
		}
		CheckAwakendCore(list);
	}

	private void CheckAwakendCore(List<VecLongInt> listChoose)
	{
		if (CheckExistAwakenedCore(Model.SelectItemList))
		{
			CommonUI.ShowCommonTips(GLMisc.StringText("UI_CoreAwakedTips"), string.Empty, () =>
			{
				RP_CoreAwaken(Model.CurrSelectCore, listChoose);
			});
		}
		else
		{
			RP_CoreAwaken(Model.CurrSelectCore, listChoose);
		}
	}

	public void RP_CoreAwaken(CompWeaponData weaponData, List<VecLongInt> itemList, Action successAction = null)
	{
		Singleton<EquipManager>.Get().AwakeEquip(weaponData.Proto.itemId, itemList, () =>
		{
			Model.ClearSelectList();
			Action action = () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipAwakeResult });
				Singleton<SignalManager>.Get().Find<Signal_EquipAwakeResult_Refresh>()?.Invoke(weaponData);
				FlushData_RefreshCurrPage();
				Singleton<SignalManager>.Get().Find<Signal_Flush_StrengthCore_AwakenCoreSuccess>()?.Invoke(weaponData);
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateCoreInfo>()?.Invoke(weaponData);
				Singleton<RedManager>.Get().UpdateAllCharacterCoreAwaken();
				Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreAwakenRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(2);
			};
			if (successAction != null)
			{
				successAction();
				GameTimer.CreateOnce("RP_AwakenCore", 1.5f, null, action);
			}
			else
			{
				action();
			}
		}, () =>
		{
			CommonUI.ShowFloatText(GLMisc.StringText(Name_FloatText.AwakeFail));
		});
	}

	private void FlushData_RefreshCurrPage()
	{
		if (Model.CurrSelectPage == CoreStrengthPage.Upgrade)
		{
			int level = Model.CurrSelectCore.Proto.level;
			int cItemId = Model.CurrSelectCore.Proto.cItemId;
			int level_break = Model.CurrSelectCore.Proto.level_break;
			int equipLvEdge = DataMisc.GetEquipLvEdge(cItemId, level_break);
			int equipMaxLevel = DataMisc.GetEquipMaxLevel(cItemId);
			if (level == equipLvEdge && level != equipMaxLevel)
			{
				FlushData_RefreshBreakData();
			}
			else
			{
				FlushData_RefreshUpgradeData();
			}
		}
		else
		{
			FlushData_RefreshAwakenData();
		}
	}

	private void FlushData_RefreshUpgradeData()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_StrengthCore_UpdateCoreInfo>()?.Invoke(Model.CurrSelectCore, Model.CurrentBuddy);
		Singleton<SignalManager>.Get().Find<Signal_Flush_StrengthCore_UpdateUpgradePage>()?.Invoke(Model.SelectItemList, Model.CurrSelectCore);
	}

	private void FlushData_RefreshBreakData()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_StrengthCore_UpdateCoreInfo>()?.Invoke(Model.CurrSelectCore, Model.CurrentBuddy);
		Singleton<SignalManager>.Get().Find<Signal_Flush_StrengthCore_UpdateBreakPage>()?.Invoke(Model.CurrSelectCore);
	}

	private void FlushData_RefreshAwakenData()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_StrengthCore_UpdateCoreInfo>()?.Invoke(Model.CurrSelectCore, Model.CurrentBuddy);
		Singleton<SignalManager>.Get().Find<Signal_Flush_StrengthCore_UpdateAwakenPage>()?.Invoke(Model.SelectItemList, Model.CurrSelectCore);
	}

	private List<ProtoData_Item> GetCoreExpItemList()
	{
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		List<ProtoData_Item> listPlayerItem = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPlayerItem;
		for (int i = 0; i < listPlayerItem.Count; i++)
		{
			ProtoData_Item protoData_Item = listPlayerItem.get_Item(i);
			if (protoData_Item != null && protoData_Item != Model.CurrSelectCore.Proto && (protoData_Item.Csv.itemType == 102 || protoData_Item.Csv.itemType == 23) && protoData_Item.locked != 1 && !(Singleton<EquipManager>.Get().GetEquipOwner(protoData_Item.itemId) != null) && protoData_Item.Csv.rare <= Model.OneKeyFilter)
			{
				list.Add(protoData_Item);
			}
		}
		return list;
	}

	private int GetMaxNeedExp()
	{
		int level = Model.CurrSelectCore.Proto.level;
		int iD = Model.CurrSelectCore.Item.ID;
		int equipLvEdge = DataMisc.GetEquipLvEdge(iD, Model.CurrSelectCore.Proto.level_break);
		int curexp = Model.CurrSelectCore.Proto.curexp;
		return DataMisc.GetBetweenEquipLevelExp(iD, level, equipLvEdge) - curexp;
	}

	private List<ProtoData_Item> GetQuickSelectList(List<ProtoData_Item> allExpItemList, long expNeed)
	{
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		List<ProtoData_Item> list2 = new List<ProtoData_Item>();
		for (int i = 0; i < allExpItemList.Count; i++)
		{
			if (allExpItemList.get_Item(i).Csv.itemType == 23)
			{
				list.Add(allExpItemList.get_Item(i));
			}
			else if (allExpItemList.get_Item(i).Csv.itemType == 102)
			{
				list2.Add(allExpItemList.get_Item(i));
			}
		}
		list.Sort((ProtoData_Item x, ProtoData_Item y) => x.Csv.rare - y.Csv.rare);
		list2.Sort((ProtoData_Item x, ProtoData_Item y) =>
		{
			int rare = x.Csv.rare;
			int rare2 = y.Csv.rare;
			if (rare == rare2)
			{
				int level = x.level;
				int level2 = y.level;
				if (level == level2)
				{
					return (int)(x.itemId - y.itemId);
				}
				return level - level2;
			}
			return rare - rare2;
		});
		List<ProtoData_Item> list3 = new List<ProtoData_Item>();
		for (int num = 0; num < list.Count; num++)
		{
			long num2 = DataMisc.GetItemEffectValue(list.get_Item(num).cItemId);
			long num3 = num2 * list.get_Item(num).itemNum;
			if (num3 < expNeed)
			{
				expNeed -= num3;
				list.get_Item(num).selectNum = list.get_Item(num).itemNum;
				list3.Add(list.get_Item(num));
				continue;
			}
			int selectNum = Mathf.CeilToInt((float)expNeed / (float)num2);
			list.get_Item(num).selectNum = selectNum;
			list3.Add(list.get_Item(num));
			expNeed = 0L;
			break;
		}
		if (expNeed <= 0)
		{
			return list3;
		}
		for (int num4 = 0; num4 < list2.Count; num4++)
		{
			if (list3.Count >= _MAX_SELECT_UPGRADE_COUNT)
			{
				break;
			}
			CompWeaponData compData = new CompWeaponData(list2.get_Item(num4));
			if (compData.Valid())
			{
				int equipSupplyExp = DataMisc.GetEquipSupplyExp(compData);
				if (equipSupplyExp >= expNeed)
				{
					list3.Add(list2.get_Item(num4));
					break;
				}
				expNeed -= equipSupplyExp;
				list3.Add(list2.get_Item(num4));
			}
		}
		return list3;
	}

	private int GetTotalCostCoin(List<ProtoData_Item> dataList)
	{
		int num = 0;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) != null)
			{
				if (dataList.get_Item(i).Csv.itemType == 102)
				{
					CompWeaponData compData = new CompWeaponData(dataList.get_Item(i));
					num += DataMisc.GetEquipSupplyExp(compData);
				}
				else
				{
					num += DataMisc.GetItemEffectValue(dataList.get_Item(i).cItemId) * dataList.get_Item(i).selectNum;
				}
			}
		}
		float num2 = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_EXP_CONVERT_GOLD_CORE);
		return (int)((float)num * num2);
	}

	private bool CheckExistAwakenedCore(List<ProtoData_Item> selectList)
	{
		if (selectList != null)
		{
			for (int i = 0; i < selectList.Count; i++)
			{
				if (selectList.get_Item(i).awake > 0)
				{
					return true;
				}
			}
		}
		return false;
	}
}
