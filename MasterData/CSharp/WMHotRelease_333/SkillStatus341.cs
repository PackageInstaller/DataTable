using System.Collections.Generic;
using UnityEngine;

public class SkillStatus341 : BaseSkillStatus, IWarningBuff, ICounter
{
	protected string _attackTimelineAir = "Warn_airattack";

	protected string _attackTimelineGround = "Warn_groundattack";

	private int _range = 2;

	protected int _warningCount;

	protected int _forcePercent;

	protected int _maxTriCountPerRoundForSameTarget;

	protected AnimCtrollerType _revertAnimCtrl = AnimCtrollerType.None;

	protected AnimCtrollerType _warningAnimCtrl = AnimCtrollerType.Common_Warn;

	private ShowWainingField _warningField;

	private List<GridVector> _warnPos = new List<GridVector>();

	protected Dictionary<int, int> _curCoundAttackedInfo = new Dictionary<int, int>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_curCoundAttackedInfo.Clear();
		_range = int.Parse(_statusInfo.ParamArr[0]);
		_forcePercent = int.Parse(_statusInfo.ParamArr[1]);
		_warningCount = int.Parse(_statusInfo.ParamArr[3]);
		_warningField = new ShowWainingField();
		_maxTriCountPerRoundForSameTarget = 1;
		_revertAnimCtrl = Target.view.curAnimCtrlType;
		_warningAnimCtrl = AnimCtrollerType.Common_Warn;
		_warnPos.Clear();
		GridVector pos = _attacker.model.pos;
		SkillSearchUnitAroundPos skillSearchUnitAroundPos = new SkillSearchUnitAroundPos(2, isManhattan: true);
		_warnPos.AddRange(skillSearchUnitAroundPos.OnSearchGridPos(pos));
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

	protected override void OnUnitActEnd()
	{
		base.OnUnitActEnd();
		_curCoundAttackedInfo.Clear();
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
		_warnPos.Clear();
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
		if (Target.model.IsEnemyForce(target.model) && (!_curCoundAttackedInfo.ContainsKey(target.model.dynamicId) || _curCoundAttackedInfo.get_Item(target.model.dynamicId) < _maxTriCountPerRoundForSameTarget) && WarningCheckTrigger.CheckPosInWarningField(target, _warnPos))
		{
			string attackTimelineName = ((!target.model.ArmyTypes.Contains(ArmyType.Air)) ? _attackTimelineGround : _attackTimelineAir);
			RawWarningCommand.CreateAndExcute(attackWarningCheckParam.PerformData, Target, target, 1, _forcePercent, StatusId, attackTimelineName, null);
		}
	}

	public void RecordAttackUnit(int dynamicId)
	{
		if (_curCoundAttackedInfo.ContainsKey(dynamicId))
		{
			_curCoundAttackedInfo.get_Item(dynamicId)++;
		}
		else
		{
			_curCoundAttackedInfo.Add(dynamicId, 1);
		}
	}

	public void RemoveAttackUnit(int dynamicId)
	{
		if (_curCoundAttackedInfo.ContainsKey(dynamicId))
		{
			_curCoundAttackedInfo.get_Item(dynamicId)--;
			if (_curCoundAttackedInfo.get_Item(dynamicId) == 0)
			{
				_curCoundAttackedInfo.Remove(dynamicId);
			}
		}
	}

	public void ChangeCount(int num)
	{
		_warningCount += num;
	}

	public void RevertCount(int num)
	{
		_warningCount -= num;
	}

	public int CurrentCount()
	{
		return _warningCount;
	}
}
