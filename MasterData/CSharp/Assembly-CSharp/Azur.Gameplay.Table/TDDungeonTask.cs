using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDDungeonTask
{
	public int rowOffset;

	public int dungeonId => TDBaseTable<TDDungeonTaskTable, TDDungeonTask, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> taskIds => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonTaskTable, TDDungeonTask, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> taskTeleportIds => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDungeonTaskTable, TDDungeonTask, int>.GetInstance().GetVString(rowOffset, 2));

	public int autoExit => TDBaseTable<TDDungeonTaskTable, TDDungeonTask, int>.GetInstance().GetInt(rowOffset, 3);

	public int disableSaveTip => TDBaseTable<TDDungeonTaskTable, TDDungeonTask, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDDungeonTask left, TDDungeonTask right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonTask left, TDDungeonTask right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonTask? left, TDDungeonTask? right)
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

	public static bool operator !=(TDDungeonTask? left, TDDungeonTask? right)
	{
		return !(left == right);
	}
}
