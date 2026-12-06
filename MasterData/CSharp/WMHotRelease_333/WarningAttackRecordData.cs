public class WarningAttackRecordData : BattlePerformData
{
	private int _statusID = -1;

	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _target;

	public void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, int status)
	{
		_statusID = status;
		_attacker = attacker;
		_target = target;
	}

	public override void PreExcute()
	{
		IWarningBuff warningBuff = _attacker.BuffContainer.GetStatus(_statusID) as IWarningBuff;
		warningBuff.RecordAttackUnit(_target.model.dynamicId);
	}

	public override void Undo()
	{
		IWarningBuff warningBuff = _attacker.BuffContainer.GetStatus(_statusID) as IWarningBuff;
		warningBuff.RemoveAttackUnit(_target.model.dynamicId);
	}

	public override void Clear()
	{
		base.Clear();
		_statusID = -1;
		_attacker = null;
		_target = null;
	}
}
