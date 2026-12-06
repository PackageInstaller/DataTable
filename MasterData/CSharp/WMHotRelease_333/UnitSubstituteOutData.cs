public class UnitSubstituteOutData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	public void Init(BaseUnitCtrl unit)
	{
		_unit = unit;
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
		BattleEventParam.BattleUnitRetreatEvtParam.dynamicId = _unit.model.dynamicId;
		BattleEventParam.BattleUnitRetreatEvtParam.cardId = _unit.model.cardId;
		BattleEventParam.BattleUnitRetreatEvtParam.winPoint = 0;
		BattleEventSystem.Inst.DispatchEvent(19, BattleEventParam.BattleUnitRetreatEvtParam);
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
	}
}
