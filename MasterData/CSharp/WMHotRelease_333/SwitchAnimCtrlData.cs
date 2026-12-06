public class SwitchAnimCtrlData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	private AnimCtrollerType _revertAnimCtrl = AnimCtrollerType.None;

	public void Init(BaseUnitCtrl unit, AnimCtrollerType revertAnimCtrl)
	{
		_unit = unit;
		_revertAnimCtrl = revertAnimCtrl;
	}

	public override void OnPerform()
	{
		if (_unit != null)
		{
			_unit.view.SwitchAnimCtrl(_revertAnimCtrl);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_revertAnimCtrl = AnimCtrollerType.None;
	}

	public static void RawSwitchAnimCtrl(PerformData performData, BaseUnitCtrl unit, AnimCtrollerType revertAnimCtrl)
	{
		SwitchAnimCtrlData battleData = BattleDataPool.Inst.GetBattleData<SwitchAnimCtrlData>();
		battleData.Init(unit, revertAnimCtrl);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
