using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class BattleMapNode
{
	public int g;

	public LFloat h;

	public LFloat f;

	public LFloat disStartSqrt;

	public LFloat disEndSqrt;

	public BattleMapNode parent;

	public EBattleMapSearchState searchState;

	public EBattleMapUsability pathUsability;

	public EBattleMapObstructType battleMapObstructType;

	public int obstructUnitID;

	public int x => pos.x;

	public int y => pos.y;

	public LVector2Int pos { get; private set; }

	public LVector2 worldPos { get; set; }

	public void Reset()
	{
		g = 0;
		h = 0;
		f = 0;
		disEndSqrt = 0;
		disStartSqrt = 0;
		parent = null;
		searchState = EBattleMapSearchState.Unvisited;
		pathUsability = EBattleMapUsability.Unknown;
	}

	public BattleMapNode(int x, int y, LVector2 worldPos)
	{
		pos = new LVector2Int(x, y);
		this.worldPos = worldPos;
	}
}
