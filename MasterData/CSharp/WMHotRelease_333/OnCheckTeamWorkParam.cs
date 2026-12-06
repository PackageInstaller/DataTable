using System.Collections.Generic;

public class OnCheckTeamWorkParam : IParam
{
	public BaseUnitCtrl Attacker;

	public BaseUnitCtrl Target;

	public DamageType DamageType;

	public PerformData PerformData;

	public List<BaseUnitCtrl> Friends = new List<BaseUnitCtrl>();

	public List<int> ForcePercent = new List<int>();

	public override void Clear()
	{
		Attacker = null;
		Target = null;
		PerformData = null;
		DamageType = DamageType.None;
		Friends.Clear();
		ForcePercent.Clear();
	}
}
