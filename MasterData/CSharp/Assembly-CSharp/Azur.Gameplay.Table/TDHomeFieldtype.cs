using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDHomeFieldtype
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeFieldtypeTable, TDHomeFieldtype, int>.GetInstance().GetInt(rowOffset, 0);

	public string typeName => TDBaseTable<TDHomeFieldtypeTable, TDHomeFieldtype, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString typeNameVStr => TDBaseTable<TDHomeFieldtypeTable, TDHomeFieldtype, int>.GetInstance().GetVString(rowOffset, 1);

	public int homeBuildingId => TDBaseTable<TDHomeFieldtypeTable, TDHomeFieldtype, int>.GetInstance().GetInt(rowOffset, 2);

	public int waterMax => TDBaseTable<TDHomeFieldtypeTable, TDHomeFieldtype, int>.GetInstance().GetInt(rowOffset, 3);

	public int waterTime => TDBaseTable<TDHomeFieldtypeTable, TDHomeFieldtype, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDHomeFieldtype left, TDHomeFieldtype right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeFieldtype left, TDHomeFieldtype right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeFieldtype? left, TDHomeFieldtype? right)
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

	public static bool operator !=(TDHomeFieldtype? left, TDHomeFieldtype? right)
	{
		return !(left == right);
	}
}
