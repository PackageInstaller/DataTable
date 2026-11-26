namespace Azur.Gameplay.Table;

public struct TDWeaponLevel
{
	public int rowOffset;

	public int lv => TDBaseTable<TDWeaponLevelTable, TDWeaponLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int exp => TDBaseTable<TDWeaponLevelTable, TDWeaponLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int exp_all => TDBaseTable<TDWeaponLevelTable, TDWeaponLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDWeaponLevel left, TDWeaponLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWeaponLevel left, TDWeaponLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWeaponLevel? left, TDWeaponLevel? right)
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

	public static bool operator !=(TDWeaponLevel? left, TDWeaponLevel? right)
	{
		return !(left == right);
	}
}
