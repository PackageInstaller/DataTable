public class FlakCannonTeleportState : AITeleportState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		BeginProcess();
		BattleUI.inst.SelectUnitUIAnim.ShowSelectUnitUI(_unit);
		ShowSelectUIOrAutoSelectTarget();
	}
}
