public class BeforeRepairLogic : BaseSkillLogic
{
	private DamageType _damageType;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_damageType = (DamageType)int.Parse(data.SkillParamDic.get_Item("repair_type").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		RepairValueCheckParam eventParamData = BattleDataPool.Inst.GetEventParamData<RepairValueCheckParam>();
		eventParamData.Type = _damageType;
		eventParamData.SkillId = PerformData.SkillId;
		eventParamData.Attacker = _unit;
		eventParamData.Target = inputData.Target;
		eventParamData.PerformData = data;
		BattleEventSystem.Inst.DispatchEvent(51, eventParamData);
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
		return PerformData.NextPerform[0];
	}
}
