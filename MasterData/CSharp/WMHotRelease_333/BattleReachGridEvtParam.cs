using System.Collections.Generic;

public class BattleReachGridEvtParam : IParam
{
	public int dynamicId;

	public bool isForceChangePos;

	public bool isSkillMove;

	public List<GridVector> grids;

	public GridVector leavePos;

	public GridVector toPos;

	public bool isChangePos;

	public PerformData PerformData;
}
