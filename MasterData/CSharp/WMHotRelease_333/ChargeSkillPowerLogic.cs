public class ChargeSkillPowerLogic : BaseSkillLogic
{
	private int _skillId;

	private int _power;

	private bool _isSelf;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_skillId = int.Parse(data.SkillParamDic.get_Item("skill_id").ToString());
		_power = int.Parse(data.SkillParamDic.get_Item("power").ToString());
		if (data.SkillParamDic.ContainsKey("is_self"))
		{
			_isSelf = data.SkillParamDic.get_Item("is_self").ToString() == "1";
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl baseUnitCtrl = inputData.Target;
		if (_isSelf)
		{
			baseUnitCtrl = _unit;
		}
		if (baseUnitCtrl.model.IsDead || (int)baseUnitCtrl.model.Hp < 0)
		{
			return PerformData.NextPerform[0];
		}
		ChargePowerData battleData = BattleDataPool.Inst.GetBattleData<ChargePowerData>();
		battleData.Init(baseUnitCtrl, _skillId, _power);
		battleData.PreExcute();
		data.AppendPerform(battleData);
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_skillId = 0;
		_power = 0;
	}
}
