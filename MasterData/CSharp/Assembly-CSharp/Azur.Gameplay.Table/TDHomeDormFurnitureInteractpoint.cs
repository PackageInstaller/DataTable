using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDHomeDormFurnitureInteractpoint
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetInt(rowOffset, 1);

	public string collider => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString colliderVStr => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetVString(rowOffset, 2);

	public string interactAnimateName => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString interactAnimateNameVStr => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetVString(rowOffset, 3);

	public string furnitureInteractMontageName => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString furnitureInteractMontageNameVStr => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetVString(rowOffset, 4);

	public float blackin => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetFloat(rowOffset, 5);

	public float blackout => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetFloat(rowOffset, 6);

	public int clickText => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetInt(rowOffset, 7);

	public int drawMaxText => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetInt(rowOffset, 8);

	public int fragid => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetInt(rowOffset, 9);

	public int stockingFragId => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetInt(rowOffset, 10);

	public int startStockingFragId => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetInt(rowOffset, 11);

	public int lastStockingFragId => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetInt(rowOffset, 12);

	public int endStocking => TDBaseTable<TDHomeDormFurnitureInteractpointTable, TDHomeDormFurnitureInteractpoint, int>.GetInstance().GetInt(rowOffset, 13);

	public static bool operator ==(TDHomeDormFurnitureInteractpoint left, TDHomeDormFurnitureInteractpoint right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeDormFurnitureInteractpoint left, TDHomeDormFurnitureInteractpoint right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeDormFurnitureInteractpoint? left, TDHomeDormFurnitureInteractpoint? right)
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

	public static bool operator !=(TDHomeDormFurnitureInteractpoint? left, TDHomeDormFurnitureInteractpoint? right)
	{
		return !(left == right);
	}
}
