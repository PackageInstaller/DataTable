using System.Collections.Generic;
using Game.Render.skill;
using UnityEngine;

public class SkillStatus299 : WarningFieldStatusBase, ICounter, IWarningBuff
{
	private ArmyType _targetType = ArmyType.Land;

	private string _attackTimelineName = "Skill_2b_erect";

	private string _defenseTimelineName = "Skill_2_DEF_erect";

	private string _repairTimelineName = "Skill_2d_erect";

	private int _maxWarningCount = 2;

	private int _maxDefenseCount = 2;

	private SkillCounter _defenseCounter;

	private int _defensePerformCount;

	private int _defensePercent = 50;

	private int _repairPercent = 50;

	private int _warningRange = 2;

	private AnimCtrollerType _revertAnimCtrl = AnimCtrollerType.None;

	private AnimCtrollerType _warningAnimCtrl = AnimCtrollerType.None;

	private SkillRender _defenseTimeline;

	private ShowWainingField _warningField;

	private SkillSearchUnitAroundPos _searchComponent;

	private List<GridVector> _warnPos = new List<GridVector>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_maxDefenseCount = int.Parse(_statusInfo.ParamArr[0]);
		_defensePercent = int.Parse(_statusInfo.ParamArr[1]);
		_defenseCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_defenseCounter.SetTimes(_maxDefenseCount);
		_defensePerformCount = _maxDefenseCount;
		_maxWarningCount = int.Parse(_statusInfo.ParamArr[2]);
		_forcePercent = int.Parse(_statusInfo.ParamArr[3]);
		_warningCount = _maxWarningCount;
		_repairPercent = int.Parse(_statusInfo.ParamArr[4]);
		_warningField = new ShowWainingField();
		_searchComponent = new SkillSearchUnitAroundPos(_warningRange, isManhattan: true);
		_revertAnimCtrl = AnimCtrollerType.SFG_Attack;
		_warningAnimCtrl = AnimCtrollerType.B4_Warning;
		InitEventListenerInfo(45, OnWarningCheck, this);
		InitEventListenerInfo(16, OnStaticSelectUnit, this);
		InitEventListenerInfo(43, OnBeforeDamage, this);
		InitEventListenerInfo(126, OnHitPerform, this);
		InitEventListenerInfo(88, OnBeforeChangeRound, this);
		InitEventListenerInfo(107, OnCheckReplaceTimeline, this);
		Dictionary<int, PassiveSkillCtrl> allPassivSkill = Target.skillCtrl.GetAllPassivSkill();
		if (allPassivSkill.ContainsKey(40159))
		{
			Skill40159 skill = allPassivSkill.get_Item(40159) as Skill40159;
			if (skill.IsPausing())
			{
				CalcWarnPos();
				return;
			}
			int addWarningCount = skill.GetAddWarningCount();
			ChangeCount(addWarningCount);
			_maxWarningCount += addWarningCount;
			ChangeRange(skill.GetAddWarningRange());
		}
		else
		{
			CalcWarnPos();
		}
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 45);
		AddEventListener(performData, 16);
		AddEventListener(performData, 43);
		AddEventListener(performData, 88);
		AddEventListener(performData, 107);
		AddEventListener(performData, 126);
	}

	private void CalcWarnPos()
	{
		_warnPos.Clear();
		_searchComponent.RefreshInit(_warningRange, isManhattan: true);
		List<MapGridItemCtrl> list = _searchComponent.OnGetGrid(Target.model.pos);
		for (int i = 0; i < list.Count; i++)
		{
			_warnPos.Add(list.get_Item(i).gridPos);
		}
	}

	protected override void OnUnitActEnd()
	{
	}

	public override void OnPause()
	{
		base.OnPause();
		_warningField.HideFieldGrid();
	}

	public override bool OnPauseFinish()
	{
		bool flag = base.OnPauseFinish();
		if (flag)
		{
			_warningField.ShowFieldGrid(_warnPos, Target.model.pos);
		}
		return flag;
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 45);
		RemoveEventListener(performData, 16);
		RemoveEventListener(performData, 43);
		RemoveEventListener(performData, 88);
		RemoveEventListener(performData, 107);
		RemoveEventListener(performData, 126);
	}

	public override void Destroy()
	{
		base.Destroy();
		_warningField.HideFieldGrid();
		_warningField.OnDestroy();
		if (_revertAnimCtrl != AnimCtrollerType.None)
		{
			_attacker.view.SwitchAnimCtrl(_revertAnimCtrl);
		}
	}

	public override void ShowUnitAddBuffEffect()
	{
		base.ShowUnitAddBuffEffect();
		_warningField.ShowFieldGrid(_warnPos, Target.model.pos);
		WMTimer.Delay(1f, () =>
		{
			_warningField.HideFieldGrid();
		});
		if (_warningAnimCtrl != AnimCtrollerType.None)
		{
			Target.view.SwitchAnimCtrl(_warningAnimCtrl);
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (_defenseCounter.GetCounterTimes() > 0 && beforeDamageParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent -= _defensePercent;
			_defenseCounter.RawChangeCount(beforeDamageParam.PerformData, isSet: false, -1);
		}
	}

	private void OnHitPerform(int id, IParam param)
	{
		IntListEvtParam intListEvtParam = param as IntListEvtParam;
		if (_defensePerformCount > 0 && intListEvtParam.param.Contains(Target.model.dynamicId))
		{
			_defenseTimeline = SkillRenderHot.CreateTimeline(Target, _defenseTimelineName, TimeLineEventCallBack, Target);
			_defenseTimeline.StartTL();
			_defensePerformCount--;
		}
	}

	private void TimeLineEventCallBack(string type, string param, GameObject anchor)
	{
		if (type != null && type == "allFinish")
		{
			if ((object)_defenseTimeline != null)
			{
				_defenseTimeline.OnAllFinish();
			}
			Target.view.SkillTimelineEnd();
			_defenseTimeline = null;
		}
	}

	private void OnBeforeChangeRound(int id, IParam param)
	{
		BeforeChangeRoundParam beforeChangeRoundParam = param as BeforeChangeRoundParam;
		_curCoundAttackedInfo.Clear();
		if (_maxWarningCount == _warningCount && _maxDefenseCount == _defenseCounter.GetCounterTimes())
		{
			int value = Mathf.FloorToInt((float)((int)Target.model.MaxArmor * _repairPercent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, Target, Target, value, onlyArmor: true);
			RawOnlyPerformCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, Target, _repairTimelineName, needInterceptPerform: false);
			Target.view.SwitchAnimCtrl(AnimCtrollerType.SFG_Attack, immediately: true);
		}
	}

	private void OnCheckReplaceTimeline(int id, IParam param)
	{
		CheckReplaceTimelineParam checkReplaceTimelineParam = param as CheckReplaceTimelineParam;
		if (checkReplaceTimelineParam.Attacker.model.dynamicId == Target.model.dynamicId)
		{
			if (checkReplaceTimelineParam.DamageType == DamageType.AttackDamage || checkReplaceTimelineParam.DamageType == DamageType.AttackBackDamage)
			{
				checkReplaceTimelineParam.NewTimelineName = "Skill_2_Attack_1_erect";
			}
			else if (checkReplaceTimelineParam.DamageType == DamageType.SkillDamage && checkReplaceTimelineParam.OldTimelineName == "Skill_1_erect")
			{
				checkReplaceTimelineParam.NewTimelineName = "Skill_2_Skill_1_erect";
			}
		}
	}

	private void OnStaticSelectUnit(int id, IParam param)
	{
		BattleStaticSelectUnitEvtParam battleStaticSelectUnitEvtParam = param as BattleStaticSelectUnitEvtParam;
		if (battleStaticSelectUnitEvtParam.DynamicId == Target.model.dynamicId)
		{
			if (battleStaticSelectUnitEvtParam.IsStart)
			{
				_warningField.ShowFieldGrid(_warnPos, Target.model.pos);
			}
			else
			{
				_warningField.HideFieldGrid();
			}
		}
	}

	private void OnWarningCheck(int id, IParam param)
	{
		AttackWarningCheckParam attackWarningCheckParam = param as AttackWarningCheckParam;
		BaseUnitCtrl target = attackWarningCheckParam.Target;
		if (Target.model.IsEnemyForce(target.model) && (_targetType == ArmyType.Undefined || target.model.ArmyTypes.Contains(_targetType)) && !_curCoundAttackedInfo.ContainsKey(target.model.dynamicId) && _warningCount > 0 && WarningCheckTrigger.CheckPosInWarningField(target, _warnPos))
		{
			RawWarningCommand.CreateAndExcute(attackWarningCheckParam.PerformData, Target, target, 1, _forcePercent, StatusId, _attackTimelineName, _statusInfo.AppendStatus);
		}
	}

	public void ChangeRange(int value)
	{
		_warningRange += value;
		CalcWarnPos();
	}
}
