using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDPetStarsoul
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetInt(rowOffset, 0);

	public int templateId => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetInt(rowOffset, 1);

	public int group => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetInt(rowOffset, 2);

	public int node => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetInt(rowOffset, 3);

	public int type => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetInt(rowOffset, 4);

	public int unlocklevel => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetInt(rowOffset, 5);

	public string item => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString itemVStr => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetVString(rowOffset, 6);

	public int kiboItemNum => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetInt(rowOffset, 7);

	public string attrParam => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString attrParamVStr => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetVString(rowOffset, 8);

	public string attrSumParam => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString attrSumParamVStr => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetVString(rowOffset, 9);

	public int skillParam => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetInt(rowOffset, 10);

	public int skillSumParam => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetInt(rowOffset, 11);

	public string itemReturn => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString itemReturnVStr => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetVString(rowOffset, 12);

	public int kiboItemReturn => TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance().GetInt(rowOffset, 13);

	public static bool operator ==(TDPetStarsoul left, TDPetStarsoul right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetStarsoul left, TDPetStarsoul right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetStarsoul? left, TDPetStarsoul? right)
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

	public static bool operator !=(TDPetStarsoul? left, TDPetStarsoul? right)
	{
		return !(left == right);
	}
}
