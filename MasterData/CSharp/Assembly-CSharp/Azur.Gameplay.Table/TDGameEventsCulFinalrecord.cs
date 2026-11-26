using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulFinalrecord
{
	public int rowOffset;

	public int iD => TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetInt(rowOffset, 0);

	public int rating => TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetInt(rowOffset, 1);

	public int activityid => TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetInt(rowOffset, 2);

	public int needScore => TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetInt(rowOffset, 3);

	public string[] resource => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] resource1 => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDGameEventsCulFinalrecord left, TDGameEventsCulFinalrecord right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulFinalrecord left, TDGameEventsCulFinalrecord right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulFinalrecord? left, TDGameEventsCulFinalrecord? right)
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

	public static bool operator !=(TDGameEventsCulFinalrecord? left, TDGameEventsCulFinalrecord? right)
	{
		return !(left == right);
	}
}
