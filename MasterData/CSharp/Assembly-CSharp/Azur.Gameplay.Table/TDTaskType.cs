using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTaskType
{
	public int rowOffset;

	public int id => TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetInt(rowOffset, 0);

	public int order => TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("task_type", TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 2));

	public int show => TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetInt(rowOffset, 3);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] taskIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 5));

	public string color => TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString colorVStr => TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 6);

	public string detailcolor => TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString detailcolorVStr => TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 7);

	public string unlockCondition => TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString unlockConditionVStr => TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 8);

	public string[] mapIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 9));

	public string[] optionalMapIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 10));

	public string[] mapIconBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 11));

	public string[] optionalmapIconBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 12));

	public string[] pendingmapIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 13));

	public string[] pendingmapIconBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 14));

	public string[] optionalmainCityIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 15));

	public string[] interactiveIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 16));

	public string englishName => TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 17).value;

	public VString englishNameVStr => TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 17);

	public List<int> taskType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().GetVString(rowOffset, 18));

	public string GetMapIcon(bool optional, bool isPending = false)
	{
		if (isPending)
		{
			return GetFirstMapIcon(pendingmapIcon, null);
		}
		return GetFirstMapIcon(optional ? optionalMapIcon : null, mapIcon);
	}

	public string GetMainCityIcon(bool optional)
	{
		if (!optional)
		{
			return GetMapIcon(optional: false);
		}
		return GetFirstMapIcon(optionalmainCityIcon, mapIcon);
	}

	public string GetMapIconBg(bool optional, bool isPending = false)
	{
		if (isPending)
		{
			return GetFirstMapIcon(pendingmapIconBg, null);
		}
		return GetFirstMapIcon(optional ? optionalmapIconBg : null, mapIconBg);
	}

	private static string GetFirstMapIcon(string[] preferred, string[] fallback)
	{
		if (preferred != null && preferred.Length != 0 && !string.IsNullOrEmpty(preferred[0]))
		{
			return preferred[0];
		}
		if (fallback != null && fallback.Length != 0)
		{
			return fallback[0];
		}
		return string.Empty;
	}

	public static bool operator ==(TDTaskType left, TDTaskType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskType left, TDTaskType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskType? left, TDTaskType? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDTaskType? left, TDTaskType? right)
	{
		return !(left == right);
	}
}
