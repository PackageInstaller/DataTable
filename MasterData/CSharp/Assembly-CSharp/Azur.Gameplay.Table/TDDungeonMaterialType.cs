using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDDungeonMaterialType
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetInstance().GetInt(rowOffset, 0);

	public int tagId => TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetInstance().GetInt(rowOffset, 1);

	public List<List<int>> unlock => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetInstance().GetVString(rowOffset, 2));

	public List<List<int>> showCondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetInstance().GetVString(rowOffset, 3));

	public int sortId => TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDDungeonMaterialType left, TDDungeonMaterialType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonMaterialType left, TDDungeonMaterialType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonMaterialType? left, TDDungeonMaterialType? right)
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

	public static bool operator !=(TDDungeonMaterialType? left, TDDungeonMaterialType? right)
	{
		return !(left == right);
	}
}
