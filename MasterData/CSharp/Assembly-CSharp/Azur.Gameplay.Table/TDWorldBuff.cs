using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldBuff
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] buffIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetInstance().GetVString(rowOffset, 1));

	public int buffElementId => TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetInstance().GetInt(rowOffset, 2);

	public List<List<int>> condition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetInstance().GetVString(rowOffset, 3));

	public int duration_type => TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetInstance().GetInt(rowOffset, 4);

	public int duration => TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetInstance().GetInt(rowOffset, 5);

	public int group => TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetInstance().GetInt(rowOffset, 6);

	public int priority => TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetInstance().GetInt(rowOffset, 7);

	public int buffStrength => TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDWorldBuff left, TDWorldBuff right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldBuff left, TDWorldBuff right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldBuff? left, TDWorldBuff? right)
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

	public static bool operator !=(TDWorldBuff? left, TDWorldBuff? right)
	{
		return !(left == right);
	}
}
