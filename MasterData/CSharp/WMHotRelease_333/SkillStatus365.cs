using UnityEngine;

public class SkillStatus365 : BaseSkillStatus, ITrigger
{
	private int _eachPercent = 1;

	private int _maxPercent = 50;

	private StatusData _buffData;

	private int _haveMoveDis;

	private int _beforeDis;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_eachPercent = int.Parse(_statusInfo.ParamArr[0]);
		_maxPercent = int.Parse(_statusInfo.ParamArr[1]);
		_buffData = statusInfo.AppendStatus.get_Item(0);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
		InitEventListenerInfo(43, OnBeforeDamage, this);
		InitEventListenerInfo(3, OnUnitReachGrid, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 85);
		AddEventListener(performData, 43);
		AddEventListener(performData, 3);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 85);
		RemoveEventListener(performData, 43);
		RemoveEventListener(performData, 3);
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId == Target.model.dynamicId && battleReachGridEvtParam.isChangePos)
		{
			int intValue = battleReachGridEvtParam.toPos.ManhattanDistanceTo(battleReachGridEvtParam.leavePos);
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntValue = intValue;
			RawTriggerCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, Target, TriggerFrom.Buff, StatusId, 0, battleData, finishOnTrigger: false);
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId)
		{
			int num = Target.model.pos.ManhattanDistanceTo(beforeDamageParam.Target.model.pos);
			int a = num * _eachPercent;
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += Mathf.Min(a, _maxPercent);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId == Target.model.dynamicId)
		{
			int num = Target.model.GetOrigin(AttributeType.MoveValue) - _haveMoveDis;
			RawTriggerCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, TriggerFrom.Buff, StatusId, 1, null, finishOnTrigger: false);
			if (num > 0)
			{
				_buffData.Layer = num;
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, Target, _buffData);
			}
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_haveMoveDis += param.IntValue;
			return;
		}
		_beforeDis = _haveMoveDis;
		_haveMoveDis = 0;
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_haveMoveDis -= param.IntValue;
		}
		else
		{
			_haveMoveDis = _beforeDis;
		}
	}
}
