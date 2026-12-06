public class WeaknessRefreshData : BattlePerformData
{
	private BaseUnitModel _unit;

	public void Init(BaseUnitModel unit)
	{
		_unit = unit;
	}

	public override void OnPerform()
	{
		_unit.RefreshWeaknessPoints();
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
	}
}
