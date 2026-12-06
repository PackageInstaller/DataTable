using System.Collections.Generic;

public class BeforeBombingPerformParam : BattleStateEventParam
{
	public BaseUnitCtrl Attacker;

	public List<BaseUnitCtrl> Targets;
}
