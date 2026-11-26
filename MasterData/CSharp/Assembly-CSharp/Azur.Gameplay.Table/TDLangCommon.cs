using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDLangCommon
{
	public int rowOffset;

	public long id => TDBaseTable<TDLangCommonTable, TDLangCommon, long>.GetInstance().GetInt64(rowOffset, 0);

	public string value => TDBaseTable<TDLangCommonTable, TDLangCommon, long>.GetInstance().GetVString(rowOffset, 1).value;

	public VString valueVStr => TDBaseTable<TDLangCommonTable, TDLangCommon, long>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDLangCommon left, TDLangCommon right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDLangCommon left, TDLangCommon right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDLangCommon? left, TDLangCommon? right)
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

	public static bool operator !=(TDLangCommon? left, TDLangCommon? right)
	{
		return !(left == right);
	}
}
