using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDOriginText
{
	public int rowOffset;

	public string title => TDBaseTable<TDOriginTextTable, TDOriginText, VString>.GetInstance().GetVString(rowOffset, 0).value;

	public VString titleVStr => TDBaseTable<TDOriginTextTable, TDOriginText, VString>.GetInstance().GetVString(rowOffset, 0);

	public string type => TDBaseTable<TDOriginTextTable, TDOriginText, VString>.GetInstance().GetVString(rowOffset, 1).value;

	public VString typeVStr => TDBaseTable<TDOriginTextTable, TDOriginText, VString>.GetInstance().GetVString(rowOffset, 1);

	public string decoEnglish => TDBaseTable<TDOriginTextTable, TDOriginText, VString>.GetInstance().GetVString(rowOffset, 2).value;

	public VString decoEnglishVStr => TDBaseTable<TDOriginTextTable, TDOriginText, VString>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDOriginText left, TDOriginText right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDOriginText left, TDOriginText right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDOriginText? left, TDOriginText? right)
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

	public static bool operator !=(TDOriginText? left, TDOriginText? right)
	{
		return !(left == right);
	}
}
