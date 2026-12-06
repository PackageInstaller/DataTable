public class DX51PerformData : BattlePerformData
{
	private MapGridItemCtrl _gridTarget;

	private bool _isVectory = true;

	public DX51PerformData()
	{
		HadDuration = true;
	}

	public void Init(MapGridItemCtrl gridTarget, bool isVectory)
	{
		_gridTarget = gridTarget;
		_isVectory = isVectory;
	}

	public override void OnPerform()
	{
		SelectGridManager.inst.RecycleAll();
		PathIndicator.inst.Hide();
		MapGridLayout.inst.CreateEffectOnGrid(_gridTarget, "Effect/BattleFieldEffect/dige_zhiding.prefab");
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		WMTimer.Delay(1.5f, () =>
		{
			GameCtrl.inst.OnBattleComplete(_isVectory);
			HadDuration = false;
		});
	}

	public override void Clear()
	{
		base.Clear();
		_gridTarget = null;
		_isVectory = true;
		HadDuration = true;
	}
}
