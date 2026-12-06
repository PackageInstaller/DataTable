using System.Collections.Generic;

public class SkillStatus507 : BaseSkillStatus
{
	private List<int> _targetCardIdList = new List<int>();

	private int _baseReduceLayer = 1;

	private int _targetStatusId = 504;

	private int _extraReduceLayer = 1;

	private SkillCounter _beforeDeadHaveTargetStatusUnitId;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		List<string> list = new List<string>(_statusInfo.ParamArr[0].Split(','));
		foreach (string item in list)
		{
			_targetCardIdList.Add(int.Parse(item));
		}
		_baseReduceLayer = int.Parse(_statusInfo.ParamArr[1]);
		_targetStatusId = int.Parse(_statusInfo.ParamArr[2]);
		_extraReduceLayer = int.Parse(_statusInfo.ParamArr[3]);
		_beforeDeadHaveTargetStatusUnitId = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		InitEventListenerInfo(105, OnCheckDamageChange, this);
		InitEventListenerInfo(39, OnBeforeDead, this);
		InitEventListenerInfo(4, OnUnitDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 105);
		AddEventListener(performData, 39);
		AddEventListener(performData, 4);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 105);
		RemoveEventListener(performData, 39);
		RemoveEventListener(performData, 4);
	}

	private void OnCheckDamageChange(int id, IParam param)
	{
		DamageChangeParam damageChangeParam = param as DamageChangeParam;
		if (damageChangeParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = damageChangeParam.PerformData.PreviewUnits.get_Item(damageChangeParam.AttackerId);
			if (previewUnit != null)
			{
				previewUnit.IsImmune = true;
			}
		}
	}

	private void OnBeforeDead(int id, IParam param)
	{
		BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = param as BeforeUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeUnitDeadEvtParam.dynamicId);
		if (_targetCardIdList.Contains(unitCtrl.model.cardId) && unitCtrl.BuffContainer.CheckHadBuff(_targetStatusId))
		{
			_beforeDeadHaveTargetStatusUnitId.RawChangeCount(beforeUnitDeadEvtParam.PerformData, isSet: true, beforeUnitDeadEvtParam.dynamicId);
		}
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (_targetCardIdList.Contains(unitCtrl.model.cardId))
		{
			int num = _baseReduceLayer;
			if (_beforeDeadHaveTargetStatusUnitId.GetCounterTimes() == battleUnitDeadEvtParam.victimDynamicId)
			{
				num += _extraReduceLayer;
				_beforeDeadHaveTargetStatusUnitId.RawChangeCount(battleUnitDeadEvtParam.PerformData, isSet: true, 0);
			}
			RawReduceBuffLayerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, Target, StatusId, num);
		}
	}
}
