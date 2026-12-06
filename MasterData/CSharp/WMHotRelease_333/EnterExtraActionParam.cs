public class EnterExtraActionParam : BattleStateEventParam
{
	public BaseUnitCtrl Attacker;

	public AIState TeleportState = AIState.AIExtraActionTeleportState;

	public int MovedValue;
}
