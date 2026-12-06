using System.Collections.Generic;
using UnityEngine;

public class WarningFieldStatus_boss_2TL : WarningFieldStatusBase, IWarningBuff, ICounter
{
	protected ArmyType _targetType = ArmyType.Undefined;

	protected string _attackTimelineName = string.Empty;

	protected int _maxTriCountPerRoundForSameTarget;

	protected AnimCtrollerType _revertAnimCtrl;

	protected AnimCtrollerType _warningAnimCtrl = AnimCtrollerType.Skill01_Ready;

	private ShowWainingField _warningField;

	private List<GridVector> _warnPos = new List<GridVector>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_curCoundAttackedInfo.Clear();
		_targetType = (ArmyType)int.Parse(_statusInfo.ParamArr[0]);
		_forcePercent = int.Parse(_statusInfo.ParamArr[1]);
		_maxTriCountPerRoundForSameTarget = int.Parse(_statusInfo.ParamArr[2]);
		_warningCount = int.Parse(_statusInfo.ParamArr[3]);
		_warningField = new ShowWainingField();
		_warnPos.Clear();
		GridVector pos = _attacker.model.pos;
		_warnPos.AddRange(_attacker.model.curAllMainAttackPos);
		InitEventListenerInfo(45, OnWarningCheck, this);
		InitEventListenerInfo(16, OnStaticSelectUnit, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 45);
		AddEventListener(performData, 16);
	}

	public override void ShowUnitAddBuffEffect()
	{
		base.ShowUnitAddBuffEffect();
		ShowFieldGrid();
		Target.view.SwitchAnimCtrl(_warningAnimCtrl);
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
			ShowFieldGrid();
		}
		return flag;
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 45);
		RemoveEventListener(performData, 16);
	}

	public override void Destroy()
	{
		base.Destroy();
		_warningField.HideFieldGrid();
		_warningField.OnDestroy();
		_attacker.view.SwitchAnimCtrl(_revertAnimCtrl);
	}

	private void OnStaticSelectUnit(int id, IParam param)
	{
		BattleStaticSelectUnitEvtParam battleStaticSelectUnitEvtParam = param as BattleStaticSelectUnitEvtParam;
		if (battleStaticSelectUnitEvtParam.DynamicId == Target.model.dynamicId && !Target.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
		}
	}

	private void ShowFieldGrid()
	{
		_warningField.ShowFieldGrid(_warnPos, _attacker.model.pos);
	}

	protected virtual void OnWarningCheck(int id, IParam param)
	{
		if (Target.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			return;
		}
		if (Target.model.AttackDisabled)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("攻击被禁用了，不能触发警戒");
			}
			return;
		}
		AttackWarningCheckParam attackWarningCheckParam = param as AttackWarningCheckParam;
		BaseUnitCtrl target = attackWarningCheckParam.Target;
		if (Target.model.IsEnemyForce(target.model) && (_targetType == ArmyType.Undefined || target.model.ArmyTypes.Contains(_targetType)) && (!_curCoundAttackedInfo.ContainsKey(target.model.dynamicId) || _curCoundAttackedInfo.get_Item(target.model.dynamicId) < _maxTriCountPerRoundForSameTarget) && WarningCheckTrigger.CheckPosInWarningField(target, _warnPos))
		{
			RawWarningCommand.CreateAndExcute(attackWarningCheckParam.PerformData, Target, target, 1, _forcePercent, StatusId, SelectTimeline(target), null);
		}
	}

	private string SelectTimeline(BaseUnitCtrl target)
	{
		if (target.model.ArmyTypes.Contains(ArmyType.Air))
		{
			return "Skill_1b2";
		}
		return "Skill_1b";
	}
}
