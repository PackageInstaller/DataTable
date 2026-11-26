using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDMobileVersionAdaptation
{
	public int rowOffset;

	public int id => TDBaseTable<TDMobileVersionAdaptationTable, TDMobileVersionAdaptation, int>.GetInstance().GetInt(rowOffset, 0);

	public string deviceName => TDBaseTable<TDMobileVersionAdaptationTable, TDMobileVersionAdaptation, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString deviceNameVStr => TDBaseTable<TDMobileVersionAdaptationTable, TDMobileVersionAdaptation, int>.GetInstance().GetVString(rowOffset, 1);

	public int range => TDBaseTable<TDMobileVersionAdaptationTable, TDMobileVersionAdaptation, int>.GetInstance().GetInt(rowOffset, 2);

	public int rangex => TDBaseTable<TDMobileVersionAdaptationTable, TDMobileVersionAdaptation, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDMobileVersionAdaptation left, TDMobileVersionAdaptation right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMobileVersionAdaptation left, TDMobileVersionAdaptation right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMobileVersionAdaptation? left, TDMobileVersionAdaptation? right)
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

	public static bool operator !=(TDMobileVersionAdaptation? left, TDMobileVersionAdaptation? right)
	{
		return !(left == right);
	}
}
