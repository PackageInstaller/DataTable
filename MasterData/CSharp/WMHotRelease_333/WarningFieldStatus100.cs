using System.Collections.Generic;
using UnityEngine;

public class WarningFieldStatus100 : WarningFieldStatusBase, IWarningBuff, ICounter
{
	protected ArmyType _targetType = ArmyType.Undefined;

	protected string _attackTimelineName = string.Empty;

	protected int _maxTriCountPerRoundForSameTarget;

	private int _maxRange;

	private int _minRange;

	protected AnimCtrollerType _revertAnimCtrl = AnimCtrollerType.None;

	protected AnimCtrollerType _warningAnimCtrl = AnimCtrollerType.None;

	private ShowWainingField _warningField;

	protected List<GridVector> _warningPos = new List<GridVector>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_curCoundAttackedInfo.Clear();
		_targetType = (ArmyType)int.Parse(_statusInfo.ParamArr[0]);
		_forcePercent = int.Parse(_statusInfo.ParamArr[1]);
		_maxTriCountPerRoundForSameTarget = int.Parse(_statusInfo.ParamArr[2]);
		_warningCount = int.Parse(_statusInfo.ParamArr[3]);
		string[] array = _statusInfo.ParamArr[4].Split(',');
		_maxRange = int.Parse(array[0]);
		_maxRange = Mathf.Max(_maxRange, 1);
		if (array.Length > 1)
		{
			_minRange = int.Parse(array[1]);
		}
		if (_statusInfo.ParamArr.Length >= 6)
		{
			_attackTimelineName = _statusInfo.ParamArr[5];
		}
		_warningField = new ShowWainingField();
		_revertAnimCtrl = AnimCtrollerType.None;
		_warningAnimCtrl = AnimCtrollerType.None;
		_warningPos.Clear();
		_warningPos = GridVectorHelper.GetRangeGrids(_maxRange, Target.model.pos, _minRange);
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
			Target.view.SwitchAnimCtrl(_revertAnimCtrl);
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
		_warningField.ShowFieldGrid(_warningPos, Target.model.pos);
	}

	public virtual void OnWarningCheck(int id, IParam param)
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
		if (Target.model.IsEnemyForce(target.model) && (_targetType == ArmyType.Undefined || target.model.ArmyTypes.Contains(_targetType)) && (!_curCoundAttackedInfo.ContainsKey(target.model.dynamicId) || _curCoundAttackedInfo.get_Item(target.model.dynamicId) < _maxTriCountPerRoundForSameTarget) && WarningCheckTrigger.CheckPosInWarningField(target, _warningPos))
		{
			_attacker.view.bottomBar?.ShowWarningAlert();
			WaitPerformData.Create(attackWarningCheckParam.PerformData, Define.WarningAlertShowTime);
			RawWarningCommand.CreateAndExcute(attackWarningCheckParam.PerformData, Target, target, 1, _forcePercent, StatusId, _attackTimelineName, _statusInfo.AppendStatus);
		}
	}
}
