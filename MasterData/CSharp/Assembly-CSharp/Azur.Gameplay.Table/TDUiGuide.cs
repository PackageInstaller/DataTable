using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDUiGuide
{
	public int rowOffset;

	public int id => TDBaseTable<TDUiGuideTable, TDUiGuide, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDUiGuideTable, TDUiGuide, int>.GetInstance().GetInt(rowOffset, 1);

	public string ui => TDBaseTable<TDUiGuideTable, TDUiGuide, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString uiVStr => TDBaseTable<TDUiGuideTable, TDUiGuide, int>.GetInstance().GetVString(rowOffset, 2);

	public string item => TDBaseTable<TDUiGuideTable, TDUiGuide, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString itemVStr => TDBaseTable<TDUiGuideTable, TDUiGuide, int>.GetInstance().GetVString(rowOffset, 3);

	public string position => TDBaseTable<TDUiGuideTable, TDUiGuide, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString positionVStr => TDBaseTable<TDUiGuideTable, TDUiGuide, int>.GetInstance().GetVString(rowOffset, 4);

	public int sequence => TDBaseTable<TDUiGuideTable, TDUiGuide, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDUiGuide left, TDUiGuide right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDUiGuide left, TDUiGuide right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDUiGuide? left, TDUiGuide? right)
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

	public static bool operator !=(TDUiGuide? left, TDUiGuide? right)
	{
		return !(left == right);
	}
}
