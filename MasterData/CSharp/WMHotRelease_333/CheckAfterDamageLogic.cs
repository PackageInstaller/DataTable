public class CheckAfterDamageLogic : BaseSkillLogic
{
	private DamageType _damageType;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_damageType = (DamageType)int.Parse(data.SkillParamDic.get_Item("damage_type").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl target = inputData.Target;
		data.TryAddPreviewUnit(_unit);
		data.TryAddPreviewUnit(target);
		OnAfterDamageEventParam eventParamData = BattleDataPool.Inst.GetEventParamData<OnAfterDamageEventParam>();
		eventParamData.damageType = _damageType;
		eventParamData.SkillId = PerformData.SkillId;
		eventParamData.attacker = _unit;
		eventParamData.target = target;
		eventParamData.PerformData = data;
		if (inputData.HitPos != null)
		{
			eventParamData.hitPos = inputData.HitPos;
		}
		else
		{
			eventParamData.hitPos = target.model.pos;
		}
		BattleEventSystem.Inst.DispatchEvent(59, eventParamData);
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
		return PerformData.NextPerform[0];
	}
}
