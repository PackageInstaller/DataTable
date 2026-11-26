using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDAccessorySet
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>.GetInstance().GetInt(rowOffset, 0);

	public List<List<int>> skill => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("accessory_set", TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDAccessorySet left, TDAccessorySet right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessorySet left, TDAccessorySet right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessorySet? left, TDAccessorySet? right)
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

	public static bool operator !=(TDAccessorySet? left, TDAccessorySet? right)
	{
		return !(left == right);
	}
}
