using System.Collections.Generic;
using UnityEngine;

public class WarningFieldStatus_88Pao : WarningFieldStatusBase, IWarningBuff, ICounter
{
	protected ArmyType _targetType = ArmyType.Undefined;

	protected string _attackTimelineAir = "Warn_airattack";

	protected string _attackTimelineGround = "Warn_groundattack";

	protected int _maxTriCountPerRoundForSameTarget;

	protected AnimCtrollerType _revertAnimCtrl = AnimCtrollerType.SFG_Attack;

	protected AnimCtrollerType _warningAnimCtrl = AnimCtrollerType.Common_Warn;

	private ShowWainingField _warningField;

	private List<GridVector> _warnPos = new List<GridVector>();

	private SkillInfo _skill;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_skill = attacker.skillCtrl.GetActiveSkill(10091).SkillInfo;
		_curCoundAttackedInfo.Clear();
		_targetType = (ArmyType)int.Parse(_statusInfo.ParamArr[0]);
		_forcePercent = int.Parse(_statusInfo.ParamArr[1]);
		_warningField = new ShowWainingField();
		_maxTriCountPerRoundForSameTarget = 1;
		BaseSkillStatus status = Target.BuffContainer.GetStatus(207);
		if (status != null)
		{
			_warningCount = status.GetLayer();
		}
		_warnPos.Clear();
		GridVector pos = _attacker.model.pos;
		_warnPos.AddRange(SkillIndicator.GetSkillRange(_attacker.model, _skill.skBase, _attacker.model.pos).GetRedPos(pos));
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
		WMTimer.Delay(1f, () =>
		{
			_warningField.HideFieldGrid();
		});
		if (_warningAnimCtrl != AnimCtrollerType.None)
		{
			Target.view.SwitchAnimCtrl(_warningAnimCtrl);
		}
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
		if (_revertAnimCtrl != AnimCtrollerType.None)
		{
			_attacker.view.SwitchAnimCtrl(_revertAnimCtrl);
		}
	}

	private void OnStaticSelectUnit(int id, IParam param)
	{
		BattleStaticSelectUnitEvtParam battleStaticSelectUnitEvtParam = param as BattleStaticSelectUnitEvtParam;
		if (battleStaticSelectUnitEvtParam.DynamicId == Target.model.dynamicId && !Target.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			if (battleStaticSelectUnitEvtParam.IsStart)
			{
				ShowFieldGrid();
			}
			else
			{
				_warningField.HideFieldGrid();
			}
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
			_attacker.view.bottomBar?.ShowWarningAlert();
			WaitPerformData.Create(attackWarningCheckParam.PerformData, Define.WarningAlertShowTime);
			string attackTimelineName = ((!Target.model.ArmyTypes.Contains(ArmyType.Air)) ? _attackTimelineGround : _attackTimelineAir);
			ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(10091);
			if (activeSkill.SkillInfo.Lv >= 2 && _statusInfo.AppendStatus != null && _statusInfo.AppendStatus.Count > 0)
			{
				RawWarningCommand.CreateAndExcute(attackWarningCheckParam.PerformData, Target, target, 1, _forcePercent, StatusId, attackTimelineName, _statusInfo.AppendStatus);
			}
			else
			{
				RawWarningCommand.CreateAndExcute(attackWarningCheckParam.PerformData, Target, target, 1, _forcePercent, StatusId, attackTimelineName, null);
			}
			RawReduceBuffLayerCommand.CreateAndExcute(attackWarningCheckParam.PerformData, Target, 207, 1);
		}
	}
}
