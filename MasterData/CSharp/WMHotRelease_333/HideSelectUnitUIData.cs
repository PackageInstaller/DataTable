public class HideSelectUnitUIData : BattlePerformData
{
	public override void OnPerform()
	{
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
	}

	public static void Create(PerformData performData)
	{
		HideSelectUnitUIData battleData = BattleDataPool.Inst.GetBattleData<HideSelectUnitUIData>();
		performData.AppendPerform(battleData);
	}
}
