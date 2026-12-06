using System.Collections.Generic;

public class AttackCheckParam : IParam
{
	public BaseUnitCtrl Attacker;

	public BaseUnitCtrl Target;

	public List<BaseUnitCtrl> AttackBackTargets;

	public bool TriggerFirstStrike;

	public GridVector hitPos;
}
