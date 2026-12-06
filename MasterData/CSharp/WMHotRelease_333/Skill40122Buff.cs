public class Skill40122Buff : PassiveSkillCtrl
{
	private int _addPercent;

	private int _buffId1;

	private int _buffId2;

	private int _buffId3;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_buffId1 = int.Parse(_skill.skBase.SkillParameter[0]);
		_buffId2 = int.Parse(_skill.skBase.SkillParameter[1]);
		_buffId3 = int.Parse(_skill.skBase.SkillParameter[2]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[3]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _dynamicId && beforeDamageParam.Type != DamageType.RecoverHp && beforeDamageParam.Type != DamageType.RecoverArmor && beforeDamageParam.Type != DamageType.SkillRecover && beforeDamageParam.Type != DamageType.NormalRecover)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(_unit.model.dynamicId);
			if (DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type) && _unit.BuffContainer.CheckHadBuff(_buffId1))
			{
				previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(0));
			}
			if (beforeDamageParam.Target.BuffContainer.CheckHadBuff(_buffId2) || beforeDamageParam.Target.BuffContainer.CheckHadBuff(_buffId3))
			{
				previewUnit.DamageChangePercent += _addPercent;
			}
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
	}
}
