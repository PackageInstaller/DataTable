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

public class Ctrl_EquipUpgrade : UIController<EquipUpgradeModel>
{
	private bool _isMax;

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SwitchBuddy>(CallBack_RefreshEquip);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__EquipUpgrade_ClickWeapon>(CallBack_EquipUpgradeClickWeapon);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__EquipUpgrade_ReduceItem>(CallBack_EquipUpgradeReduceItem);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipUpgrade_ItemSorterClick>(CallBack_SorterClick);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SwitchBuddy>(CallBack_RefreshEquip);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__EquipUpgrade_ClickWeapon>(CallBack_EquipUpgradeClickWeapon);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__EquipUpgrade_ReduceItem>(CallBack_EquipUpgradeReduceItem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipUpgrade_ItemSorterClick>(CallBack_SorterClick);
	}

	public void RP_GetEquipUpgradeData()
	{
		FlushData_RefreshWeaponBaseData();
		FlushData_RefreshWeaponAttrCurrent();
		FlushData_RefreshWeaponBreak();
		FlushData_RefreshWeaponLevelState();
		FlushData_RefreshEquipUpgradeSelect();
	}

	public void RP_Upgrade()
	{
		EquipUpgradeModel bindModel = GetBindModel();
		if (bindModel.CurrentEquip == null)
		{
			return;
		}
		if (bindModel.GetSelectItemCount() == 0)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.MaterialEmpty,
				string.Empty
			});
			return;
		}
		if (_isMax)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_OverExpTip });
			Singleton<SignalManager>.Get().Find<Signal_OverExpTipCallBack>()?.Invoke(Proto_upgrade);
			return;
		}
		VectItemInt costCoin = GetCostCoin();
		if (costCoin != null && costCoin.item != null && costCoin.count > 0 && Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(costCoin.item.ID) < costCoin.count)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.NotEnoughItem,
				string.Empty
			});
		}
		else
		{
			Proto_upgrade();
		}
	}

	public void RP_LevelBreak()
	{
		if (!CheckLevelBreakCost())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.NotEnoughItem,
				string.Empty
			});
			return;
		}
		int breakOri = Model.CurrentEquip.level_break;
		GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(Model.CurrentEquip.cItemId, breakOri);
		int levelLimitOri = 0;
		if (equipLevelLimit != null)
		{
			levelLimitOri = equipLevelLimit.levelLimit;
		}
		if (Singleton<PlayerManager>.Get().Master.Level < equipLevelLimit.playerLevel)
		{
			CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Break_PlayerLevel"), equipLevelLimit.playerLevel));
			return;
		}
		CharacterAttribute attrOri = Singleton<EquipManager>.Get().GetWeaponAttribute(Model.CurrentEquip.itemId);
		Singleton<EquipManager>.Get().OverstepEquip(Model.CurrentEquip.itemId, () =>
		{
			if (breakOri < Model.CurrentEquip.level_break)
			{
				int level_break = Model.CurrentEquip.level_break;
				GameData_EquipLevelBreak equipLevelLimit2 = DataMisc.GetEquipLevelLimit(Model.CurrentEquip.cItemId, level_break);
				int aft = 0;
				if (equipLevelLimit2 != null)
				{
					aft = equipLevelLimit2.levelLimit;
				}
				CharacterAttribute weaponAttribute = Singleton<EquipManager>.Get().GetWeaponAttribute(Model.CurrentEquip.itemId);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_UpgradeResult });
				Singleton<SignalManager>.Get().Find<Signal_Flush_UpgradeResult_RefreshLevelBreak>()?.Invoke(levelLimitOri, aft);
				Singleton<SignalManager>.Get().Find<Signal_Flush_UpgradeResult_RefreshAttr>()?.Invoke(attrOri, weaponAttribute);
			}
			Singleton<SignalManager>.Get().Find<Signal_UI__EquipUpgrade_LevelBreak>()?.Invoke();
			CharacterAttribute weaponAttribute2 = Singleton<EquipManager>.Get().GetWeaponAttribute(Model.CurrentEquip.itemId);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateAttrOri>()?.Invoke(weaponAttribute2);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateAttrAft>()?.Invoke(weaponAttribute2, weaponAttribute2);
			FlushData_RefreshWeaponBreak();
			FlushData_RefreshWeaponLevelState();
			FlushData_RefreshEquipUpgradeSelect();
		}, () =>
		{
			UnityEngine.Debug.LogError($"Overstep Equip Fail :: Item --> {Model.CurrentEquip.itemId}");
		});
	}

	public void RP_EquipLevelBreak(long itemId)
	{
	}

	public void RP_ChangeBuddy()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_BuddySwitch });
	}

	private void Proto_upgrade()
	{
		int levelOri = Model.CurrentEquip.level;
		CharacterAttribute attrOri = Singleton<EquipManager>.Get().GetWeaponAttribute(Model.CurrentEquip.itemId);
		Singleton<EquipManager>.Get().UpgradeEquip(Model.CurrentEquip.itemId, Model.SelectItemList, (ProtoData_UseItem[] _, ProtoData_Item[] resetItems) =>
		{
			if (levelOri < Model.CurrentEquip.level)
			{
				int level = Model.CurrentEquip.level;
				CharacterAttribute weaponAttribute = Singleton<EquipManager>.Get().GetWeaponAttribute(Model.CurrentEquip.itemId);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_UpgradeResult });
				Singleton<SignalManager>.Get().Find<Signal_Flush_UpgradeResult_RefreshLevel>()?.Invoke(levelOri, level);
				Singleton<SignalManager>.Get().Find<Signal_Flush_UpgradeResult_RefreshAttr>()?.Invoke(attrOri, weaponAttribute);
			}
			Model.SelectItemList.Clear();
			Model.RefreshItemListData();
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateItemList>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_UI__EquipUpgrade_Upgrade>()?.Invoke();
			CharacterAttribute weaponAttribute2 = Singleton<EquipManager>.Get().GetWeaponAttribute(Model.CurrentEquip.itemId);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateAttrOri>()?.Invoke(weaponAttribute2);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateAttrAft>()?.Invoke(weaponAttribute2, weaponAttribute2);
			FlushData_RefreshWeaponLevelState();
			FlushData_RefreshEquipUpgradeSelect();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreLevelUpRed>()?.Invoke();
		}, () =>
		{
			UnityEngine.Debug.Log($"Upgrade Equip Fail :: Item --> {Model.CurrentEquip.itemId}");
		});
	}

	public void RP_UpgradeEquipLevel(long itemId, List<VecLongInt> itemList)
	{
		int oriLevel = 1;
		ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
		if (item != null)
		{
			oriLevel = item.level;
		}
		Singleton<EquipManager>.Get().UpgradeEquip(itemId, itemList, (ProtoData_UseItem[] _, ProtoData_Item[] resetItems) =>
		{
			ProtoData_Item item2 = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
			if (item2 != null && oriLevel != item2.level)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipUpgradeResult });
				Singleton<SignalManager>.Get().Find<Signal_UI_EquipUpgradeResult_InitPanel>()?.Invoke(itemId, isBreakUp: false, oriLevel);
			}
			Singleton<SignalManager>.Get().Find<Signal_UIPop_WeaponUpgrade_InitPanel>()?.Invoke(itemId);
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_UI__EquipUpgrade_Upgrade>()?.Invoke();
			Singleton<RedManager>.Get().UpdateAllCharacterCoreLevelUpRed();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreLevelUpRed>()?.Invoke();
		}, () =>
		{
			UnityEngine.Debug.Log($"Upgrade Equip Fail :: Item --> {Model.CurrentEquip.itemId}");
		});
	}

	public void RP_QuickSelect()
	{
		EquipUpgradeModel bindModel = GetBindModel();
		ProtoData_Item currentEquip = bindModel.CurrentEquip;
		if (currentEquip == null)
		{
			return;
		}
		int weaponNeedExp = GetWeaponNeedExp(currentEquip);
		if (GetSelectItemExp() >= weaponNeedExp)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("CS_AutoExportText0"),
				string.Empty
			});
			return;
		}
		List<VecLongInt> quickSelectList = GetQuickSelectList(bindModel.DataList, weaponNeedExp);
		if (quickSelectList != null)
		{
			for (int i = 0; i < quickSelectList.Count; i++)
			{
				if (quickSelectList.get_Item(i).y > 0)
				{
					bindModel.AddRange(quickSelectList);
				}
			}
		}
		FlushData_RefreshEquipUpgradeSelect();
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateItemList>()?.Invoke();
	}

	private void CallBack_RefreshEquip(GameData_CharacterPlayer buddyData)
	{
		if (buddyData != null)
		{
			Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(buddyData.ID);
			if (buddy != null)
			{
				long in_itemId = buddy.EquipWear[EnumEquipSlot.Weapon];
				Model.CurrentEquip = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(in_itemId);
			}
			Model.SelectItemList.Clear();
			Model.RefreshItemListData();
			FlushData_RefreshWeaponBaseData();
			FlushData_RefreshWeaponAttrCurrent();
			FlushData_RefreshWeaponBreak();
			FlushData_RefreshWeaponLevelState();
			FlushData_RefreshEquipUpgradeSelect();
		}
	}

	private void CallBack_EquipUpgradeClickWeapon(int index)
	{
		EquipUpgradeModel bindModel = GetBindModel();
		ProtoData_Item currentEquip = bindModel.CurrentEquip;
		if (index >= bindModel.DataList.Count)
		{
			return;
		}
		IDynamicData dynamicData = bindModel.DataList.get_Item(index);
		if (dynamicData.GetDataType() != DyncDataType.Item)
		{
			return;
		}
		CompItemData compItemData = (CompItemData)(object)dynamicData;
		if (!compItemData.Valid() || bindModel.IsMax(compItemData.Proto.itemId))
		{
			return;
		}
		if (compItemData.Proto.locked == 1)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LockTip,
				string.Empty
			});
			return;
		}
		int selectItemExp = GetSelectItemExp();
		int weaponNeedExp = GetWeaponNeedExp(currentEquip);
		if (selectItemExp >= weaponNeedExp)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("CS_AutoExportText0"),
				string.Empty
			});
		}
		else
		{
			bindModel.AddItem(compItemData.Proto.itemId, 1);
			FlushData_RefreshEquipUpgradeSelect();
		}
	}

	private void CallBack_EquipUpgradeReduceItem(int index)
	{
		EquipUpgradeModel bindModel = GetBindModel();
		if (index < bindModel.DataList.Count)
		{
			CompItemData compItemData = (CompItemData)(object)bindModel.DataList.get_Item(index);
			if (compItemData.Valid())
			{
				bindModel.ReduceItem(compItemData.Proto.itemId);
				FlushData_RefreshEquipUpgradeSelect();
			}
		}
	}

	private void CallBack_SorterClick(List<SortType> sort, SortOrder order)
	{
		GetBindModel().RefreshSorter(sort, order);
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateItemList>()?.Invoke();
	}

	private void FlushData_RefreshWeaponBaseData()
	{
		CompWeaponData weaponData = new CompWeaponData(Model.CurrentEquip);
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateBaseData>()?.Invoke(weaponData);
	}

	private void FlushData_RefreshWeaponAttrCurrent()
	{
		if (Model.CurrentEquip != null)
		{
			CharacterAttribute weaponAttribute = Singleton<EquipManager>.Get().GetWeaponAttribute(Model.CurrentEquip.itemId);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateAttrOri>()?.Invoke(weaponAttribute);
		}
	}

	private void FlushData_RefreshWeaponLevelState()
	{
		if (Model.CurrentEquip != null)
		{
			EnumEquipProcess equipLevelProcess = Singleton<EquipManager>.Get().GetEquipLevelProcess(Model.CurrentEquip.itemId, out var _, out var _);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateLevelState>()?.Invoke(equipLevelProcess);
		}
	}

	private void FlushData_RefreshEquipUpgradeSelect()
	{
		ProtoData_Item currentEquip = Model.CurrentEquip;
		if (currentEquip == null)
		{
			return;
		}
		int selectItemExp = GetSelectItemExp();
		int num = currentEquip.level;
		GameData_EquipLevel equipLevelData = DataMisc.GetEquipLevelData(currentEquip.cItemId, num);
		GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(currentEquip.cItemId, currentEquip.level_break);
		if (equipLevelData == null || equipLevelLimit == null)
		{
			return;
		}
		int num2 = equipLevelData.needExp - currentEquip.curexp;
		int num3 = 0;
		while (selectItemExp >= num2 && num < equipLevelLimit.levelLimit)
		{
			equipLevelData = DataMisc.GetEquipLevelData(currentEquip.cItemId, num + 1);
			if (equipLevelData == null)
			{
				break;
			}
			num3 = num2;
			num2 += equipLevelData.needExp;
			num++;
		}
		CharacterAttribute weaponAttribute = Singleton<EquipManager>.Get().GetWeaponAttribute(currentEquip.itemId);
		CharacterAttribute weaponAttribute2 = Singleton<EquipManager>.Get().GetWeaponAttribute(currentEquip.itemId, num - currentEquip.level);
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateExp>()?.Invoke(currentEquip.curexp, selectItemExp - num3, equipLevelData.needExp, currentEquip.level, num, equipLevelLimit.levelLimit);
		_isMax = equipLevelLimit.levelLimit == num;
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateAttrAft>()?.Invoke(weaponAttribute, weaponAttribute2);
		if (currentEquip.level < equipLevelLimit.levelLimit)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateConsumData>()?.Invoke(GetCostCoin());
			return;
		}
		string[] array = equipLevelLimit.useItem.Split('|');
		if (array == null || array.Length == 0 || string.IsNullOrEmpty(array[0]))
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(';');
			if (array2 == null || array2.Length < 2)
			{
				continue;
			}
			int num4 = Convert.ToInt32(array2[0]);
			int count = Convert.ToInt32(array2[1]);
			if (num4 == GlobalConfig.ITEM_CSV_ID_GOLD)
			{
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(num4);
				if (data != null)
				{
					Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateConsumData>()?.Invoke(new VectItemInt(data, count));
					break;
				}
			}
		}
	}

	private void FlushData_RefreshWeaponBreak()
	{
		if (Model.CurrentEquip != null)
		{
			GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(Model.CurrentEquip.cItemId, Model.CurrentEquip.level_break);
			GameData_EquipLevelBreak equipLevelLimit2 = DataMisc.GetEquipLevelLimit(Model.CurrentEquip.cItemId, Model.CurrentEquip.level_break + 1);
			if (equipLevelLimit != null && equipLevelLimit2 != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateLevelOri>()?.Invoke(equipLevelLimit.levelLimit, equipLevelLimit.levelLimit);
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateLevelAft>()?.Invoke(equipLevelLimit.levelLimit, equipLevelLimit2.levelLimit);
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipUpgrade_UpdateBreakItemList>()?.Invoke(equipLevelLimit);
			}
		}
	}

	private int GetWeaponNeedExp(ProtoData_Item weaponData)
	{
		if (weaponData == null)
		{
			return 0;
		}
		int num = 0;
		GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(weaponData.cItemId, weaponData.level_break);
		if (equipLevelLimit != null)
		{
			for (int i = weaponData.level; i < equipLevelLimit.levelLimit; i++)
			{
				GameData_EquipLevel equipLevelData = DataMisc.GetEquipLevelData(weaponData.cItemId, i);
				if (equipLevelData != null)
				{
					num += equipLevelData.needExp;
				}
			}
		}
		return num - weaponData.curexp;
	}

	private VectItemInt GetCostCoin()
	{
		int num = 0;
		VectItemInt vectItemInt = new VectItemInt(Singleton<DataHub>.Get().GetData<GameData_Item>(GlobalConfig.ITEM_CSV_ID_GOLD), 0);
		for (int i = 0; i < Model.SelectItemList.Count; i++)
		{
			ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(Model.SelectItemList.get_Item(i).x);
			if (item == null)
			{
				continue;
			}
			num += Model.SelectItemList.get_Item(i).y;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(item.cItemId);
			if (data == null || data.itemType != 22)
			{
				continue;
			}
			GameData_ItemEffect data2 = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(item.cItemId);
			if (data2 == null)
			{
				continue;
			}
			List<Vector4> showItemsByString = DataMisc.GetShowItemsByString(data2.costItem);
			if (showItemsByString.Count != 0)
			{
				GameData_Item data3 = Singleton<DataHub>.Get().GetData<GameData_Item>((int)showItemsByString.get_Item(0).x);
				if (data3 != null && data3.itemType == 2)
				{
					vectItemInt.count += (int)showItemsByString.get_Item(0).y * Model.SelectItemList.get_Item(i).y;
				}
			}
		}
		return vectItemInt;
	}

	private int GetSelectItemExp()
	{
		int num = 0;
		List<VecLongInt> selectItemList = GetBindModel().SelectItemList;
		for (int i = 0; i < selectItemList.Count; i++)
		{
			if (selectItemList.get_Item(i).y <= 0)
			{
				continue;
			}
			ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(selectItemList.get_Item(i).x);
			if (item == null)
			{
				continue;
			}
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(item.cItemId);
			if (data == null)
			{
				continue;
			}
			if (data.itemType == 22)
			{
				GameData_ItemEffect data2 = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(item.cItemId);
				if (data2 != null)
				{
					num += data2.value * selectItemList.get_Item(i).y;
				}
			}
			else if (data.itemType == 101)
			{
				GameData_EquipLevel equipLevelData = DataMisc.GetEquipLevelData(item.cItemId, item.level);
				if (equipLevelData != null)
				{
					num += equipLevelData.offerExp * selectItemList.get_Item(i).y;
				}
			}
		}
		return num;
	}

	private List<VecLongInt> GetQuickSelectList(List<IDynamicData> listData, int expNeed)
	{
		if (listData == null || expNeed <= 0)
		{
			return null;
		}
		List<CompItemData> list = new List<CompItemData>();
		List<CompWeaponData> list2 = new List<CompWeaponData>();
		for (int i = 0; i < listData.Count; i++)
		{
			if (listData.get_Item(i).GetDataType() == DyncDataType.Item)
			{
				CompItemData item = (CompItemData)(object)listData.get_Item(i);
				if (!item.Valid() || item.Proto.locked == 1)
				{
					continue;
				}
				GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(item.Proto.cItemId);
				bool flag = true;
				for (int j = 0; j < list.Count; j++)
				{
					if (Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(list.get_Item(j).Proto.cItemId).value < data.value)
					{
						list.Insert(j, item);
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list.Add(item);
				}
			}
			else
			{
				if (listData.get_Item(i).GetDataType() != DyncDataType.Weapon)
				{
					continue;
				}
				CompWeaponData item2 = (CompWeaponData)(object)listData.get_Item(i);
				if (item2.Wear != null || item2.Proto.level > 1 || item2.Proto.awake > 1 || item2.Proto.locked > 0)
				{
					continue;
				}
				GameData_EquipLevel equipLevelData = DataMisc.GetEquipLevelData(item2.Proto.cItemId, item2.Proto.level);
				bool flag2 = true;
				for (int k = 0; k < list2.Count; k++)
				{
					if (DataMisc.GetEquipLevelData(list2.get_Item(k).Proto.cItemId, list2.get_Item(k).Proto.level).offerExp < equipLevelData.offerExp)
					{
						list2.Insert(k, item2);
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					list2.Add(item2);
				}
			}
		}
		int num = 0;
		int num2 = expNeed;
		List<VecLongInt> list3 = new List<VecLongInt>();
		List<VecLongInt> list4 = new List<VecLongInt>();
		for (int l = 0; l < list.Count; l++)
		{
			CompItemData compItemData = list.get_Item(l);
			GameData_ItemEffect data2 = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(compItemData.Proto.cItemId);
			num += data2.value * compItemData.Proto.itemNum;
			list3.Add(new VecLongInt(compItemData.Proto.itemId, compItemData.Proto.itemNum));
		}
		if (num > num2)
		{
			num = 0;
			for (int m = 0; m < list.Count; m++)
			{
				GameData_ItemEffect data3 = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(list.get_Item(m).Proto.cItemId);
				int num3 = num2 / data3.value;
				if (num3 > list.get_Item(m).Proto.itemNum)
				{
					num3 = list.get_Item(m).Proto.itemNum;
				}
				num += num3 * data3.value;
				list3.get_Item(m).y = num3;
				num2 = Mathf.Max(0, num2 - num3 * data3.value);
			}
			if (num2 > 0)
			{
				for (int num4 = list.Count - 1; num4 >= 0; num4--)
				{
					GameData_ItemEffect data4 = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(list.get_Item(num4).Proto.cItemId);
					if (list3.get_Item(num4).y < list.get_Item(num4).Proto.itemNum)
					{
						num += data4.value;
						list3.get_Item(num4).y++;
						break;
					}
					num -= data4.value * list3.get_Item(num4).y;
					list3.get_Item(num4).y = 0;
				}
			}
		}
		else
		{
			num2 = expNeed - num;
			num = 0;
			for (int n = 0; n < list2.Count; n++)
			{
				CompWeaponData compWeaponData = list2.get_Item(n);
				GameData_EquipLevel equipLevelData2 = DataMisc.GetEquipLevelData(compWeaponData.Proto.cItemId, compWeaponData.Proto.level);
				num += equipLevelData2.offerExp;
				list4.Add(new VecLongInt(compWeaponData.Proto.itemId, compWeaponData.Proto.itemNum));
			}
			if (num > num2)
			{
				num = 0;
				for (int num5 = 0; num5 < list2.Count; num5++)
				{
					GameData_EquipLevel equipLevelData3 = DataMisc.GetEquipLevelData(list2.get_Item(num5).Proto.cItemId, list2.get_Item(num5).Proto.level);
					int num6 = 0;
					if (num2 > equipLevelData3.offerExp)
					{
						num6 = 1;
					}
					num += equipLevelData3.offerExp * num6;
					list4.get_Item(num5).y = num6;
					num2 -= equipLevelData3.offerExp * num6;
				}
				if (num2 > 0)
				{
					for (int num7 = list2.Count - 1; num7 >= 0; num7--)
					{
						GameData_EquipLevel equipLevelData4 = DataMisc.GetEquipLevelData(list2.get_Item(num7).Proto.cItemId, list2.get_Item(num7).Proto.level);
						if (list2.get_Item(num7).Proto.itemNum < list4.get_Item(num7).y + 1)
						{
							num += equipLevelData4.offerExp;
							list4.get_Item(num7).y = list4.get_Item(num7).y + 1;
						}
						else
						{
							num -= equipLevelData4.offerExp * list4.get_Item(num7).y;
							list4.get_Item(num7).y = 0;
						}
					}
				}
			}
		}
		list3.AddRange(list4);
		return list3;
	}

	private bool CheckLevelBreakCost()
	{
		if (Model.CurrentEquip == null)
		{
			return false;
		}
		GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(Model.CurrentEquip.cItemId, Model.CurrentEquip.level_break);
		if (equipLevelLimit == null)
		{
			return false;
		}
		string[] array = equipLevelLimit.useItem.Split('|');
		if (array == null || array.Length == 0 || string.IsNullOrEmpty(array[0]))
		{
			return false;
		}
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(';');
			if (array2 != null && array2.Length >= 2)
			{
				int in_csvId = Convert.ToInt32(array2[0]);
				int num = Convert.ToInt32(array2[1]);
				if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(in_csvId) < num)
				{
					return false;
				}
			}
		}
		return true;
	}
}
