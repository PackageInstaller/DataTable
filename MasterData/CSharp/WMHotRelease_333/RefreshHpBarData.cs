public class RefreshHpBarData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	public void Init(BaseUnitCtrl unit)
	{
		_unit = unit;
	}

	public override void OnPerform()
	{
		if (_unit != null)
		{
			_unit.view.RefreshHpBarWithoutNum();
			_unit.view.RefreshArmorWithoutNum();
		}
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
	}

	public static void RawRefreshHpBar(PerformData performData, BaseUnitCtrl unit)
	{
		RefreshHpBarData battleData = BattleDataPool.Inst.GetBattleData<RefreshHpBarData>();
		battleData.Init(unit);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
