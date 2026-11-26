using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDPetBreedrule
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetBreedruleTable, TDPetBreedrule, int>.GetInstance().GetInt(rowOffset, 0);

	public string ruleDesc => TDBaseTable<TDPetBreedruleTable, TDPetBreedrule, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString ruleDescVStr => TDBaseTable<TDPetBreedruleTable, TDPetBreedrule, int>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDPetBreedrule left, TDPetBreedrule right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetBreedrule left, TDPetBreedrule right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetBreedrule? left, TDPetBreedrule? right)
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

	public static bool operator !=(TDPetBreedrule? left, TDPetBreedrule? right)
	{
		return !(left == right);
	}
}
