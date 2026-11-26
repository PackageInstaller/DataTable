namespace Azur.Gameplay.Table;

public struct TDPetBuilderRule
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetBuilderRuleTable, TDPetBuilderRule, int>.GetInstance().GetInt(rowOffset, 0);

	public int petBuilderId => TDBaseTable<TDPetBuilderRuleTable, TDPetBuilderRule, int>.GetInstance().GetInt(rowOffset, 1);

	public int petDnaPoolId => TDBaseTable<TDPetBuilderRuleTable, TDPetBuilderRule, int>.GetInstance().GetInt(rowOffset, 2);

	public int petDnaElitePoolId => TDBaseTable<TDPetBuilderRuleTable, TDPetBuilderRule, int>.GetInstance().GetInt(rowOffset, 3);

	public int petDnaMutation => TDBaseTable<TDPetBuilderRuleTable, TDPetBuilderRule, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDPetBuilderRule left, TDPetBuilderRule right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetBuilderRule left, TDPetBuilderRule right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetBuilderRule? left, TDPetBuilderRule? right)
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

	public static bool operator !=(TDPetBuilderRule? left, TDPetBuilderRule? right)
	{
		return !(left == right);
	}
}
