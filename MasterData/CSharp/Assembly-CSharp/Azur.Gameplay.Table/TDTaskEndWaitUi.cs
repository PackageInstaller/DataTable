using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDTaskEndWaitUi
{
	public int rowOffset;

	public int id => TDBaseTable<TDTaskEndWaitUiTable, TDTaskEndWaitUi, int>.GetInstance().GetInt(rowOffset, 0);

	public string uiName => TDBaseTable<TDTaskEndWaitUiTable, TDTaskEndWaitUi, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString uiNameVStr => TDBaseTable<TDTaskEndWaitUiTable, TDTaskEndWaitUi, int>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDTaskEndWaitUi left, TDTaskEndWaitUi right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskEndWaitUi left, TDTaskEndWaitUi right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskEndWaitUi? left, TDTaskEndWaitUi? right)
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

	public static bool operator !=(TDTaskEndWaitUi? left, TDTaskEndWaitUi? right)
	{
		return !(left == right);
	}
}
