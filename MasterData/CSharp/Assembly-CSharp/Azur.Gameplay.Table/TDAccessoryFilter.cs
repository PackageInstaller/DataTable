using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDAccessoryFilter
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessoryFilterTable, TDAccessoryFilter, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("accessory_filter", TDBaseTable<TDAccessoryFilterTable, TDAccessoryFilter, int>.GetInstance().GetVString(rowOffset, 1));

	public int type => TDBaseTable<TDAccessoryFilterTable, TDAccessoryFilter, int>.GetInstance().GetInt(rowOffset, 2);

	public int battleinfoID => TDBaseTable<TDAccessoryFilterTable, TDAccessoryFilter, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDAccessoryFilter left, TDAccessoryFilter right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessoryFilter left, TDAccessoryFilter right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessoryFilter? left, TDAccessoryFilter? right)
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

	public static bool operator !=(TDAccessoryFilter? left, TDAccessoryFilter? right)
	{
		return !(left == right);
	}
}
