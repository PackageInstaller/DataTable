using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDExploreOculus
{
	public int rowOffset;

	public int id => TDBaseTable<TDExploreOculusTable, TDExploreOculus, int>.GetInstance().GetInt(rowOffset, 0);

	public int regionid => TDBaseTable<TDExploreOculusTable, TDExploreOculus, int>.GetInstance().GetInt(rowOffset, 1);

	public int lv => TDBaseTable<TDExploreOculusTable, TDExploreOculus, int>.GetInstance().GetInt(rowOffset, 2);

	public int oculusnum => TDBaseTable<TDExploreOculusTable, TDExploreOculus, int>.GetInstance().GetInt(rowOffset, 3);

	public string reward => TDBaseTable<TDExploreOculusTable, TDExploreOculus, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString rewardVStr => TDBaseTable<TDExploreOculusTable, TDExploreOculus, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDExploreOculus left, TDExploreOculus right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDExploreOculus left, TDExploreOculus right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDExploreOculus? left, TDExploreOculus? right)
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

	public static bool operator !=(TDExploreOculus? left, TDExploreOculus? right)
	{
		return !(left == right);
	}
}
