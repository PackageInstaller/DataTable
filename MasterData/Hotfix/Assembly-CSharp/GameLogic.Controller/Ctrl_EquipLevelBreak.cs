using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_EquipLevelBreak : UIController<EquipLevelBreakModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_GetEquipLevelBreakData()
	{
		ProtoData_Item currentEquip = GetBindModel().CurrentEquip;
		if (currentEquip == null)
		{
			return;
		}
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(currentEquip.cItemId);
		if (data != null)
		{
			new CompItemData(currentEquip, data, callSell: false);
		}
		GameData_EquipLevel levelData;
		GameData_EquipLevelBreak breakData;
		switch (Singleton<EquipManager>.Get().GetEquipLevelProcess(currentEquip.itemId, out levelData, out breakData))
		{
		case EnumEquipProcess.Null:
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipPromote_UpdateRankData>()?.Invoke(currentEquip, null, null);
			break;
		case EnumEquipProcess.Peak:
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipPromote_UpdateRankData>()?.Invoke(currentEquip, breakData, null);
			break;
		default:
		{
			GameData_EquipAwake equipAwakeData = DataMisc.GetEquipAwakeData(currentEquip.cItemId, currentEquip.level_break + 1);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipPromote_UpdateRankData>()?.Invoke(currentEquip, breakData, equipAwakeData);
			List<VecInt2> list = GLMisc.ParseConsumItemList(breakData.useItem);
			List<VectItemIntInt> list2 = new List<VectItemIntInt>();
			VectItemInt coin = null;
			for (int i = 0; i < list.Count; i++)
			{
				GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(list.get_Item(i).x);
				if (data2 == null)
				{
					continue;
				}
				if (data2.itemType == 2)
				{
					coin = new VectItemInt(data2, list.get_Item(i).y);
					continue;
				}
				ProtoData_Item itemOfCsvId = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfCsvId(data2.ID);
				int own = 0;
				if (itemOfCsvId != null)
				{
					own = itemOfCsvId.itemNum;
				}
				list2.Add(new VectItemIntInt(data2, own, list.get_Item(i).y));
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipPromote_UpdateRankCoinConsumData>()?.Invoke(coin);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipPromote_UpdateRankItemConsumData>()?.Invoke(list2);
			break;
		}
		}
		Singleton<EquipManager>.Get().GetWeaponAttribute(currentEquip.itemId);
		Singleton<EquipManager>.Get().GetWeaponAttribute(currentEquip.itemId);
	}

	public void RP_LevelBreak()
	{
		EquipLevelBreakModel model = GetBindModel();
		if (model.CurrentEquip == null)
		{
			return;
		}
		int level_break = Model.CurrentEquip.level_break;
		GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(Model.CurrentEquip.cItemId, level_break);
		if (Singleton<PlayerManager>.Get().Master.Level < equipLevelLimit.playerLevel)
		{
			CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Break_PlayerLevel"), equipLevelLimit.playerLevel));
			return;
		}
		Singleton<EquipManager>.Get().OverstepEquip(model.CurrentEquip.itemId, () =>
		{
		}, () =>
		{
			UnityEngine.Debug.LogError($"Overstep Equip Fail :: Item --> {model.CurrentEquip.itemId}");
		});
	}

	private void FlushData_RefreshEquipWearBaseInfo(bool isWear, ProtoData_Item protoData, Character current)
	{
		if (protoData == null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_IsEmpty>()?.Invoke(none: true);
			return;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_IsEmpty>()?.Invoke(none: false);
		Singleton<EquipManager>.Get().GetWeaponAttribute(protoData.itemId);
		CompWeaponData weaponData = new CompWeaponData(protoData);
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateBaseData>()?.Invoke(weaponData);
		EquipWearModel model = Singleton<DataModelManager>.Get().GetModel<EquipWearModel>();
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_UpdateSkillData>()?.Invoke(weaponData, model.CurrentBuddy);
	}
}
