public class UnitRetreatData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	private int _winPoint;

	public void Init(BaseUnitCtrl unit, int winPoint)
	{
		_unit = unit;
		_winPoint = winPoint;
	}

	public override void PreExcute()
	{
	}

	public override void OnPerform()
	{
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(_unit.model.pos);
		if (byPos.block != null)
		{
			byPos.block.blockView.PlayOnceEffect();
		}
		MapLightCtrl.inst.LightOffForRole(quickly: true);
		BattleUI.inst.UpdateShowEnemyCount();
		BattleEventParam.BattleUnitRetreatEvtParam.dynamicId = _unit.model.dynamicId;
		BattleEventParam.BattleUnitRetreatEvtParam.cardId = _unit.model.cardId;
		BattleEventParam.BattleUnitRetreatEvtParam.winPoint = _winPoint;
		BattleEventSystem.Inst.DispatchEvent(18, BattleEventParam.BattleUnitRetreatEvtParam);
		_unit.Remove();
	}

	public override void Undo()
	{
		base.Undo();
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_winPoint = 0;
	}
}
