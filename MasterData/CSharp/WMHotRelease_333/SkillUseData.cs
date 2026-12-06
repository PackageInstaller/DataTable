using System.Collections.Generic;

public class SkillUseData : IBattleDataClear
{
	public bool CanUse;

	public IndicatorDir SkillDir = IndicatorDir.None;

	public List<BaseUnitCtrl> Targets = new List<BaseUnitCtrl>();

	public List<MapGridItemCtrl> GridTargets = new List<MapGridItemCtrl>();

	public GridVector HitPos;

	public bool CanMove;

	public GridVector MovePos = GridVector.INVALID;

	public void Clear()
	{
		CanUse = false;
		CanMove = false;
		SkillDir = IndicatorDir.None;
		Targets.Clear();
		GridTargets.Clear();
		HitPos = null;
		MovePos = GridVector.INVALID;
	}
}
