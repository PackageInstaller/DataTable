public class Skill40123Buff : PassiveSkillCtrl
{
	private int _count;

	private SkillCounter _curCounter;

	private int _distance;

	private int _buffId;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_buffId = int.Parse(_skill.skBase.SkillParameter[0]);
		_count = int.Parse(_skill.skBase.SkillParameter[2]);
		_distance = int.Parse(_skill.skBase.SkillParameter[1]);
		_curCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curCounter.SetTimes(_count);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 0);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (!beforeDamageParam.Target.BuffContainer.CheckHadBuff(_buffId))
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (!(unitCtrl == null) && _unit.model.pos.ManhattanDistanceTo(unitCtrl.model.pos) <= _distance && _curCounter.GetCounterTimes() > 0 && beforeDamageParam.Type == DamageType.AttackDamage && beforeDamageParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			Face virtualFaceTo = FaceHelper.GetVirtualFaceTo(_unit, unitCtrl);
			if (virtualFaceTo != Face.Behind)
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.IsDodge = true;
				_curCounter.RawChangeCount(beforeDamageParam.PerformData, isSet: false, -1);
			}
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		_curCounter.SetTimes(_count);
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
		_skillEventListener.RawRemoveListener(performData, 0);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_curCounter.Clear();
	}
}
