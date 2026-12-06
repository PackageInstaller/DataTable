using System.Collections.Generic;

public class ExtraAttackParam : BattleStateEventParam
{
	public BaseUnitCtrl Attacker;

	public BaseUnitCtrl AttackTarget;

	public int WeaponForcePercent;

	public List<ModifyAttributeData> AttributeDatas = new List<ModifyAttributeData>();

	public CallBackVoid OnBeginCb;

	public CallBackVoid FinishedCb;
}
