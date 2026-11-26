using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHomeDnatree
{
	public enum TreeType
	{
		DnaTree = 1,
		Normal
	}

	public int rowOffset;

	public int id => TDBaseTable<TDHomeDnatreeTable, TDHomeDnatree, int>.GetInstance().GetInt(rowOffset, 0);

	public int treeType => TDBaseTable<TDHomeDnatreeTable, TDHomeDnatree, int>.GetInstance().GetInt(rowOffset, 1);

	public int num => TDBaseTable<TDHomeDnatreeTable, TDHomeDnatree, int>.GetInstance().GetInt(rowOffset, 2);

	public string treeOffset => TDBaseTable<TDHomeDnatreeTable, TDHomeDnatree, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString treeOffsetVStr => TDBaseTable<TDHomeDnatreeTable, TDHomeDnatree, int>.GetInstance().GetVString(rowOffset, 3);

	public int poolID => TDBaseTable<TDHomeDnatreeTable, TDHomeDnatree, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> harvestGold => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDnatreeTable, TDHomeDnatree, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> harvestPurple => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDnatreeTable, TDHomeDnatree, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> harvestOthers => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDnatreeTable, TDHomeDnatree, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDHomeDnatree left, TDHomeDnatree right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeDnatree left, TDHomeDnatree right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeDnatree? left, TDHomeDnatree? right)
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

	public static bool operator !=(TDHomeDnatree? left, TDHomeDnatree? right)
	{
		return !(left == right);
	}
}
