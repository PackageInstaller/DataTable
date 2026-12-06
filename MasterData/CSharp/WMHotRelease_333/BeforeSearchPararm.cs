using System.Collections.Generic;

public class BeforeSearchPararm : IParam
{
	public BaseUnitModel Attacker;

	public int SkillId = -1;

	public bool IgnoreHide;

	public bool IgnoreBlock;

	public Dictionary<int, BaseUnitCtrl> PriorityUnit = new Dictionary<int, BaseUnitCtrl>();

	public Dictionary<int, BaseUnitCtrl> LaterUnit = new Dictionary<int, BaseUnitCtrl>();

	public Dictionary<int, int> IgnoreTarget = new Dictionary<int, int>();

	public override void Clear()
	{
		Attacker = null;
		SkillId = -1;
		IgnoreHide = false;
		IgnoreBlock = false;
		PriorityUnit.Clear();
		LaterUnit.Clear();
		IgnoreTarget.Clear();
	}
}
