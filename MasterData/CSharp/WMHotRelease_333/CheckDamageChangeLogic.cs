public class CheckDamageChangeLogic : BaseSkillLogic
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
		PreviewUnit previewUnit = data.TryAddPreviewUnit(target);
		DamageChangeParam eventParamData = BattleDataPool.Inst.GetEventParamData<DamageChangeParam>();
		eventParamData.Type = _damageType;
		eventParamData.SkillId = PerformData.SkillId;
		eventParamData.ShootWay = _unit.UnitAI.GetWeaponShootWay(_damageType == DamageType.AttackBackDamage);
		eventParamData.AttackerId = ((!(_unit == null)) ? _unit.model.dynamicId : (-1));
		eventParamData.Target = target;
		eventParamData.PerformData = data;
		BattleEventSystem.Inst.DispatchEvent(105, eventParamData);
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
		return PerformData.NextPerform[0];
	}
}
