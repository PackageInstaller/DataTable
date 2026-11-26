using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDUiPage
{
	public int rowOffset;

	public int id => TDBaseTable<TDUiPageTable, TDUiPage, int>.GetInstance().GetInt(rowOffset, 0);

	public string pageName => TDBaseTable<TDUiPageTable, TDUiPage, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString pageNameVStr => TDBaseTable<TDUiPageTable, TDUiPage, int>.GetInstance().GetVString(rowOffset, 1);

	public int activeGroup => TDBaseTable<TDUiPageTable, TDUiPage, int>.GetInstance().GetInt(rowOffset, 2);

	public string groupDes => TDBaseTable<TDUiPageTable, TDUiPage, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString groupDesVStr => TDBaseTable<TDUiPageTable, TDUiPage, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDUiPage left, TDUiPage right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDUiPage left, TDUiPage right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDUiPage? left, TDUiPage? right)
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

	public static bool operator !=(TDUiPage? left, TDUiPage? right)
	{
		return !(left == right);
	}
}
