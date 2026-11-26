using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHomeDrop
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetInt(rowOffset, 0);

	public int itemType => TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> itemId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetVString(rowOffset, 2));

	public int isSurprise => TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetInt(rowOffset, 3);

	public int rate => TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetInt(rowOffset, 4);

	public int minValue => TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetInt(rowOffset, 5);

	public int maxValue => TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetInt(rowOffset, 6);

	public int dropTime => TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetInt(rowOffset, 7);

	public Dictionary<int, int> technologyExp => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetVString(rowOffset, 8));

	public int elementTypeId => TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetInt(rowOffset, 9);

	public int raceId => TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetInt(rowOffset, 10);

	public string[] dropPath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetVString(rowOffset, 11));

	public string _note => TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString _noteVStr => TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetVString(rowOffset, 12);

	public int home_exp => TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetInstance().GetInt(rowOffset, 13);

	public static bool operator ==(TDHomeDrop left, TDHomeDrop right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeDrop left, TDHomeDrop right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeDrop? left, TDHomeDrop? right)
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

	public static bool operator !=(TDHomeDrop? left, TDHomeDrop? right)
	{
		return !(left == right);
	}
}
