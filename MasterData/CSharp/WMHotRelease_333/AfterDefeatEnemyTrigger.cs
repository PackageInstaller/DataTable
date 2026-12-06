public class AfterDefeatEnemyTrigger : BaseTrigger
{
	private int _skillId = -1;

	private DamageType _damageType;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("skill_id"))
		{
			_skillId = int.Parse(data.SkillParamDic.get_Item("skill_id").ToString());
		}
		if (data.SkillParamDic.ContainsKey("damage_type"))
		{
			_damageType = (DamageType)int.Parse(data.SkillParamDic.get_Item("damage_type").ToString());
		}
		InitEventListenerInfo(4, OnUnitDead, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 4);
		return PerformData.NextPerform[0];
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId == _unit.model.dynamicId && (_skillId == -1 || battleUnitDeadEvtParam.skillId == _skillId) && (_skillId != -1 || _damageType == DamageType.None || battleUnitDeadEvtParam.damageType == _damageType) && _skillDriver != null)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = _unit;
			battleData.Target = _unit;
			_skillDriver.DriverExcute(battleUnitDeadEvtParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 4);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
