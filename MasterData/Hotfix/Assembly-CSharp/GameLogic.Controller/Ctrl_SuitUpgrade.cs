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

public class Ctrl_SuitUpgrade : UIController<SuitUpgradeModel>
{
	private bool isMax;

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SuitUpgrade_ConfirmMerge>(CallBack_ConfirmMerge);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SuitUpgrade_ConfirmSelect>(CallBack_ConfirmSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SuitMerge_OpenSelect>(CallBack_OpenMergeSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SuitUpgrade_SetStageSelect>(CallBack_SetStageSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Suit_RefreshDiscard>(CallBack_RefreshDiscard);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SuitUpgrade_ConfirmMerge>(CallBack_ConfirmMerge);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SuitUpgrade_ConfirmSelect>(CallBack_ConfirmSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SuitMerge_OpenSelect>(CallBack_OpenMergeSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SuitUpgrade_SetStageSelect>(CallBack_SetStageSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Suit_RefreshDiscard>(CallBack_RefreshDiscard);
	}

	public void RP_RequestData()
	{
		if (Model.CurrentSuit.Valid())
		{
			RP_SwitchPage(0);
			FlushData_RefreshSuitInfo();
			FlushData_RefreshSelectMode();
			FlushData_RefreshSelectData(resetPanel: true);
			FlushData_RefreshMergeData();
			FlushData_RefreshSuitGroupEffect();
		}
	}

	public void RP_SwitchPage(int page)
	{
		Model.CurrentPage = page;
		Model.ClearCache();
		Model.UpdateSuitDataList();
		int attr = Model.CurrentSuit.Proto.attr;
		int level = Model.CurrentSuit.Proto.level;
		int rare = Model.CurrentSuit.Item.rare;
		VecInt2 suitMainAttribute = Singleton<EquipManager>.Get().GetSuitMainAttribute(attr, level, rare);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_UpdateMainAttr>()?.Invoke(suitMainAttribute, suitMainAttribute);
		if (page == 0)
		{
			FlushData_RefreshSelectData(resetPanel: true);
		}
		else
		{
			FlushData_RefreshMergeData();
		}
	}

	public void RP_QuickSelect()
	{
		List<IDynamicData> suitList = Model.SuitList;
		if (suitList == null || suitList.Count == 0)
		{
			return;
		}
		int levelMax = 0;
		if (!PlayerPrefs.HasKey(UI_SuitUpgrade.SUIT_STAGE_SELECT) || PlayerPrefs.GetInt(UI_SuitUpgrade.SUIT_STAGE_SELECT) == 1)
		{
			int level = Model.CurrentSuit.Proto.level;
			string[] array = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_UP_LEVEL).Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					int.TryParse(array[i], out var result);
					if (level < result)
					{
						levelMax = result;
						break;
					}
				}
			}
		}
		int expReachLevelLimit = GetExpReachLevelLimit(Model.CurrentSuit.Proto.cItemId, Model.CurrentSuit.Proto.level, Model.CurrentSuit.Proto.curexp, levelMax);
		if (expReachLevelLimit == 0)
		{
			CommonUI.ShowFloatText(Localization.Get("UI_ExpFull"));
			return;
		}
		List<VecLongInt> quickSelectList = GetQuickSelectList(suitList, expReachLevelLimit);
		if (quickSelectList != null)
		{
			Model.AddRange(quickSelectList);
		}
		Model.ConfirmSelect();
		FlushData_RefreshSelectData(resetPanel: true);
	}

	public void RP_CancelSelect()
	{
		Model.ClearCache();
		FlushData_RefreshSelectData(resetPanel: true);
	}

	public void RP_CancelSelectOne(long itemId)
	{
		Model.ClearCacheOne(itemId);
		FlushData_RefreshSelectData(resetPanel: false);
	}

	public void RP_Upgrade()
	{
		if (Model.CurrentSuit.Valid())
		{
			if (Model.GetConfirmedItemCount() == 0)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.MaterialEmpty2,
					string.Empty
				});
			}
			else if (Model.Coin.count > Singleton<PlayerManager>.Get().Master.Gold)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.GoldNotEnough,
					string.Empty
				});
			}
			else
			{
				Upgrade();
			}
		}
	}

	private void Upgrade()
	{
		ProtoData_Item suitOri = new ProtoData_Item(Model.CurrentSuit.Proto);
		Singleton<EquipManager>.Get().UpgradeEquip(Model.CurrentSuit.Proto.itemId, Model.ConfirmedSelect, (ProtoData_UseItem[] useItem, ProtoData_Item[] resetItems) =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_UpdateBaseInfo>()?.Invoke(Model.CurrentSuit);
			Model.ConfirmedSelect.Clear();
			Model.UpdateSuitDataList();
			Model.UpdateCurrentSuit(Model.CurrentSuit.Proto.itemId);
			FlushData_RefreshSelectData(resetPanel: true);
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_PromoteSuccess>()?.Invoke(Model.CurrentSuit.Proto.itemId);
			if (Model.CurrentSuit.Proto != null && suitOri != null && suitOri.level < Model.CurrentSuit.Proto.level && !isMax)
			{
				Singleton<SignalManager>.Get().Find<Signal_UI__TipUpgradeResult>()?.Invoke(suitOri, Model.CurrentSuit.Proto);
			}
			Singleton<RedManager>.Get().UpdateAllCharacterSuitReplaceRed();
			if (Model.CurrentSuit.Valid() && suitOri != null)
			{
				SSReport.SuitUpgrade(Model.CurrentSuit, suitOri.level, Model.CurrentSuit.Proto.level, useItem);
			}
		}, () =>
		{
			UnityEngine.Debug.LogError($"Upgrade Equip Fail :: Item --> {Model.CurrentSuit.Proto.itemId}");
		});
	}

	public void RP_Merge()
	{
		if (!Model.CurrentSuit.Valid())
		{
			return;
		}
		if (!Singleton<EquipManager>.Get().CheckSuitEmptyEntry(Model.CurrentSuit.Proto.entrys, Model.CurrentSuit.Rarity))
		{
			CommonUI.ShowFloatText(Localization.Get("UI_SuitMerge_Full"));
			return;
		}
		CompSuitData confirmedMerge = Model.ConfirmedMerge;
		if (!confirmedMerge.Valid())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.MaterialEmpty2,
				string.Empty
			});
			return;
		}
		List<VecInt2> oldAttrs = Singleton<EquipManager>.Get().GetSuitExtraAttribute(Model.CurrentSuit.Proto.entrys);
		Singleton<EquipManager>.Get().MergeSuit(Model.CurrentSuit.Proto.itemId, confirmedMerge.Proto.itemId, (ProtoData_Equip__SuitReroll result) =>
		{
			List<VecInt2> suitExtraAttribute = Singleton<EquipManager>.Get().GetSuitExtraAttribute(Model.CurrentSuit.Proto.entrys);
			Singleton<TipsManager>.Get().MergeSuccessful(oldAttrs, suitExtraAttribute);
			Model.ClearCache();
			Model.UpdateSuitDataList();
			FlushData_RefreshMergeData();
			FlushData_RefreshSelectData(resetPanel: true);
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_PromoteSuccess>()?.Invoke(Model.CurrentSuit.Proto.itemId);
		}, (ProtoData_Equip__SuitReroll result) =>
		{
			UnityEngine.Debug.LogError("Merge Suit Fail");
		});
	}

	public void RP_Lock()
	{
		CompSuitData suit = Model.CurrentSuit;
		if (!suit.Valid())
		{
			return;
		}
		if (suit.Proto.locked == 1)
		{
			Singleton<EquipManager>.Get().UnlockEquip(suit.Proto.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Suit_RefreshLock>()?.Invoke(suit);
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_RefreshLock>()?.Invoke(suit.Proto.locked == 1);
			}, () =>
			{
				UnityEngine.Debug.LogError($"Unlock Suit Fail :: Item --> {suit.Proto.itemId}");
			});
		}
		else
		{
			Singleton<EquipManager>.Get().LockEquip(suit.Proto.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Suit_RefreshLock>()?.Invoke(suit);
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_RefreshLock>()?.Invoke(suit.Proto.locked == 1);
			}, () =>
			{
				UnityEngine.Debug.LogError($"Lock Suit Fail :: Item --> {suit.Proto.itemId}");
			});
		}
	}

	public void RP_Discard()
	{
		CompSuitData suit = Model.CurrentSuit;
		if (suit.Valid())
		{
			long itemId = suit.Proto.itemId;
			bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(itemId);
			Singleton<EquipManager>.Get().SetDiscardFlag(suit.Proto.itemId, !discardFlag, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Suit_RefreshDiscard>()?.Invoke(suit);
			});
		}
	}

	public void RP_SetFilter()
	{
	}

	public void RP_OpenStageSelect()
	{
		bool open = !PlayerPrefs.HasKey(UI_SuitUpgrade.SUIT_STAGE_SELECT) || PlayerPrefs.GetInt(UI_SuitUpgrade.SUIT_STAGE_SELECT) == 1;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_StageSelect });
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_RefreshPopStageSelect>()?.Invoke(open);
	}

	public void RP_SetOneKeyFilter(int index)
	{
		Model.OneKeyFilter = index;
	}

	public int RP_GetMaxLevel()
	{
		int result = 0;
		if (Model.CurrentSuit.Valid())
		{
			result = DataMisc.GetSuitMaxLevel(Model.CurrentSuit.Item.rare);
		}
		return result;
	}

	private void CallBack_ConfirmSelect()
	{
		FlushData_RefreshSelectData(resetPanel: true);
	}

	private void CallBack_ConfirmMerge()
	{
		FlushData_RefreshMergeData();
	}

	private void CallBack_OpenMergeSelect()
	{
		if (!Singleton<EquipManager>.Get().CheckSuitEmptyEntry(Model.CurrentSuit.Proto.entrys, Model.CurrentSuit.Rarity))
		{
			CommonUI.ShowFloatText(Localization.Get("UI_SuitMerge_Full"));
		}
		else if (MonoSingleton<UIMgr>.Valid())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SuitMergeSelect });
		}
	}

	private void CallBack_SetStageSelect(bool open)
	{
		PlayerPrefs.SetInt(UI_SuitUpgrade.SUIT_STAGE_SELECT, open ? 1 : 0);
		FlushData_RefreshSelectMode();
	}

	private void CallBack_RefreshDiscard(CompSuitData suit)
	{
		if (suit.Valid() && Model.CurrentSuit.Valid())
		{
			long itemId = suit.Proto.itemId;
			if (Model.CurrentSuit.Proto.itemId == itemId)
			{
				bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(itemId);
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_RefreshDiscard>()?.Invoke(discardFlag);
			}
		}
	}

	private void FlushData_RefreshSuitInfo()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_UpdateBaseInfo>()?.Invoke(Model.CurrentSuit);
	}

	private void FlushData_RefreshSelectMode()
	{
		bool open = !PlayerPrefs.HasKey(UI_SuitUpgrade.SUIT_STAGE_SELECT) || PlayerPrefs.GetInt(UI_SuitUpgrade.SUIT_STAGE_SELECT) == 1;
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_RefreshStageSelect>()?.Invoke(open);
	}

	private void FlushData_RefreshSuitGroupEffect()
	{
		if (Model.CurrentSuit.Valid())
		{
			CompSuitGroupData comGroup = new CompSuitGroupData(Model.CurrentSuit.Group, 0, 0);
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_UpdateGroupEffect>()?.Invoke(comGroup);
		}
	}

	private void FlushData_RefreshMergeData()
	{
		CompSuitData currentSuit = Model.CurrentSuit;
		CompSuitData confirmedMerge = Model.ConfirmedMerge;
		bool full = !Singleton<EquipManager>.Get().CheckSuitEmptyEntry(currentSuit.Proto.entrys, currentSuit.Rarity);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_UpdateSelectData>()?.Invoke(confirmedMerge, full);
	}

	private void FlushData_RefreshSelectData(bool resetPanel)
	{
		CompSuitData currentSuit = Model.CurrentSuit;
		int num = 0;
		Model.Coin.count = 0;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(GlobalConfig.ITEM_CSV_ID_GOLD);
		Model.Coin.item = data;
		List<IDynamicData> list = new List<IDynamicData>();
		for (int i = 0; i < Model.ConfirmedSelect.Count; i++)
		{
			if (Model.ConfirmedSelect.get_Item(i).x <= 0 || Model.ConfirmedSelect.get_Item(i).y <= 0)
			{
				continue;
			}
			ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(Model.ConfirmedSelect.get_Item(i).x);
			if (item == null)
			{
				continue;
			}
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(item.cItemId);
			if (data2 == null)
			{
				continue;
			}
			if (data2.itemType == 24)
			{
				CompItemData compItemData = new CompItemData(item);
				if (compItemData.Valid())
				{
					compItemData.Select = Model.GetSelectItemCount(item.itemId);
					list.Add(compItemData);
				}
			}
			else if (data2.itemType == 103)
			{
				CompSuitData compSuitData = new CompSuitData(item);
				if (compSuitData.Valid())
				{
					list.Add(compSuitData);
				}
			}
		}
		for (int j = 0; j < Model.ConfirmedSelect.Count; j++)
		{
			if (Model.ConfirmedSelect.get_Item(j).x > 0 && Model.ConfirmedSelect.get_Item(j).y > 0)
			{
				num += Model.ConfirmedSelect.get_Item(j).y;
			}
		}
		int selectItemExp = GetSelectItemExp();
		float num2 = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_EXP_CONVERT_GOLD_SUIT);
		Model.Coin.count = (int)((float)selectItemExp * num2);
		int num3 = currentSuit.Proto.level;
		int suitMaxLevel = DataMisc.GetSuitMaxLevel(currentSuit.Item.rare);
		GameData_EquipSuitLevel equipSuitLevelData = DataMisc.GetEquipSuitLevelData(currentSuit.Item.rare, num3);
		int num4 = equipSuitLevelData.needExp;
		int num5 = selectItemExp + currentSuit.Proto.curexp;
		int num6 = 0;
		while (num5 >= num4)
		{
			equipSuitLevelData = DataMisc.GetEquipSuitLevelData(currentSuit.Item.rare, num3 + 1);
			if (equipSuitLevelData == null)
			{
				break;
			}
			num6 = num4;
			num4 += equipSuitLevelData.needExp;
			num3++;
		}
		List<VecInt2> suitExtraAttribute = Singleton<EquipManager>.Get().GetSuitExtraAttribute(currentSuit.Proto.entrys, currentSuit.Rarity, currentSuit.Proto.level, num3 - currentSuit.Proto.level);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_UpdateExtraAttr>()?.Invoke(suitExtraAttribute, currentSuit.Proto.entrys_echo, currentSuit.Rarity);
		VecInt2 suitMainAttribute = Singleton<EquipManager>.Get().GetSuitMainAttribute(currentSuit.Proto.attr, currentSuit.Proto.level, currentSuit.Rarity);
		VecInt2 suitMainAttribute2 = Singleton<EquipManager>.Get().GetSuitMainAttribute(currentSuit.Proto.attr, num3, currentSuit.Rarity);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_UpdateMainAttr>()?.Invoke(suitMainAttribute, suitMainAttribute2);
		GameData_EquipSuitLevel equipSuitLevelData2 = DataMisc.GetEquipSuitLevelData(currentSuit.Item.rare, num3);
		_ = equipSuitLevelData2.needExp;
		int cutFadeExp = GetCutFadeExp(num5, currentSuit.Proto.level, currentSuit.Item.rare);
		float fill = (float)(num5 - num6) / (float)(equipSuitLevelData2?.needExp ?? num6);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_UpdateExp>()?.Invoke(currentSuit.Proto.curexp, fill, selectItemExp, currentSuit.Level.needExp, currentSuit.Proto.level, num3, suitMaxLevel);
		isMax = false;
		if (num3 == RP_GetMaxLevel())
		{
			GameData_EquipSuitLevel equipSuitLevelData3 = DataMisc.GetEquipSuitLevelData(currentSuit.Item.rare, num3 - 1);
			if (equipSuitLevelData3 != null)
			{
				if (cutFadeExp > 0)
				{
					isMax = true;
				}
				int needExp = equipSuitLevelData3.needExp;
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_ReUpdateExp>()?.Invoke(needExp, cutFadeExp);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_UpdateConsum>()?.Invoke(num, Model.Coin);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgrade_UpdateUpgradeSelect>()?.Invoke(list, resetPanel);
	}

	private int GetCutFadeExp(int totalExp, int curLevel, int rare)
	{
		int num = 0;
		GameData_EquipSuitLevel equipSuitLevelData = DataMisc.GetEquipSuitLevelData(rare, curLevel);
		GameData_EquipSuitLevel equipSuitLevelData2;
		for (num += equipSuitLevelData.needExp; num < totalExp; num += equipSuitLevelData2.needExp)
		{
			equipSuitLevelData2 = DataMisc.GetEquipSuitLevelData(rare, ++curLevel);
			if (equipSuitLevelData2 == null)
			{
				curLevel--;
				break;
			}
		}
		if (num == totalExp)
		{
			return 0;
		}
		GameData_EquipSuitLevel equipSuitLevelData3 = DataMisc.GetEquipSuitLevelData(rare, curLevel);
		return totalExp + equipSuitLevelData3.needExp - num;
	}

	private int GetSelectItemExp()
	{
		int num = 0;
		List<VecLongInt> confirmedSelect = Model.ConfirmedSelect;
		for (int i = 0; i < confirmedSelect.Count; i++)
		{
			if (confirmedSelect.get_Item(i).y <= 0)
			{
				continue;
			}
			ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(confirmedSelect.get_Item(i).x);
			if (item == null)
			{
				continue;
			}
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(item.cItemId);
			if (data == null)
			{
				continue;
			}
			if (data.itemType == 24)
			{
				GameData_ItemEffect data2 = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(item.cItemId);
				if (data2 != null)
				{
					num += data2.value * confirmedSelect.get_Item(i).y;
				}
			}
			else if (data.itemType == 103)
			{
				GameData_EquipSuitLevel equipSuitLevelData = DataMisc.GetEquipSuitLevelData(data.rare, item.level);
				if (equipSuitLevelData != null)
				{
					num += equipSuitLevelData.offerExp * confirmedSelect.get_Item(i).y;
				}
			}
		}
		return num;
	}

	private int GetExpReachLevelLimit(int cItemId, int level, int curExp, int levelMax)
	{
		int result = 0;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
		if (data != null)
		{
			levelMax = ((levelMax != 0) ? Mathf.Min(DataMisc.GetSuitMaxLevel(data.rare), levelMax) : DataMisc.GetSuitMaxLevel(data.rare));
			result = DataMisc.GetSuitNeedExp(data.rare, level, levelMax);
			result -= curExp;
		}
		return result;
	}

	private List<VecLongInt> GetQuickSelectList(List<IDynamicData> listData, int expNeed)
	{
		if (listData == null || expNeed <= 0)
		{
			return null;
		}
		List<CompItemData> list = new List<CompItemData>();
		List<CompSuitData> list2 = new List<CompSuitData>();
		for (int i = 0; i < listData.Count; i++)
		{
			if (listData.get_Item(i).GetDataType() == DyncDataType.Item)
			{
				CompItemData item = (CompItemData)(object)listData.get_Item(i);
				if (item.Valid() && item.Proto.locked != 1 && item.Item.rare <= Model.OneKeyFilter)
				{
					list.Add(item);
				}
			}
			else if (listData.get_Item(i).GetDataType() == DyncDataType.Suit)
			{
				CompSuitData item2 = (CompSuitData)(object)listData.get_Item(i);
				if (item2.Item.rare <= Model.OneKeyFilter && !(item2.Owner != null) && item2.Proto.level <= 1 && item2.Proto.locked <= 0)
				{
					list2.Add(item2);
				}
			}
		}
		list.Sort((CompItemData x, CompItemData y) => x.Item.rare - y.Item.rare);
		int num = 0;
		int num2 = expNeed;
		int num3 = 0;
		List<VecLongInt> list3 = new List<VecLongInt>();
		List<VecLongInt> list4 = new List<VecLongInt>();
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			if (num3 >= UI_SuitUpgrade.SUIT_UPGRADE_SELECT_MAX)
			{
				break;
			}
			int num5 = 0;
			GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(list.get_Item(num4).Proto.cItemId);
			if (data != null && data.value > 0)
			{
				num5 = (int)Mathf.Ceil((float)num2 / (float)data.value);
			}
			if (num5 > list.get_Item(num4).Proto.itemNum)
			{
				num5 = list.get_Item(num4).Proto.itemNum;
			}
			if (num5 > 0)
			{
				num3++;
				num += num5 * data.value;
				list3.Add(new VecLongInt(list.get_Item(num4).Proto.itemId, num5));
				num2 = Mathf.Max(0, num2 - num5 * data.value);
			}
		}
		if (num2 > 0)
		{
			num = 0;
			list2.Sort((CompSuitData suitX, CompSuitData suitY) =>
			{
				if (suitX.Proto.level != suitY.Proto.level)
				{
					return suitX.Proto.level - suitY.Proto.level;
				}
				if (suitX.Item.rare != suitY.Item.rare)
				{
					return suitX.Item.rare - suitY.Item.rare;
				}
				return (int)((suitX.Proto.cItemId != suitY.Proto.cItemId) ? (suitX.Proto.cItemId - suitY.Proto.cItemId) : (suitX.Proto.itemId - suitY.Proto.itemId));
			});
			for (int num6 = 0; num6 < list2.Count; num6++)
			{
				if (num3 >= UI_SuitUpgrade.SUIT_UPGRADE_SELECT_MAX)
				{
					break;
				}
				CompSuitData compSuitData = list2.get_Item(num6);
				GameData_EquipSuitLevel equipSuitLevelData = DataMisc.GetEquipSuitLevelData(compSuitData.Item.rare, compSuitData.Proto.level);
				num += equipSuitLevelData.offerExp;
				num3++;
				list4.Add(new VecLongInt(compSuitData.Proto.itemId, 1));
				if (num >= num2)
				{
					break;
				}
			}
			for (int num7 = 0; num7 < list4.Count; num7++)
			{
				list3.Add(list4.get_Item(num7));
			}
		}
		return list3;
	}
}
