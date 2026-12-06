using UnityEngine;

public class SkillStatus364 : BaseSkillStatus
{
	private int _eachPercent = 1;

	private int _maxPercent = 50;

	private StatusData _buffData;

	private SkillCounter _haveMoveDis;

	private int _leftMoveValue;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_eachPercent = int.Parse(_statusInfo.ParamArr[0]);
		_maxPercent = int.Parse(_statusInfo.ParamArr[1]);
		_buffData = statusInfo.AppendStatus.get_Item(0);
		_haveMoveDis = SkillComponentManager.Inst.GetComponent<SkillCounter>();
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
		if (battleReachGridEvtParam.dynamicId == Target.model.dynamicId)
		{
			int num = battleReachGridEvtParam.toPos.ManhattanDistanceTo(battleReachGridEvtParam.leavePos);
			if (battleReachGridEvtParam.PerformData != null)
			{
				_haveMoveDis.RawChangeCount(battleReachGridEvtParam.PerformData, isSet: false, num);
			}
			_leftMoveValue = Target.model.GetDynamic(AttributeType.MoveValue) - num;
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && _haveMoveDis.GetCounterTimes() > 0)
		{
			int a = _haveMoveDis.GetCounterTimes() * _eachPercent;
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += Mathf.Min(a, _maxPercent);
			_haveMoveDis.RawChangeCount(beforeDamageParam.PerformData, isSet: true, 0);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId == Target.model.dynamicId && battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack)
		{
			_haveMoveDis.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: true, 0);
			if (_leftMoveValue > 0)
			{
				_buffData.Layer = _leftMoveValue;
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, Target, _buffData);
				_leftMoveValue = 0;
			}
		}
	}
}
