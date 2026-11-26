using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDBattleSlotTag
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattleSlotTagTable, TDBattleSlotTag, int>.GetInstance().GetInt(rowOffset, 0);

	public int tagValue => TDBaseTable<TDBattleSlotTagTable, TDBattleSlotTag, int>.GetInstance().GetInt(rowOffset, 1);

	public string tagName => TDBaseTable<TDBattleSlotTagTable, TDBattleSlotTag, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString tagNameVStr => TDBaseTable<TDBattleSlotTagTable, TDBattleSlotTag, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDBattleSlotTag left, TDBattleSlotTag right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattleSlotTag left, TDBattleSlotTag right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattleSlotTag? left, TDBattleSlotTag? right)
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

	public static bool operator !=(TDBattleSlotTag? left, TDBattleSlotTag? right)
	{
		return !(left == right);
	}
}
