using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;

public class Ctrl_BackPackSuit : UIController<BackPackSuitModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Suit_RefreshDiscard>(CallBack_RefreshDiscard);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Suit_RefreshDiscard>(CallBack_RefreshDiscard);
	}

	public List<CompSuitData> GetSuitDatas(bool[] seats, bool[] stars, List<int> suits)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < seats.Length; i++)
		{
			if (i != 0 && seats[i])
			{
				list.Add(i);
			}
		}
		for (int j = 0; j < stars.Length; j++)
		{
			if (j != 0 && stars[j])
			{
				list2.Add(j);
			}
		}
		Model.SetFilter(list, list2, suits);
		return new List<CompSuitData>(Model.SuitDataList);
	}

	public void RP_Discard(CompSuitData suit)
	{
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

	public void RP_LockOrUnlockAllSuit()
	{
		if (IsAllSuitUnlock())
		{
			CommonUI.ShowCommonTips(GLMisc.StringText("SuitLockAllTips"), null, LockedAllSuit);
		}
		else
		{
			CommonUI.ShowCommonTips(GLMisc.StringText("SuitUnlockAllTips"), null, UnlockAllSuit);
		}
	}

	private void UnlockAllSuit()
	{
		if (Model.SuitDataList == null || Model.SuitDataList.Count <= 0)
		{
			return;
		}
		List<long> list = new List<long>();
		for (int i = 0; i < Model.SuitDataList.Count; i++)
		{
			if (Model.SuitDataList.get_Item(i).Proto != null && Model.SuitDataList.get_Item(i).Proto.locked == 1)
			{
				list.Add(Model.SuitDataList.get_Item(i).Proto.itemId);
			}
		}
		if (list.Count > 0)
		{
			Singleton<EquipManager>.Get().LockOrUnlockEquips(0, list, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(1);
				FlushData_SuitOneKeyUnlockRefresh();
			}, null);
		}
	}

	private void LockedAllSuit()
	{
		if (Model.SuitDataList == null || Model.SuitDataList.Count <= 0)
		{
			return;
		}
		List<long> list = new List<long>();
		for (int i = 0; i < Model.SuitDataList.Count; i++)
		{
			if (Model.SuitDataList.get_Item(i).Proto != null && Model.SuitDataList.get_Item(i).Proto.locked != 1 && Model.SuitDataList.get_Item(i).Rarity >= 5)
			{
				list.Add(Model.SuitDataList.get_Item(i).Proto.itemId);
			}
		}
		if (list.Count > 0)
		{
			Singleton<EquipManager>.Get().LockOrUnlockEquips(1, list, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(1);
				FlushData_SuitOneKeyUnlockRefresh();
			}, null);
		}
	}

	public void RP_RefreshOneKeyBtn()
	{
		FlushData_SuitOneKeyUnlockRefresh();
	}

	private void FlushData_SuitOneKeyUnlockRefresh()
	{
		Singleton<SignalManager>.Get().Find<Signal_BackPack_SuitOneKeyUnlockRefresh>()?.Invoke(IsAllSuitUnlock());
	}

	private bool IsAllSuitUnlock()
	{
		bool result = true;
		if (Model.SuitDataList != null)
		{
			for (int i = 0; i < Model.SuitDataList.Count; i++)
			{
				if (Model.SuitDataList.get_Item(i).Proto != null && Model.SuitDataList.get_Item(i).Proto.locked == 1)
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	private void CallBack_RefreshDiscard(CompSuitData suit)
	{
		if (suit.Valid())
		{
			long itemId = suit.Proto.itemId;
			bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(itemId);
			Singleton<SignalManager>.Get().Find<Signal_Flush_PackageSuit_Decompose_Discard>()?.Invoke(itemId, discardFlag);
		}
	}
}
