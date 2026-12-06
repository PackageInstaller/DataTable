public class Skill40137 : PassiveSkillCtrl, IDefenseAreaSkill
{
	private int _statusId;

	private int _range;

	private int _addDamagePercent;

	private int _specialAddDamagePercent = -1;

	private SkillFlag _ignoreAreaLimit;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId = int.Parse(_skill.skBase.SkillParameter[0]);
		_range = int.Parse(_skill.skBase.SkillParameter[1]);
		_addDamagePercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_specialAddDamagePercent = int.Parse(_skill.skBase.SkillParameter[3]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_ignoreAreaLimit = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Type == DamageType.RecoverHp || beforeDamageParam.Type == DamageType.RecoverArmor || beforeDamageParam.Type == DamageType.SkillRecover || beforeDamageParam.Type == DamageType.NormalRecover)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (!(unitCtrl == null) && !_unit.model.IsEnemyForce(unitCtrl.model) && _unit.model.pos.ManhattanDistanceTo(unitCtrl.model.pos) <= _range && beforeDamageParam.Target.BuffContainer.CheckHadBuff(_statusId))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			if (unitCtrl.model.DefenceArea == DefenceArea.PuLuShi || _ignoreAreaLimit.GetFlag())
			{
				previewUnit.DamageChangePercent += _specialAddDamagePercent;
			}
			previewUnit.DamageChangePercent += _addDamagePercent;
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_ignoreAreaLimit.Clear();
	}

	public void UnlockLimit()
	{
		_ignoreAreaLimit.SetFlag(flag: true);
	}

	public void UnlockLimitInBattle(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: true);
	}

	public void RevertLimit(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: false);
	}
}
