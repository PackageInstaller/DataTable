using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSystemUnlock
{
	public int rowOffset;

	public int id => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("system_unlock", TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 1));

	public string unlockCondi => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString unlockCondiVStr => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 2);

	public int homeUnlock => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString lockTips => Singleton<TableMgr>.Instance.GetLangStr("system_unlock", TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString gmCloseTips => Singleton<TableMgr>.Instance.GetLangStr("system_unlock", TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 5));

	public string unlockTips => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString unlockTipsVStr => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 6);

	public int buttonShow => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetInt(rowOffset, 7);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] mainUIEnterIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 9));

	public string[] specialMainUIEnterIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 10));

	public string specialIconAppearCondi => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString specialIconAppearCondiVStr => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 11);

	public string specialIconDisappearCondi => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString specialIconDisappearCondiVStr => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 12);

	public List<List<int>> targetParam => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 13));

	public int dungeon => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetInt(rowOffset, 14);

	public List<int> resourceBar => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 15));

	public int upOneLevel => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetInt(rowOffset, 16);

	public int param => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetInt(rowOffset, 17);

	public int filterConfig => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetInt(rowOffset, 18);

	public string reviewModeCondi_tishen => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 19).value;

	public VString reviewModeCondi_tishenVStr => TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().GetVString(rowOffset, 19);

	public static bool operator ==(TDSystemUnlock left, TDSystemUnlock right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSystemUnlock left, TDSystemUnlock right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSystemUnlock? left, TDSystemUnlock? right)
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

	public static bool operator !=(TDSystemUnlock? left, TDSystemUnlock? right)
	{
		return !(left == right);
	}
}
