public class UnitDeadLogic : BaseSkillLogic
{
	private bool _isSelf = true;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_isSelf = data.SkillParamDic.get_Item("is_self").ToString() == "1";
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl unit = ((!_isSelf) ? inputData.Target : _unit);
		RawUnitDeadCommand.CreateAndExcute(data, unit, _unit.model.dynamicId, DamageType.None, forceDead: true);
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
