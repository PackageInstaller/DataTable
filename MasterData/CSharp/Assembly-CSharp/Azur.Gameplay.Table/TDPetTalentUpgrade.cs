namespace Azur.Gameplay.Table;

public struct TDPetTalentUpgrade
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetTalentUpgradeTable, TDPetTalentUpgrade, int>.GetInstance().GetInt(rowOffset, 0);

	public int attrId => TDBaseTable<TDPetTalentUpgradeTable, TDPetTalentUpgrade, int>.GetInstance().GetInt(rowOffset, 1);

	public int interA => TDBaseTable<TDPetTalentUpgradeTable, TDPetTalentUpgrade, int>.GetInstance().GetInt(rowOffset, 2);

	public int interB => TDBaseTable<TDPetTalentUpgradeTable, TDPetTalentUpgrade, int>.GetInstance().GetInt(rowOffset, 3);

	public int kiboDuelInterA => TDBaseTable<TDPetTalentUpgradeTable, TDPetTalentUpgrade, int>.GetInstance().GetInt(rowOffset, 4);

	public int kiboDuelInterB => TDBaseTable<TDPetTalentUpgradeTable, TDPetTalentUpgrade, int>.GetInstance().GetInt(rowOffset, 5);

	public int level => TDBaseTable<TDPetTalentUpgradeTable, TDPetTalentUpgrade, int>.GetInstance().GetInt(rowOffset, 6);

	public int nextExpVal => TDBaseTable<TDPetTalentUpgradeTable, TDPetTalentUpgrade, int>.GetInstance().GetInt(rowOffset, 7);

	public int nextAttrVal => TDBaseTable<TDPetTalentUpgradeTable, TDPetTalentUpgrade, int>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDPetTalentUpgrade left, TDPetTalentUpgrade right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetTalentUpgrade left, TDPetTalentUpgrade right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetTalentUpgrade? left, TDPetTalentUpgrade? right)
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

	public static bool operator !=(TDPetTalentUpgrade? left, TDPetTalentUpgrade? right)
	{
		return !(left == right);
	}
}
