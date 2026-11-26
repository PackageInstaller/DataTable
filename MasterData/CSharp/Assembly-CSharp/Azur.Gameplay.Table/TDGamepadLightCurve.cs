using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDGamepadLightCurve
{
	public int rowOffset;

	public int id => TDBaseTable<TDGamepadLightCurveTable, TDGamepadLightCurve, int>.GetInstance().GetInt(rowOffset, 0);

	public string path => TDBaseTable<TDGamepadLightCurveTable, TDGamepadLightCurve, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString pathVStr => TDBaseTable<TDGamepadLightCurveTable, TDGamepadLightCurve, int>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDGamepadLightCurve left, TDGamepadLightCurve right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGamepadLightCurve left, TDGamepadLightCurve right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGamepadLightCurve? left, TDGamepadLightCurve? right)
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

	public static bool operator !=(TDGamepadLightCurve? left, TDGamepadLightCurve? right)
	{
		return !(left == right);
	}
}
