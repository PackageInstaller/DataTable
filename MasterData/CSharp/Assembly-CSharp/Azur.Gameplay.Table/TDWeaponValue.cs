using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDWeaponValue
{
	public int rowOffset;

	public int id => TDBaseTable<TDWeaponValueTable, TDWeaponValue, int>.GetInstance().GetInt(rowOffset, 0);

	public string baseAttribute => TDBaseTable<TDWeaponValueTable, TDWeaponValue, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString baseAttributeVStr => TDBaseTable<TDWeaponValueTable, TDWeaponValue, int>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDWeaponValue left, TDWeaponValue right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWeaponValue left, TDWeaponValue right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWeaponValue? left, TDWeaponValue? right)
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

	public static bool operator !=(TDWeaponValue? left, TDWeaponValue? right)
	{
		return !(left == right);
	}
}
