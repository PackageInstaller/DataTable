using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDAccessoryLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int accessoryId => TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int rarity => TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public int level => TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().GetInt(rowOffset, 3);

	public int slot => TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().GetInt(rowOffset, 4);

	public string item => TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString itemVStr => TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().GetVString(rowOffset, 5);

	public string return_item => TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString return_itemVStr => TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().GetVString(rowOffset, 6);

	public int unlock_entry => TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().GetInt(rowOffset, 7);

	public int smelt_point => TDBaseTable<TDAccessoryLevelTable, TDAccessoryLevel, int>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDAccessoryLevel left, TDAccessoryLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessoryLevel left, TDAccessoryLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessoryLevel? left, TDAccessoryLevel? right)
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

	public static bool operator !=(TDAccessoryLevel? left, TDAccessoryLevel? right)
	{
		return !(left == right);
	}
}
