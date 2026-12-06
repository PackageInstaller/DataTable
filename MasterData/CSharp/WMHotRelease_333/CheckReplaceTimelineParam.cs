using System.Collections.Generic;

public class CheckReplaceTimelineParam : IParam
{
	public BaseUnitCtrl Attacker;

	public BaseUnitCtrl Target;

	public MapGridItemCtrl PerformGrid;

	public DamageType DamageType;

	public string OldTimelineName = string.Empty;

	public string NewTimelineName = string.Empty;

	public List<string> PhaseList = new List<string>();

	public PerformData PerformData;

	public override void Clear()
	{
		Attacker = null;
		Target = null;
		PerformGrid = null;
		DamageType = DamageType.None;
		OldTimelineName = string.Empty;
		NewTimelineName = string.Empty;
		PhaseList.Clear();
		PerformData = null;
	}
}
