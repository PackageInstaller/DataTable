public class ExtraActionLogic : BaseSkillLogic
{
	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
		enterExtraActionParam.Attacker = _unit;
		data.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
