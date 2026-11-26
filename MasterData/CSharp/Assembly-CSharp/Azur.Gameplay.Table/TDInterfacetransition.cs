using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDInterfacetransition
{
	public int rowOffset;

	public int id => TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetInstance().GetInt(rowOffset, 0);

	public string transitionResource => TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString transitionResourceVStr => TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetInstance().GetVString(rowOffset, 1);

	public string openSfx => TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString openSfxVStr => TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetInstance().GetVString(rowOffset, 2);

	public string closeSfx => TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString closeSfxVStr => TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetInstance().GetVString(rowOffset, 3);

	public string lowEndTransitionResource => TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString lowEndTransitionResourceVStr => TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetInstance().GetVString(rowOffset, 4);

	public string lowEndOpenSfx => TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString lowEndOpenSfxVStr => TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetInstance().GetVString(rowOffset, 5);

	public string lowEndCloseSfx => TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString lowEndCloseSfxVStr => TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetInstance().GetVString(rowOffset, 6);

	public static bool operator ==(TDInterfacetransition left, TDInterfacetransition right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDInterfacetransition left, TDInterfacetransition right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDInterfacetransition? left, TDInterfacetransition? right)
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

	public static bool operator !=(TDInterfacetransition? left, TDInterfacetransition? right)
	{
		return !(left == right);
	}
}
