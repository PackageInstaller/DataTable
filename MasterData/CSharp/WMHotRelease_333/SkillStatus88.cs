using System.Collections.Generic;
using Game.Render.Object;
using UnityEngine;

public class SkillStatus88 : BaseSkillStatus, ICounter, ITrigger
{
	private int _rangeExpandPr;

	private int _maxCount = 3;

	private int _curCount;

	private int _weaponForcePrecent;

	private int _lineId;

	private List<GridVector> _rangeExpand = new List<GridVector>();

	private List<int> _selfRecords = new List<int>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_weaponForcePrecent = int.Parse(_statusInfo.ParamArr[0]);
		_maxCount = int.Parse(_statusInfo.ParamArr[1]);
		_curCount = _maxCount;
		InitEventListenerInfo(108, OnCheckTeamWork, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 108);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 108);
	}

	public void ChangeRangeExpandPr(int probability)
	{
		_rangeExpandPr = probability;
	}

	private void OnCheckTeamWork(int id, IParam param)
	{
		if (_curCount <= 0 || Target == null)
		{
			return;
		}
		if (Target.model.AttackDisabled)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("攻击被禁用了，不能触发连携");
			}
			return;
		}
		OnCheckTeamWorkParam onCheckTeamWorkParam = param as OnCheckTeamWorkParam;
		if (onCheckTeamWorkParam.Attacker.model.dynamicId == Target.model.dynamicId || onCheckTeamWorkParam.Attacker.model.IsEnemyForce(Target.model.unitForce) || !onCheckTeamWorkParam.Attacker.model.ArmyTypes.Contains(ArmyType.Land))
		{
			return;
		}
		BaseUnitCtrl target = onCheckTeamWorkParam.Target;
		bool flag = false;
		if (_rangeExpandPr > 0)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(onCheckTeamWorkParam.PerformData);
			flag = probabilityTriggerData.GetIsTriggerByProbability(_rangeExpandPr);
		}
		if (flag)
		{
			Target.model.RefreshAllWalkAndAttackPos();
			_rangeExpand.Clear();
			_rangeExpand.AddRange(Target.model.curAllAttackablePosOffset);
			_rangeExpand.OffsetPositive(Target.model.pos);
			GridVector gridVector = FindTargetHelper.FindNearestHitPos(target.model, Target.model.pos);
			if (!_rangeExpand.ContainsGridVector(gridVector))
			{
				return;
			}
		}
		else if (!WeaponSelectAndAttackHelper.IsInMainWeaponRange(Target.model, target.model))
		{
			return;
		}
		if (WeaponSelectAndAttackHelper.IsCanAttackEnemy(Target.model, target.model, attackBack: false) && !FindTargetHelper.IsAttackBlock(Target.model, Target.model.pos, target.model.pos, useMainWeapon: true) && !Target.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			if (NeedShowTriggerTip())
			{
				RawImgTipCommand.CreateAndExcute(onCheckTeamWorkParam.PerformData, Target, ImgTipType.Yuangong);
			}
			onCheckTeamWorkParam.Friends.Add(Target);
			onCheckTeamWorkParam.ForcePercent.Add(_weaponForcePrecent);
			RawAttackCommand.CreateAndExcute(onCheckTeamWorkParam.PerformData, Target, target, _weaponForcePrecent, DamageType.TargetCombo, string.Empty, needCheckTargetDead: false);
			RawCounterCommand.CreateAndExcute(onCheckTeamWorkParam.PerformData, Target, -1, TriggerFrom.Buff, StatusId, finishOnCount0: false);
			if (RoundManager.inst.IsPlayerTurn)
			{
				TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
				battleData.IntValue = target.model.dynamicId;
				RawTriggerCommand.CreateAndExcute(onCheckTeamWorkParam.PerformData, Target, TriggerFrom.Buff, StatusId, 0, battleData, finishOnTrigger: false);
			}
		}
	}

	public void AddCount(int addCount)
	{
		_curCount += addCount;
		if (_curCount < 0)
		{
			_curCount = 0;
		}
	}

	public void ChangeCount(int num)
	{
		_curCount += num;
	}

	public void RevertCount(int num)
	{
		_curCount -= num;
	}

	public int CurrentCount()
	{
		return _curCount;
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(param.IntValue);
		_lineId = UnitsIndicatorLine.inst.ShowSpecialLine(Target, unitCtrl, IndicatorType.AidAttack, null);
		Target.view.ShowOutline(Define.AidAttackOutlineColor);
		Target.view.SetFlashColor(Define.AidAttackFlashStartColor, Define.AidAttackFlashEndColor);
		Target.view.ShowSelectLit();
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (UnitsIndicatorLine.inst.Recycle(_lineId))
		{
			Target.view.RevertColor();
			Target.view.HideOutline();
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		if (UnitsIndicatorLine.inst.Recycle(_lineId))
		{
			Target.view.RevertColor();
			Target.view.HideOutline();
		}
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _selfRecords.Undo();
		if (num != -1)
		{
			_curCount = num;
		}
	}

	public override void Record()
	{
		base.Record();
		_selfRecords.Record(_curCount);
	}
}
