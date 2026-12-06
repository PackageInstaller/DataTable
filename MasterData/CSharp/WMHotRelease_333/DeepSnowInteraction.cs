public class DeepSnowInteraction
{
	private BaseUnitCtrl _lastUnit;

	private GridVector _lastPos;

	private GridVector _lastStayEffPos;

	public DeepSnowInteraction()
	{
		if (BattleEventSystem.Inst != null)
		{
			BattleEventSystem.Inst.AddEventListener(106, OnUnitViewMove, this);
		}
	}

	public void Destroy()
	{
	}

	private void OnUnitViewMove(int id, IParam param)
	{
		UnitViewMoveParam unitViewMoveParam = param as UnitViewMoveParam;
		GridVector pos = unitViewMoveParam.pos;
		BaseUnitCtrl unit = unitViewMoveParam.unit;
		if (unit.model.ArmyTypes.Contains(ArmyType.Air))
		{
			return;
		}
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
		if (byPos == null || !byPos.data.isDeepSnow)
		{
			_lastPos = GridVector.INVALID;
			return;
		}
		if (_lastUnit != unit)
		{
			_lastUnit = unit;
			_lastPos = GridVector.INVALID;
		}
		if (pos == _lastPos)
		{
			return;
		}
		BlockUnitCtrl block = byPos.block;
		if (!(block == null))
		{
			BlockUnitView blockUnitView = block.view as BlockUnitView;
			blockUnitView.PlayTouchEff();
			_lastPos = pos;
			if (unitViewMoveParam.isStay)
			{
				blockUnitView.PlayLoopEff();
			}
		}
	}
}
