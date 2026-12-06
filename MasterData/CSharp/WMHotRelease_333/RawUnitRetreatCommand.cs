public class RawUnitRetreatCommand : RawPerformCommand
{
	private BaseUnitCtrl _unit;

	private int _winPoint;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl unit, int winPoint)
	{
		RawUnitRetreatCommand battleData = BattleDataPool.Inst.GetBattleData<RawUnitRetreatCommand>();
		battleData.Init(unit, winPoint);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl victim, int winPoint)
	{
		_unit = victim;
		_winPoint = winPoint;
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_winPoint = 0;
	}

	public override void PreExcute(PerformData performData)
	{
		RawChangeAttributeCommand.CreateAndExcute(performData, -1, _unit, AttributeType.IsDead, 1);
		_unit.BuffContainer.OnDead(performData, _unit, null);
		_unit.skillCtrl.OnDead(performData);
		UnitRetreatData battleData = BattleDataPool.Inst.GetBattleData<UnitRetreatData>();
		battleData.Init(_unit, _winPoint);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
