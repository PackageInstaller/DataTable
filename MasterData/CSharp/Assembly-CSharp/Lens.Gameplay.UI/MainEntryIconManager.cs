using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using XLua;

namespace Lens.Gameplay.UI;

[LuaCallCSharp(GenFlag.No)]
public static class MainEntryIconManager
{
	private class OwnerEntryData
	{
		public int SystemId;

		public Action<string> SetIcon;

		public List<int> AppearCondIds = new List<int>();

		public List<int> DisappearCondIds = new List<int>();

		public IEventDispatcher<ESystemUnlockEvent>.Listener SystemUnlockListener;
	}

	private static readonly Dictionary<object, List<OwnerEntryData>> s_ownerEntries = new Dictionary<object, List<OwnerEntryData>>();

	public static void BindEntry(LuaTable owner, int systemId, string bindKey)
	{
		LuaTable bindTable = owner.Get<LuaTable>("bind");
		BindEntry(owner, systemId, (string icon) =>
		{
			bindTable.Set(bindKey, icon);
		});
	}

	public static void BindEntry(object owner, int systemId, Action<string> setIcon)
	{
		if (!s_ownerEntries.TryGetValue(owner, out var value))
		{
			value = new List<OwnerEntryData>();
			s_ownerEntries.set_Item(owner, value);
		}
		OwnerEntryData ownerEntryData = new OwnerEntryData
		{
			SystemId = systemId,
			SetIcon = setIcon
		};
		value.Add(ownerEntryData);
		RefreshEntry(ownerEntryData);
		BindEntryConditions(ownerEntryData);
	}

	public static void UnbindOwner(object owner)
	{
		if (!s_ownerEntries.TryGetValue(owner, out var value))
		{
			return;
		}
		foreach (OwnerEntryData item in value)
		{
			foreach (int appearCondId in item.AppearCondIds)
			{
				AzurWorld.ConditionMgr.Free(appearCondId);
			}
			foreach (int disappearCondId in item.DisappearCondIds)
			{
				AzurWorld.ConditionMgr.Free(disappearCondId);
			}
			if (item.SystemUnlockListener != null)
			{
				EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, item.SystemUnlockListener);
			}
		}
		s_ownerEntries.Remove(owner);
	}

	private static void RefreshEntry(OwnerEntryData entryData)
	{
		entryData.SetIcon(ResolveEntryIcon(entryData.SystemId));
	}

	private static void BindEntryConditions(OwnerEntryData entryData)
	{
		TDSystemUnlock data = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(entryData.SystemId);
		if (data.rowOffset == 0)
		{
			return;
		}
		if (!string.IsNullOrEmpty(data.specialIconAppearCondi))
		{
			RegisterCondList(Singleton<TableMgr>.Instance.GetListListInt(data.specialIconAppearCondiVStr), entryData.AppearCondIds, () =>
			{
				RefreshEntry(entryData);
			});
		}
		if (!string.IsNullOrEmpty(data.specialIconDisappearCondi))
		{
			RegisterCondList(Singleton<TableMgr>.Instance.GetListListInt(data.specialIconDisappearCondiVStr), entryData.DisappearCondIds, () =>
			{
				RefreshEntry(entryData);
			});
		}
		if (!string.IsNullOrEmpty(data.specialIconAppearCondi) || string.IsNullOrEmpty(data.specialIconDisappearCondi))
		{
			return;
		}
		entryData.SystemUnlockListener = (ESystemUnlockEvent _, VarList args) =>
		{
			if (args.GetInt(0) == entryData.SystemId)
			{
				RefreshEntry(entryData);
			}
		};
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, entryData.SystemUnlockListener);
	}

	private static void RegisterCondList(List<List<int>> condList, List<int> condIds, Action refreshCallback)
	{
		if (condList == null || condList.Count == 0)
		{
			return;
		}
		foreach (List<int> cond in condList)
		{
			if (cond != null && cond.Count != 0)
			{
				int item = AzurWorld.ConditionMgr.CreateCond(cond, (int _) =>
				{
					refreshCallback();
				});
				condIds.Add(item);
			}
		}
	}

	private static string ResolveEntryIcon(int systemId)
	{
		if (ShouldShowSpecialIcon(systemId))
		{
			return GetFirstIcon(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId).specialMainUIEnterIcon);
		}
		return GetMainUIEnterIcon(systemId);
	}

	private static bool ShouldShowSpecialIcon(int systemId)
	{
		TDSystemUnlock data = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId);
		if (!HasSpecialIconConfig(data))
		{
			return false;
		}
		if (string.IsNullOrEmpty(data.specialIconAppearCondi) && string.IsNullOrEmpty(data.specialIconDisappearCondi))
		{
			return false;
		}
		if (!string.IsNullOrEmpty(data.specialIconDisappearCondi))
		{
			List<List<int>> listListInt = Singleton<TableMgr>.Instance.GetListListInt(data.specialIconDisappearCondiVStr);
			if (AzurWorld.ConditionMgr.CheckCond(listListInt))
			{
				return false;
			}
		}
		if (string.IsNullOrEmpty(data.specialIconAppearCondi))
		{
			return StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(systemId);
		}
		List<List<int>> listListInt2 = Singleton<TableMgr>.Instance.GetListListInt(data.specialIconAppearCondiVStr);
		return AzurWorld.ConditionMgr.CheckCond(listListInt2);
	}

	private static string GetMainUIEnterIcon(int systemId)
	{
		TDSystemUnlock data = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId);
		if (data.rowOffset == 0)
		{
			return string.Empty;
		}
		return GetFirstIcon(data.mainUIEnterIcon);
	}

	private static bool HasSpecialIconConfig(TDSystemUnlock tpl)
	{
		if (tpl.rowOffset != 0 && tpl.specialMainUIEnterIcon != null && tpl.specialMainUIEnterIcon.Length != 0)
		{
			return !string.IsNullOrEmpty(tpl.specialMainUIEnterIcon[0]);
		}
		return false;
	}

	private static string GetFirstIcon(string[] icons)
	{
		if (icons == null || icons.Length == 0 || string.IsNullOrEmpty(icons[0]))
		{
			return string.Empty;
		}
		return icons[0];
	}
}
