using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDUnitCollider
{
	public int rowOffset;

	public int id => TDBaseTable<TDUnitColliderTable, TDUnitCollider, int>.GetInstance().GetInt(rowOffset, 0);

	public string colliderList => TDBaseTable<TDUnitColliderTable, TDUnitCollider, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString colliderListVStr => TDBaseTable<TDUnitColliderTable, TDUnitCollider, int>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDUnitCollider left, TDUnitCollider right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDUnitCollider left, TDUnitCollider right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDUnitCollider? left, TDUnitCollider? right)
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

	public static bool operator !=(TDUnitCollider? left, TDUnitCollider? right)
	{
		return !(left == right);
	}
}
