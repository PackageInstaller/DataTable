public class ChargeSkillFullPerformData : BattlePerformData
{
	public SkillChargeCtrl skillChargeCtrl;

	public override void OnPerform()
	{
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		skillChargeCtrl.SetSkillReady();
	}

	public static void Create(PerformData performData, SkillChargeCtrl skillChargeCtrl)
	{
		ChargeSkillFullPerformData battleData = BattleDataPool.Inst.GetBattleData<ChargeSkillFullPerformData>();
		battleData.skillChargeCtrl = skillChargeCtrl;
		performData.AppendPerform(battleData);
	}
}
