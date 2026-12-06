using System.Collections.Generic;
using UnityEngine;

public class WarningFieldStatus : WarningFieldStatusBase, IWarningBuff, ICounter
{
	protected ArmyType _targetType = ArmyType.Undefined;

	protected string _attackTimelineName = string.Empty;

	protected int _maxTriCountPerRoundForSameTarget;

	protected AnimCtrollerType _revertAnimCtrl = AnimCtrollerType.None;

	protected AnimCtrollerType _warningAnimCtrl = AnimCtrollerType.None;

	private IndicatorDir _dir;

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
		_warningField.Init(_statusInfo);
		if (_statusInfo.ParamArr.Length == 8)
		{
			_attackTimelineName = _statusInfo.ParamArr[7];
		}
		_revertAnimCtrl = AnimCtrollerType.Normal;
		_warningAnimCtrl = GetWarningAnimCtrlType("SkillAppend_1");
		_dir = statusData.IndicatorDir;
		if (_dir == IndicatorDir.None)
		{
			_dir = ((Target.model.faceTo != FaceTo.Right) ? IndicatorDir.Left : IndicatorDir.Right);
		}
		InitEventListenerInfo(45, OnWarningCheck, this);
		InitEventListenerInfo(16, OnStaticSelectUnit, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 45);
		AddEventListener(performData, 16);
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
			_warningField.ShowFieldGrid(Target, _dir);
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

	public override void ShowUnitAddBuffEffect()
	{
		base.ShowUnitAddBuffEffect();
		_warnPos = _warningField.GetGridVectors(Target, _dir);
		_warningField.ShowFieldGrid(Target, _dir);
		WMTimer.Delay(1f, () =>
		{
			_warningField.HideFieldGrid();
		});
		if (_warningAnimCtrl != AnimCtrollerType.None)
		{
			Target.view.SwitchAnimCtrl(_warningAnimCtrl);
		}
	}

	private void OnStaticSelectUnit(int id, IParam param)
	{
		BattleStaticSelectUnitEvtParam battleStaticSelectUnitEvtParam = param as BattleStaticSelectUnitEvtParam;
		if (battleStaticSelectUnitEvtParam.DynamicId == Target.model.dynamicId && !Target.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			if (battleStaticSelectUnitEvtParam.IsStart)
			{
				_warningField.ShowFieldGrid(Target, _dir);
			}
			else
			{
				_warningField.HideFieldGrid();
			}
		}
	}

	protected virtual void OnWarningCheck(int id, IParam param)
	{
		if (Target.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			return;
		}
		AttackWarningCheckParam attackWarningCheckParam = param as AttackWarningCheckParam;
		BaseUnitCtrl target = attackWarningCheckParam.Target;
		if (Target.model.AttackDisabled)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("攻击被禁用了，不能触发警戒");
			}
		}
		else if (Target.model.IsEnemyForce(target.model) && (_targetType == ArmyType.Undefined || target.model.ArmyTypes.Contains(_targetType)) && (!_curCoundAttackedInfo.ContainsKey(target.model.dynamicId) || _curCoundAttackedInfo.get_Item(target.model.dynamicId) < _maxTriCountPerRoundForSameTarget) && WarningCheckTrigger.CheckPosInWarningField(target, _warnPos))
		{
			_attacker.view.bottomBar?.ShowWarningAlert();
			WaitPerformData.Create(attackWarningCheckParam.PerformData, Define.WarningAlertShowTime);
			RawWarningCommand.CreateAndExcute(attackWarningCheckParam.PerformData, Target, target, 1, _forcePercent, StatusId, _attackTimelineName, _statusInfo.AppendStatus);
		}
	}
}
