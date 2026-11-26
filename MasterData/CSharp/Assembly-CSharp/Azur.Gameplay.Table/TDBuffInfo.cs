using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDBuffInfo
{
	public int rowOffset;

	public int id => TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("buff_info", TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("buff_info", TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().GetVString(rowOffset, 2));

	public int type => TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().GetInt(rowOffset, 3);

	public string[] unitId => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString tips => Singleton<TableMgr>.Instance.GetLangStr("buff_info", TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().GetVString(rowOffset, 5));

	public float tipsRange => TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().GetFloat(rowOffset, 6);

	public float tipsCd => TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().GetFloat(rowOffset, 7);

	public string[] attrIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] specialIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().GetVString(rowOffset, 9));

	public int stages => TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().GetInt(rowOffset, 10);

	public int times => TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().GetInt(rowOffset, 11);

	public int displaypriority => TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetInstance().GetInt(rowOffset, 12);

	public static bool operator ==(TDBuffInfo left, TDBuffInfo right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBuffInfo left, TDBuffInfo right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBuffInfo? left, TDBuffInfo? right)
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

	public static bool operator !=(TDBuffInfo? left, TDBuffInfo? right)
	{
		return !(left == right);
	}
}
