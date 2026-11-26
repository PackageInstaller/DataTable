using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDUnicodeWhite
{
	public int rowOffset;

	public int id => TDBaseTable<TDUnicodeWhiteTable, TDUnicodeWhite, int>.GetInstance().GetInt(rowOffset, 0);

	public int isName => TDBaseTable<TDUnicodeWhiteTable, TDUnicodeWhite, int>.GetInstance().GetInt(rowOffset, 1);

	public string unicode_start => TDBaseTable<TDUnicodeWhiteTable, TDUnicodeWhite, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString unicode_startVStr => TDBaseTable<TDUnicodeWhiteTable, TDUnicodeWhite, int>.GetInstance().GetVString(rowOffset, 2);

	public string unicode_end => TDBaseTable<TDUnicodeWhiteTable, TDUnicodeWhite, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString unicode_endVStr => TDBaseTable<TDUnicodeWhiteTable, TDUnicodeWhite, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDUnicodeWhite left, TDUnicodeWhite right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDUnicodeWhite left, TDUnicodeWhite right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDUnicodeWhite? left, TDUnicodeWhite? right)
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

	public static bool operator !=(TDUnicodeWhite? left, TDUnicodeWhite? right)
	{
		return !(left == right);
	}
}
