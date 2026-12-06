public class Skill45236 : PassiveSkillCtrl
{
	private int _skillId = 20101;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		SPGSetupData battleData = BattleDataPool.Inst.GetBattleData<SPGSetupData>();
		battleData.Unit = _unit;
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		if (_unit.model.CommandSkill != null)
		{
			ChangeActiveSkillData.RawChangeActiveSkillData(performData, _unit, _unit.model.CommandSkill.ID, _skillId, refreshSkilCD: false, SkillMode.Command);
		}
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _dynamicId && beforeDamageParam.Type != DamageType.RecoverHp && beforeDamageParam.Type != DamageType.RecoverArmor && beforeDamageParam.Type != DamageType.SkillRecover && beforeDamageParam.Type != DamageType.NormalRecover)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(_unit.model.dynamicId);
			previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(1).Id);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
