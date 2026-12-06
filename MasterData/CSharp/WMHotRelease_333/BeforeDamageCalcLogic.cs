public class BeforeDamageCalcLogic : BaseSkillLogic
{
	private DamageType _damageType;

	private bool _needRefreshAttacker = true;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_damageType = (DamageType)int.Parse(data.SkillParamDic.get_Item("damage_type").ToString());
		if (data.SkillParamDic.ContainsKey("need_refresh_attacker"))
		{
			_needRefreshAttacker = data.SkillParamDic.get_Item("need_refresh_attacker").ToString() == "1";
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl target = inputData.Target;
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		if (_needRefreshAttacker)
		{
			previewUnit.RefreshAttribute(_unit);
		}
		data.TryAddPreviewUnit(target);
		BeforeDamageParam eventParamData = BattleDataPool.Inst.GetEventParamData<BeforeDamageParam>();
		eventParamData.Type = _damageType;
		eventParamData.SkillId = PerformData.SkillId;
		eventParamData.ShootWay = _unit.UnitAI.GetWeaponShootWay(_damageType == DamageType.AttackBackDamage);
		eventParamData.AttackerId = ((!(_unit == null)) ? _unit.model.dynamicId : (-1));
		eventParamData.Target = target;
		eventParamData.PerformData = data;
		BattleEventSystem.Inst.DispatchEvent(43, eventParamData);
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
		return PerformData.NextPerform[0];
	}
}
