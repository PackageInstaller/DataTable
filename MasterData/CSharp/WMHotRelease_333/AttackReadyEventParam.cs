using System.Collections.Generic;

public class AttackReadyEventParam : BattleStateEventParam
{
	public BaseUnitCtrl attacker;

	public List<BaseUnitCtrl> targets = new List<BaseUnitCtrl>();
}
