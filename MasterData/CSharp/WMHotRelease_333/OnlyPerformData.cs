using System.Collections.Generic;

public class OnlyPerformData : BattlePerformData
{
	public List<BaseUnitCtrl> Targets = new List<BaseUnitCtrl>();

	public List<MapGridItemCtrl> GridTargets = new List<MapGridItemCtrl>();

	public override void Clear()
	{
		base.Clear();
		Targets.Clear();
		GridTargets.Clear();
	}
}
