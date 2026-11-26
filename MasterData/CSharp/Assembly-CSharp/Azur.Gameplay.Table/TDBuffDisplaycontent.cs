using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDBuffDisplaycontent
{
	public int rowOffset;

	public int id => TDBaseTable<TDBuffDisplaycontentTable, TDBuffDisplaycontent, int>.GetInstance().GetInt(rowOffset, 0);

	public string buffName => TDBaseTable<TDBuffDisplaycontentTable, TDBuffDisplaycontent, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString buffNameVStr => TDBaseTable<TDBuffDisplaycontentTable, TDBuffDisplaycontent, int>.GetInstance().GetVString(rowOffset, 1);

	public string buffResourse => TDBaseTable<TDBuffDisplaycontentTable, TDBuffDisplaycontent, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString buffResourseVStr => TDBaseTable<TDBuffDisplaycontentTable, TDBuffDisplaycontent, int>.GetInstance().GetVString(rowOffset, 2);

	public string buffDesc => TDBaseTable<TDBuffDisplaycontentTable, TDBuffDisplaycontent, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString buffDescVStr => TDBaseTable<TDBuffDisplaycontentTable, TDBuffDisplaycontent, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDBuffDisplaycontent left, TDBuffDisplaycontent right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBuffDisplaycontent left, TDBuffDisplaycontent right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBuffDisplaycontent? left, TDBuffDisplaycontent? right)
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

	public static bool operator !=(TDBuffDisplaycontent? left, TDBuffDisplaycontent? right)
	{
		return !(left == right);
	}
}
