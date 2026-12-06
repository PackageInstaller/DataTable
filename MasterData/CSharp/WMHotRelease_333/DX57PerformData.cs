public class DX57PerformData : BattlePerformData
{
	private MapGridItemCtrl _gridTarget;

	public DX57PerformData()
	{
		HadDuration = true;
	}

	public void Init(MapGridItemCtrl gridTarget)
	{
		_gridTarget = gridTarget;
	}

	public override void OnPerform()
	{
		MapGridLayout.inst.CreateEffectOnGrid(_gridTarget, "Effect/BattleFieldEffect/dige_zhiding.prefab");
		WMTimer.Delay(1.5f, () =>
		{
			GameCtrl.inst.OnBattleComplete(isVictory: false);
			HadDuration = false;
		});
	}

	public override void Clear()
	{
		base.Clear();
		_gridTarget = null;
		HadDuration = true;
	}
}
