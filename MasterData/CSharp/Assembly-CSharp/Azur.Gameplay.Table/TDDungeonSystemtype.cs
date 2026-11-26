using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDDungeonSystemtype
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonSystemtypeTable, TDDungeonSystemtype, int>.GetInstance().GetInt(rowOffset, 0);

	public string feature => TDBaseTable<TDDungeonSystemtypeTable, TDDungeonSystemtype, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString featureVStr => TDBaseTable<TDDungeonSystemtypeTable, TDDungeonSystemtype, int>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDDungeonSystemtype left, TDDungeonSystemtype right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonSystemtype left, TDDungeonSystemtype right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonSystemtype? left, TDDungeonSystemtype? right)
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

	public static bool operator !=(TDDungeonSystemtype? left, TDDungeonSystemtype? right)
	{
		return !(left == right);
	}
}
