public class RawPassiveRepairCommand : RawPerformCommand
{
	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _target;

	private int _repairValue;

	private bool _onlyArmor;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, int value, bool onlyArmor)
	{
		RawPassiveRepairCommand battleData = BattleDataPool.Inst.GetBattleData<RawPassiveRepairCommand>();
		battleData.Init(attacker, target, value, onlyArmor);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, int value, bool onlyArmor)
	{
		_attacker = attacker;
		_target = target;
		_onlyArmor = onlyArmor;
		_repairValue = value;
	}

	public override void Clear()
	{
		base.Clear();
		_attacker = null;
		_target = null;
		_repairValue = 0;
		_onlyArmor = false;
	}

	public override void PreExcute(PerformData performData)
	{
		int dynamicId = _target.model.dynamicId;
		if (!performData.PreviewUnits.ContainsKey(dynamicId) || !_target.model.IsDead)
		{
			DamageType type = ((!_onlyArmor) ? DamageType.NormalRecover : DamageType.RecoverArmor);
			RepairCheck.GetRepairDataWithValue(performData, _attacker, _target, type, _repairValue, needTimelineEvent: false);
		}
	}
}
