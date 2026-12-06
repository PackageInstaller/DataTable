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

public class Ctrl_SuitUpgradeSelect : UIController<SuitUpgradeModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SuitUpgrade_ClickItem>(CallBack_ClickSuit);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SuitUpgrade_ReduceSuit>(CallBack_EquipUpgradeReduceSuit);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__SuitMerge_ReduceSuit>(CallBack_EquipMergeReduceSuit);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitPromote_ItemSorterClick>(CallBack_SorterClick);
		Singleton<SignalManager>.Get().Subscribe<Signal_Suit_RefreshDiscard>(CallBack_RefreshDiscard);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SuitUpgrade_ClickItem>(CallBack_ClickSuit);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SuitUpgrade_ReduceSuit>(CallBack_EquipUpgradeReduceSuit);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__SuitMerge_ReduceSuit>(CallBack_EquipMergeReduceSuit);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitPromote_ItemSorterClick>(CallBack_SorterClick);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Suit_RefreshDiscard>(CallBack_RefreshDiscard);
	}

	public void RP_RequestUpgradeData()
	{
		Model.SetSelect(CompSuitData.Default);
		Model.ResetSelect();
		FlushData_RefreshSelectInfo();
		FlushData_RefreshItemList();
		FlushData_RefreshSelectExp();
		FlushData_RefreshSelectCount();
	}

	public void RP_RequestMergeData()
	{
		Model.SetSelect(CompSuitData.Default);
		Model.ResetMerge();
		FlushData_RefreshCurrentInfo();
		FlushData_RefreshMergeList();
		FlushData_RefreshMergeData();
	}

	public void RP_ConfirmSelect()
	{
		Model.ConfirmSelect();
		Model.ReviewSelect();
		Singleton<SignalManager>.Get().Find<Signal_UI__SuitUpgrade_ConfirmSelect>()?.Invoke();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_SuitUpgradeSelect });
	}

	public void RP_ConfirmMerge()
	{
		Model.ConfirmMerge();
		Model.ReviewMerge();
		Singleton<SignalManager>.Get().Find<Signal_UI__SuitUpgrade_ConfirmMerge>()?.Invoke();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_SuitMergeSelect });
	}

	public void RP_BackUpgrade()
	{
		Model.ReviewSelect();
		Singleton<SignalManager>.Get().Find<Signal_UI__SuitUpgrade_ConfirmSelect>()?.Invoke();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_SuitUpgradeSelect });
	}

	public void RP_BackMerge()
	{
		Model.ReviewMerge();
		Singleton<SignalManager>.Get().Find<Signal_UI__SuitUpgrade_ConfirmMerge>()?.Invoke();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_SuitMergeSelect });
	}

	public void RP_OpenUpgradeFilter()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopFilter });
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_InitData>()?.Invoke(Model.UpgradeFilterData);
	}

	public void RP_OpenMergeFilter()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopFilter });
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_InitData>()?.Invoke(Model.MergeFilterData);
	}

	public void RP_SetSortOrder()
	{
		SortType type = Model.ListSortType.get_Item(0);
		SortOrder sortOrder = Model.SortOrder;
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitMergeSelect_SetSortOrder>()?.Invoke(type, sortOrder);
	}

	public void RP_Lock()
	{
		if (!Model.Select.Valid() || Model.Select.GetDataType() != DyncDataType.Suit)
		{
			return;
		}
		CompSuitData suit = (CompSuitData)(object)Model.Select;
		if (!suit.Valid())
		{
			return;
		}
		if (suit.Proto.locked == 1)
		{
			Singleton<EquipManager>.Get().UnlockEquip(suit.Proto.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgradeSelect_UpdateSelectLock>()?.Invoke(suit.Proto.itemId, suit.Proto.locked == 1);
				Singleton<SignalManager>.Get().Find<Signal_Suit_RefreshLock>()?.Invoke(suit);
			}, () =>
			{
				UnityEngine.Debug.LogError($"Unlock Suit Fail :: Item --> {suit.Proto.itemId}");
			});
			return;
		}
		Singleton<EquipManager>.Get().LockEquip(suit.Proto.itemId, () =>
		{
			if (Model.CurrentPage == 0)
			{
				Model.ReduceItem(suit.Proto.itemId);
				FlushData_RefreshSelectExp();
				FlushData_RefreshSelectCount();
			}
			else
			{
				if (Model.MergeSuit.Valid() && Model.MergeSuit.Proto.itemId == suit.Proto.itemId)
				{
					Model.SetMergeSuit(CompSuitData.Default);
				}
				FlushData_RefreshMergeData();
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgradeSelect_UpdateSelectLock>()?.Invoke(suit.Proto.itemId, suit.Proto.locked == 1);
			Singleton<SignalManager>.Get().Find<Signal_Suit_RefreshLock>()?.Invoke(suit);
		}, () =>
		{
			UnityEngine.Debug.LogError($"Lock Suit Fail :: Item --> {suit.Proto.itemId}");
		});
	}

	public void RP_Discard()
	{
		if (!Model.Select.Valid() || Model.Select.GetDataType() != DyncDataType.Suit)
		{
			return;
		}
		CompSuitData suit = (CompSuitData)(object)Model.Select;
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

	public int RP_GetMaxLevel()
	{
		int result = 0;
		if (Model.CurrentSuit.Valid())
		{
			result = DataMisc.GetSuitMaxLevel(Model.CurrentSuit.Item.rare);
		}
		return result;
	}

	private void CallBack_ClickSuit(int index)
	{
		CompSuitData suit = Model.CurrentSuit;
		if (index >= Model.SuitList.Count)
		{
			return;
		}
		IDynamicData dynamicData = Model.SuitList.get_Item(index);
		if (dynamicData.GetDataType() == DyncDataType.Item)
		{
			CompItemData compItemData = (CompItemData)(object)Model.SuitList.get_Item(index);
			if (!compItemData.Valid())
			{
				return;
			}
			Model.SetSelect(compItemData);
			FlushData_RefreshSelectInfo();
			if (!Model.IsMax(compItemData.Proto.itemId))
			{
				int selectItemExp = GetSelectItemExp();
				if (GetExpReachLevelLimit(suit.Proto.cItemId, suit.Proto.level, suit.Proto.curexp + selectItemExp) <= 0)
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
					{
						Name_FloatText.ExpFull,
						string.Empty
					});
				}
				else
				{
					Model.AddItem(compItemData.Proto.itemId, 1);
					FlushData_RefreshSelectExp();
					FlushData_RefreshSelectCount();
				}
			}
		}
		else
		{
			if (dynamicData.GetDataType() != DyncDataType.Suit)
			{
				return;
			}
			CompSuitData comSuit = (CompSuitData)(object)Model.SuitList.get_Item(index);
			if (!comSuit.Valid())
			{
				return;
			}
			Model.SetSelect(comSuit);
			FlushData_RefreshSelectInfo();
			if (comSuit.Proto.locked == 1)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.LockTip,
					string.Empty
				});
				return;
			}
			if (comSuit.Owner != null)
			{
				CommonUI.ShowCommonTips(Localization.Get("UI_ContinueUse"), string.Empty, () =>
				{
					Singleton<EquipManager>.Get().UnwearEquip(comSuit.Owner.OwnerBuddy.ID, comSuit.Proto.itemId, () =>
					{
						if (Model.CurrentPage == 0)
						{
							if (Model.GetSelectItemCount(comSuit.Proto.itemId) == 0)
							{
								int selectItemExp3 = GetSelectItemExp();
								if (GetExpReachLevelLimit(suit.Proto.cItemId, suit.Proto.level, suit.Proto.curexp + selectItemExp3) <= 0)
								{
									MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
									MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
									{
										Name_FloatText.ExpFull,
										string.Empty
									});
									return;
								}
								Model.AddItem(comSuit.Proto.itemId, 1);
								FlushData_RefreshSelectExp();
								FlushData_RefreshSelectCount();
							}
							FlushData_RefreshItemList();
						}
						else
						{
							Model.SetMergeSuit(comSuit);
							FlushData_RefreshMergeData();
							FlushData_RefreshMergeList();
						}
					}, () =>
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
						{
							"UI_UnWearFail",
							string.Empty
						});
					});
				});
				return;
			}
			if (Model.CurrentPage == 0)
			{
				if (Model.GetSelectItemCount(comSuit.Proto.itemId) == 0)
				{
					int selectItemExp2 = GetSelectItemExp();
					if (GetExpReachLevelLimit(suit.Proto.cItemId, suit.Proto.level, suit.Proto.curexp + selectItemExp2) <= 0)
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
						{
							Name_FloatText.ExpFull,
							string.Empty
						});
						return;
					}
					Model.AddItem(comSuit.Proto.itemId, 1);
				}
				FlushData_RefreshSelectExp();
				FlushData_RefreshSelectCount();
				return;
			}
			if (comSuit.Proto.locked == 0)
			{
				if (Model.MergeSuit.Valid() && Model.MergeSuit.Proto.itemId == comSuit.Proto.itemId)
				{
					Model.SetMergeSuit(CompSuitData.Default);
				}
				else
				{
					Model.SetMergeSuit(comSuit);
				}
			}
			FlushData_RefreshMergeData();
		}
	}

	private void CallBack_EquipUpgradeReduceSuit(int index)
	{
		if (index >= Model.SuitList.Count)
		{
			return;
		}
		if (Model.SuitList.get_Item(index).GetDataType() == DyncDataType.Item)
		{
			CompItemData compItemData = (CompItemData)(object)Model.SuitList.get_Item(index);
			if (compItemData.Valid())
			{
				Model.ReduceItem(compItemData.Proto.itemId, 1);
				FlushData_RefreshSelectExp();
				FlushData_RefreshSelectCount();
			}
		}
		else if (Model.SuitList.get_Item(index).GetDataType() == DyncDataType.Suit)
		{
			CompSuitData compSuitData = (CompSuitData)(object)Model.SuitList.get_Item(index);
			if (compSuitData.Valid())
			{
				Model.ReduceItem(compSuitData.Proto.itemId);
				FlushData_RefreshSelectExp();
				FlushData_RefreshSelectCount();
			}
		}
	}

	private void CallBack_EquipMergeReduceSuit(int index)
	{
		if (index < Model.SuitList.Count)
		{
			CompSuitData compSuitData = (CompSuitData)(object)Model.SuitList.get_Item(index);
			if (!Model.MergeSuit.Valid() || (compSuitData.Valid() && Model.MergeSuit.Proto.itemId == compSuitData.Proto.itemId))
			{
				Model.SetMergeSuit(CompSuitData.Default);
				FlushData_RefreshMergeData();
			}
		}
	}

	private void CallBack_SorterClick(List<SortType> sort, SortOrder order)
	{
		Model.RefreshSorter(sort, order);
		FlushData_RefreshItemList();
		FlushData_RefreshMergeList();
	}

	private void CallBack_RefreshDiscard(CompSuitData suit)
	{
		if (suit.Valid())
		{
			long itemId = suit.Proto.itemId;
			bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(itemId);
			Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgradeSelect_UpdateSelectDiscard>()?.Invoke(itemId, discardFlag);
		}
	}

	private void FlushData_RefreshCurrentInfo()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitMergeSelect_UpdateCurrentInfo>()?.Invoke(Model.CurrentSuit);
	}

	private void FlushData_RefreshSelectInfo()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgradeSelect_UpdateSelectInfo>()?.Invoke(Model.Select);
	}

	private void FlushData_RefreshItemList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgradeSelect_UpdateItemList>()?.Invoke();
	}

	private void FlushData_RefreshMergeList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitMergeSelect_UpdateItemList>()?.Invoke();
	}

	private void FlushData_RefreshMergeData()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgradeSelect_UpdateSelectInfo>()?.Invoke(Model.Select);
	}

	private void FlushData_RefreshSelectCount()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgradeSelect_UpdateSelectCount>()?.Invoke(Model.SelectItemList.Count);
	}

	private void FlushData_RefreshSelectExp()
	{
		if (!Model.CurrentSuit.Valid())
		{
			return;
		}
		CompSuitData currentSuit = Model.CurrentSuit;
		int selectItemExp = GetSelectItemExp();
		int num = currentSuit.Proto.level;
		int suitMaxLevel = DataMisc.GetSuitMaxLevel(currentSuit.Item.rare);
		GameData_EquipSuitLevel equipSuitLevelData = DataMisc.GetEquipSuitLevelData(currentSuit.Item.rare, num);
		int num2 = equipSuitLevelData.needExp;
		int num3 = selectItemExp + currentSuit.Proto.curexp;
		int num4 = 0;
		while (num3 >= num2)
		{
			equipSuitLevelData = DataMisc.GetEquipSuitLevelData(currentSuit.Item.rare, num + 1);
			if (equipSuitLevelData == null)
			{
				break;
			}
			num4 = num2;
			num2 += equipSuitLevelData.needExp;
			num++;
		}
		GameData_EquipSuitLevel equipSuitLevelData2 = DataMisc.GetEquipSuitLevelData(currentSuit.Item.rare, num);
		_ = equipSuitLevelData2.needExp;
		GetCutFadeExp(num3, currentSuit.Proto.level, currentSuit.Item.rare);
		float fill = (float)(num3 - num4) / (float)(equipSuitLevelData2?.needExp ?? num4);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgradeSelect_UpdateExp>()?.Invoke(currentSuit.Proto.curexp, fill, selectItemExp, currentSuit.Level.needExp, currentSuit.Proto.level, num, suitMaxLevel);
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
		List<VecLongInt> selectItemList = Model.SelectItemList;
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
			if (data.itemType == 24)
			{
				GameData_ItemEffect data2 = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(item.cItemId);
				if (data2 != null)
				{
					num += data2.value * selectItemList.get_Item(i).y;
				}
			}
			else if (data.itemType == 103)
			{
				GameData_EquipSuitLevel equipSuitLevelData = DataMisc.GetEquipSuitLevelData(data.rare, item.level);
				if (equipSuitLevelData != null)
				{
					num += equipSuitLevelData.offerExp * selectItemList.get_Item(i).y;
				}
			}
		}
		return num;
	}

	private int GetExpReachLevelLimit(int cItemId, int level, int curExp)
	{
		int result = 0;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
		if (data != null)
		{
			int suitMaxLevel = DataMisc.GetSuitMaxLevel(data.rare);
			result = DataMisc.GetSuitNeedExp(data.rare, level, suitMaxLevel);
			result -= curExp;
		}
		return result;
	}
}
