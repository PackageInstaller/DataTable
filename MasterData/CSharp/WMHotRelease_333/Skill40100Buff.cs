using System.Collections.Generic;

public class Skill40100Buff : PassiveSkillCtrl
{
	private int _count;

	private SkillCounter _curCounter;

	private int _probability = 50;

	private SkillEventListener _skillEventListener;

	private List<int> _status1IdList = new List<int> { 216, 217, 218, 348, 349 };

	private int _status2Id = 436;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_count = int.Parse(_skill.skBase.SkillParameter[0]);
		_probability = int.Parse(_skill.skBase.SkillParameter[1]);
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
		if (_curCounter.GetCounterTimes() <= 0 || beforeDamageParam.Type != DamageType.AttackDamage || beforeDamageParam.Target.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (unitCtrl == null || !unitCtrl.model.ArmyTypes.Contains(ArmyType.Air))
		{
			return;
		}
		bool flag = _unit.BuffContainer.CheckHadBuff(_status2Id);
		bool flag2 = false;
		if (flag)
		{
			foreach (int status1Id in _status1IdList)
			{
				if (_unit.BuffContainer.CheckHadBuff(status1Id))
				{
					flag2 = true;
					break;
				}
			}
		}
		if ((flag2 && flag2) || FaceHelper.GetVirtualFaceTo(_unit, unitCtrl) != Face.Front)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(beforeDamageParam.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_probability))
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
