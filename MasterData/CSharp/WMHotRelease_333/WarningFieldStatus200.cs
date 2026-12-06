using System.Collections.Generic;
using UnityEngine;

public class WarningFieldStatus200 : WarningFieldStatusBase, IWarningBuff, ICounter
{
	public delegate void ChangeRawWarningCommandDelegate(RawWarningCommand rawWarningCommand);

	public delegate void ChangeWarinFieldDelegate(WarningFieldStatus200 warningFieldStatus200, ShowWainingField showWainingField);

	public delegate void ChangeWarinCountDelegate(WarningFieldStatus200 warningFieldStatus200);

	private ArmyType _targetType = ArmyType.Undefined;

	private string _attackTimelineName = string.Empty;

	private int _maxTriCountPerRoundForSameTarget;

	public static ChangeRawWarningCommandDelegate ChangeRawWarningCommand;

	public static ChangeWarinFieldDelegate ChangeWarinField;

	public static ChangeWarinCountDelegate ChangeWarinCount;

	protected AnimCtrollerType _revertAnimCtrl = AnimCtrollerType.None;

	private IndicatorDir _dir;

	private ShowWainingField _warningField;

	private List<GridVector> _warnPos = new List<GridVector>();

	private Dictionary<int, int> _tempInfo = new Dictionary<int, int>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_curCoundAttackedInfo.Clear();
		_tempInfo.Clear();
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
		_dir = statusData.IndicatorDir;
		if (_dir == IndicatorDir.None)
		{
			_dir = ((Target.model.faceTo != FaceTo.Right) ? IndicatorDir.Left : IndicatorDir.Right);
		}
		InitEventListenerInfo(45, OnWarningCheck, this);
		InitEventListenerInfo(16, OnStaticSelectUnit, this);
	}

	public void AddMaxCount(int count)
	{
		_warningCount += count;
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
		_warnPos = _warningField.GetGridVectors(Target, _dir);
		_warningField.ShowFieldGrid(Target, _dir);
		WMTimer.Delay(1f, () =>
		{
			_warningField.HideFieldGrid();
		});
		_revertAnimCtrl = Target.view.curAnimCtrlType;
		Target.view.SwitchAnimCtrl(GetWarningAnimCtrlType("SkillAppend_1"));
	}

	protected override void OnUnitActEnd()
	{
		base.OnUnitActEnd();
		_tempInfo.Clear();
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
		else
		{
			_attacker.view.SwitchAnimCtrl(AnimCtrollerType.Normal);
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

	private void OnWarningCheck(int id, IParam param)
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
		if (Target.model.IsEnemyForce(target.model) && (_targetType == ArmyType.Undefined || target.model.ArmyTypes.Contains(_targetType)) && (!_tempInfo.ContainsKey(target.model.dynamicId) || _tempInfo.get_Item(target.model.dynamicId) < _maxTriCountPerRoundForSameTarget) && (!_curCoundAttackedInfo.ContainsKey(target.model.dynamicId) || _curCoundAttackedInfo.get_Item(target.model.dynamicId) < _maxTriCountPerRoundForSameTarget) && WarningCheckTrigger.CheckPosInWarningField(target, _warnPos))
		{
			_attacker.view.bottomBar?.ShowWarningAlert();
			WaitPerformData.Create(attackWarningCheckParam.PerformData, Define.WarningAlertShowTime);
			RawWarningCommand.CreateAndExcute(attackWarningCheckParam.PerformData, Target, target, 1, _forcePercent, StatusId, _attackTimelineName, _statusInfo.AppendStatus);
		}
	}

	public ShowWainingField GetWarningField()
	{
		return _warningField;
	}

	public void ChangeWarningField(int warningDis, int fieldWidth, int fieldHeight)
	{
		_warningField.Reload(warningDis, fieldWidth, fieldHeight);
		_warnPos = _warningField.GetGridVectors(Target, _dir);
	}
}
