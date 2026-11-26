using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDNewrogueActivity
{
	public int rowOffset;

	public int id => TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetInt(rowOffset, 0);

	public int mode => TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetInt(rowOffset, 1);

	public int difficulty => TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetInt(rowOffset, 2);

	public int prelevel => TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("newrogue_activity", TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetVString(rowOffset, 4));

	public string begintime => TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString begintimeVStr => TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetVString(rowOffset, 5);

	public string endtime => TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString endtimeVStr => TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetVString(rowOffset, 6);

	public List<LangString> getCurrencyText => Singleton<TableMgr>.Instance.GetListLangStr("newrogue_activity", TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetVString(rowOffset, 7));

	public List<List<int>> rewardDisplay => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetVString(rowOffset, 8));

	public List<List<int>> firstPassReward => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString initialEffect => Singleton<TableMgr>.Instance.GetLangStr("newrogue_activity", TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> initialEffectDetails => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetVString(rowOffset, 11));

	public List<int> enemy => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetVString(rowOffset, 12));

	public int levelPath => TDBaseTable<TDNewrogueActivityTable, TDNewrogueActivity, int>.GetInstance().GetInt(rowOffset, 13);

	public static bool operator ==(TDNewrogueActivity left, TDNewrogueActivity right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNewrogueActivity left, TDNewrogueActivity right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNewrogueActivity? left, TDNewrogueActivity? right)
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

	public static bool operator !=(TDNewrogueActivity? left, TDNewrogueActivity? right)
	{
		return !(left == right);
	}
}
