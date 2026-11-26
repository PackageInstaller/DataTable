using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDPetDnadrop
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetDnadropTable, TDPetDnadrop, int>.GetInstance().GetInt(rowOffset, 0);

	public int petId => TDBaseTable<TDPetDnadropTable, TDPetDnadrop, int>.GetInstance().GetInt(rowOffset, 1);

	public int rarity => TDBaseTable<TDPetDnadropTable, TDPetDnadrop, int>.GetInstance().GetInt(rowOffset, 2);

	public int mod => TDBaseTable<TDPetDnadropTable, TDPetDnadrop, int>.GetInstance().GetInt(rowOffset, 3);

	public int weight => TDBaseTable<TDPetDnadropTable, TDPetDnadrop, int>.GetInstance().GetInt(rowOffset, 4);

	public int dnaPoolId => TDBaseTable<TDPetDnadropTable, TDPetDnadrop, int>.GetInstance().GetInt(rowOffset, 5);

	public string _note => TDBaseTable<TDPetDnadropTable, TDPetDnadrop, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString _noteVStr => TDBaseTable<TDPetDnadropTable, TDPetDnadrop, int>.GetInstance().GetVString(rowOffset, 6);

	public static bool operator ==(TDPetDnadrop left, TDPetDnadrop right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetDnadrop left, TDPetDnadrop right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetDnadrop? left, TDPetDnadrop? right)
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

	public static bool operator !=(TDPetDnadrop? left, TDPetDnadrop? right)
	{
		return !(left == right);
	}
}
