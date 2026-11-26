using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCommonTab
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetInstance().GetInt(rowOffset, 0);

	public int teamId => TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("common_tab", TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] iconSmall => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString productBuild => Singleton<TableMgr>.Instance.GetLangStr("common_tab", TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetInstance().GetVString(rowOffset, 5));

	public int value => TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetInstance().GetInt(rowOffset, 6);

	public string color => TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString colorVStr => TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetInstance().GetVString(rowOffset, 7);

	public static bool operator ==(TDCommonTab left, TDCommonTab right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonTab left, TDCommonTab right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonTab? left, TDCommonTab? right)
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

	public static bool operator !=(TDCommonTab? left, TDCommonTab? right)
	{
		return !(left == right);
	}
}
