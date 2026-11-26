using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDWardrobeRecommendColors
{
	public int rowOffset;

	public int id => TDBaseTable<TDWardrobeRecommendColorsTable, TDWardrobeRecommendColors, int>.GetInstance().GetInt(rowOffset, 0);

	public string color => TDBaseTable<TDWardrobeRecommendColorsTable, TDWardrobeRecommendColors, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString colorVStr => TDBaseTable<TDWardrobeRecommendColorsTable, TDWardrobeRecommendColors, int>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDWardrobeRecommendColors left, TDWardrobeRecommendColors right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWardrobeRecommendColors left, TDWardrobeRecommendColors right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWardrobeRecommendColors? left, TDWardrobeRecommendColors? right)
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

	public static bool operator !=(TDWardrobeRecommendColors? left, TDWardrobeRecommendColors? right)
	{
		return !(left == right);
	}
}
