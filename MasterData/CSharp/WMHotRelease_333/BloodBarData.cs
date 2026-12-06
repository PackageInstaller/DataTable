public class BloodBarData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	private bool _isOffset = true;

	public void Init(BaseUnitCtrl unit, bool isOffset)
	{
		_unit = unit;
		_isOffset = isOffset;
	}

	public override void OnPerform()
	{
		if (_isOffset)
		{
			_unit.view.OffsetBloodBar();
		}
		else
		{
			_unit.view.RevertBloolBar();
		}
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_isOffset = true;
	}

	public static void RawMoveUnitBloodBar(PerformData data, BaseUnitCtrl unit, bool isOffset)
	{
		BloodBarData battleData = BattleDataPool.Inst.GetBattleData<BloodBarData>();
		battleData.Init(unit, isOffset);
		data.AppendPerform(battleData);
	}
}
