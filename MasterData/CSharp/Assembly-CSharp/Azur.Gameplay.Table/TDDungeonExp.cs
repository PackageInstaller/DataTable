using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDDungeonExp
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonExpTable, TDDungeonExp, int>.GetInstance().GetInt(rowOffset, 0);

	public string name => TDBaseTable<TDDungeonExpTable, TDDungeonExp, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString nameVStr => TDBaseTable<TDDungeonExpTable, TDDungeonExp, int>.GetInstance().GetVString(rowOffset, 1);

	public string drop => TDBaseTable<TDDungeonExpTable, TDDungeonExp, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString dropVStr => TDBaseTable<TDDungeonExpTable, TDDungeonExp, int>.GetInstance().GetVString(rowOffset, 2);

	public string introduce => TDBaseTable<TDDungeonExpTable, TDDungeonExp, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString introduceVStr => TDBaseTable<TDDungeonExpTable, TDDungeonExp, int>.GetInstance().GetVString(rowOffset, 3);

	public int doorId => TDBaseTable<TDDungeonExpTable, TDDungeonExp, int>.GetInstance().GetInt(rowOffset, 4);

	public string[] dungeonItem => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonExpTable, TDDungeonExp, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] dungeonCard => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDungeonExpTable, TDDungeonExp, int>.GetInstance().GetVString(rowOffset, 6));

	public static bool operator ==(TDDungeonExp left, TDDungeonExp right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonExp left, TDDungeonExp right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonExp? left, TDDungeonExp? right)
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

	public static bool operator !=(TDDungeonExp? left, TDDungeonExp? right)
	{
		return !(left == right);
	}
}
