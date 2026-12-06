public class ExtraMoveLogic : BaseSkillLogic
{
	private int _moveValue;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_moveValue = int.Parse(data.SkillParamDic.get_Item("move_value").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
		extraMoveEventParam.SkillId = PerformData.SkillId;
		extraMoveEventParam.Attacker = _unit;
		extraMoveEventParam.MoveValue = _moveValue;
		data.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
