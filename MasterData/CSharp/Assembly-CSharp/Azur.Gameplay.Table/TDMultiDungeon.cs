namespace Azur.Gameplay.Table;

public struct TDMultiDungeon
{
	public int rowOffset;

	public int id => TDBaseTable<TDMultiDungeonTable, TDMultiDungeon, int>.GetInstance().GetInt(rowOffset, 0);

	public static bool operator ==(TDMultiDungeon left, TDMultiDungeon right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMultiDungeon left, TDMultiDungeon right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMultiDungeon? left, TDMultiDungeon? right)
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

	public static bool operator !=(TDMultiDungeon? left, TDMultiDungeon? right)
	{
		return !(left == right);
	}
}
