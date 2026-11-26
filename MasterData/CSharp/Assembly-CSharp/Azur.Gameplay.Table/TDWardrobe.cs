using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDWardrobe
{
	public int rowOffset;

	public int id => TDBaseTable<TDWardrobeTable, TDWardrobe, int>.GetInstance().GetInt(rowOffset, 0);

	public string name => TDBaseTable<TDWardrobeTable, TDWardrobe, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString nameVStr => TDBaseTable<TDWardrobeTable, TDWardrobe, int>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDWardrobe left, TDWardrobe right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWardrobe left, TDWardrobe right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWardrobe? left, TDWardrobe? right)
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

	public static bool operator !=(TDWardrobe? left, TDWardrobe? right)
	{
		return !(left == right);
	}
}
