using System.Collections.Generic;

public class FOWLitData : BattlePerformData
{
	private List<GridVector> _litGrids = new List<GridVector>();

	private bool _lit;

	private int _gridInt;

	public void Init(int gridInt, bool lit, List<GridVector> grids)
	{
		_lit = lit;
		_litGrids.AddRange(grids);
		_gridInt = gridInt;
	}

	public override void OnPerform()
	{
		MapCtrl.inst.FOWLogic.FOWLitBlockChange(_gridInt, _lit, _litGrids);
	}

	public override void Clear()
	{
		base.Clear();
		_lit = true;
		_litGrids.Clear();
		_gridInt = 0;
	}
}
