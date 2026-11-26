using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDDungeonStatuschange
{
	public int rowOffset;

	public int statusID => TDBaseTable<TDDungeonStatuschangeTable, TDDungeonStatuschange, int>.GetInstance().GetInt(rowOffset, 0);

	public int sceneTypeid => TDBaseTable<TDDungeonStatuschangeTable, TDDungeonStatuschange, int>.GetInstance().GetInt(rowOffset, 1);

	public int dungeonType => TDBaseTable<TDDungeonStatuschangeTable, TDDungeonStatuschange, int>.GetInstance().GetInt(rowOffset, 2);

	public List<int> playerLife => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonStatuschangeTable, TDDungeonStatuschange, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> playerHP => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonStatuschangeTable, TDDungeonStatuschange, int>.GetInstance().GetVString(rowOffset, 4));

	public List<int> kiboMP => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonStatuschangeTable, TDDungeonStatuschange, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> ultraEnergy => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonStatuschangeTable, TDDungeonStatuschange, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> entryEnergy => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonStatuschangeTable, TDDungeonStatuschange, int>.GetInstance().GetVString(rowOffset, 7));

	public List<int> playerCD => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonStatuschangeTable, TDDungeonStatuschange, int>.GetInstance().GetVString(rowOffset, 8));

	public List<int> kiboCD => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonStatuschangeTable, TDDungeonStatuschange, int>.GetInstance().GetVString(rowOffset, 9));

	public List<int> playerSigil => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonStatuschangeTable, TDDungeonStatuschange, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> playerBuff => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonStatuschangeTable, TDDungeonStatuschange, int>.GetInstance().GetVString(rowOffset, 11));

	public static bool operator ==(TDDungeonStatuschange left, TDDungeonStatuschange right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonStatuschange left, TDDungeonStatuschange right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonStatuschange? left, TDDungeonStatuschange? right)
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

	public static bool operator !=(TDDungeonStatuschange? left, TDDungeonStatuschange? right)
	{
		return !(left == right);
	}
}
