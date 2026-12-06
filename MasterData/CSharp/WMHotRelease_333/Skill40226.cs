using UnityEngine;

public class Skill40226 : PassiveSkillCtrl
{
	private int _eachAddDamagePercent = 3;

	private int _maxAddDamagePercent = 25;

	private int _maxMoveValue = 24;

	private SkillEventListener _skillEventListener;

	private SkillCounter _skillCounter;

	private StatusData _statusData;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_eachAddDamagePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_maxAddDamagePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_maxMoveValue = int.Parse(_skill.skBase.SkillParameter[2]);
		_statusData = new StatusData(_skill.skBase.BuffData.get_Item(0));
		_skillCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 3);
		_skillEventListener.RawAddListener(performData, 10);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.isChangePos && !battleReachGridEvtParam.isSkillMove && !battleReachGridEvtParam.isForceChangePos && battleReachGridEvtParam.dynamicId == _dynamicId)
		{
			int num = battleReachGridEvtParam.toPos.ManhattanDistanceTo(battleReachGridEvtParam.leavePos);
			_skillCounter.RawChangeCount(battleReachGridEvtParam.PerformData, isSet: false, num);
			_statusData.Layer = num;
			RawAddBuffCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, _unit, _unit, _statusData);
		}
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		if (_skillCounter.GetCounterTimes() != 0)
		{
			BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
			_skillCounter.RawChangeCount(battleTurnEvtParam.PerformData, isSet: true, 0);
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if ((beforeDamageParam.Type == DamageType.AttackDamage || beforeDamageParam.Type == DamageType.SkillDamage) && beforeDamageParam.AttackerId == _dynamicId)
		{
			int counterTimes = _skillCounter.GetCounterTimes();
			if (counterTimes != 0)
			{
				int num = Mathf.Min(counterTimes * _eachAddDamagePercent, _maxAddDamagePercent);
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.DamageChangePercent += num;
				_skillCounter.RawChangeCount(beforeDamageParam.PerformData, isSet: true, 0);
			}
		}
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type == PerformProcessType.AttackBack || battleUnitActEndAddBuff.Type == PerformProcessType.SkillBack)
		{
			return;
		}
		BaseUnitCtrl processAttacker = battleUnitActEndAddBuff.ProcessAttacker;
		if (processAttacker.model.dynamicId != _dynamicId)
		{
			return;
		}
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(492);
		if (status != null && status.GetLayer() >= _maxMoveValue)
		{
			if (_unit.model.ActiveSkill.Count > 0)
			{
				ChangeActiveSkillCDData.RawSetActiveSkillReady(battleUnitActEndAddBuff.PerformData, _unit, _unit.model.ActiveSkill.get_Item(0).ID);
			}
			if (_unit.model.CommandSkill != null)
			{
				ChangeActiveSkillCDData.RawSetActiveSkillReady(battleUnitActEndAddBuff.PerformData, _unit, _unit.model.CommandSkill.ID);
			}
			if (_unit.model.ActiveSkill.Count > 1)
			{
				ChargePowerData.RawChargePower(battleUnitActEndAddBuff.PerformData, _unit, _unit.model.ActiveSkill.get_Item(1).ID, 2);
			}
			RawRemoveBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, null, 492);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 10);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_skillCounter.Clear();
	}
}
