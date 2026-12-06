public class Skill40128Buff : PassiveSkillCtrl
{
	private StatusData _buffData;

	private StatusData _buffData2;

	private SkillCounter _distance;

	private int _restDistance;

	private int _damageAddPercent = 10;

	private int _ignoreDefensePercent = 30;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_buffData = skill.skBase.BuffData.get_Item(0);
		_buffData2 = skill.skBase.BuffData.get_Item(1);
		_damageAddPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_ignoreDefensePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_distance = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_skillEventListener.AddEventInfo(52, OnProcessInterruptCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 3);
		_skillEventListener.RawAddListener(performData, 52);
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId == _dynamicId)
		{
			int num = battleReachGridEvtParam.toPos.ManhattanDistanceTo(battleReachGridEvtParam.leavePos);
			if (battleReachGridEvtParam.PerformData != null)
			{
				_distance.RawChangeCount(battleReachGridEvtParam.PerformData, isSet: false, num);
			}
			_restDistance = _unit.model.GetDynamic(AttributeType.MoveValue) - num;
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (!DamageHelper.CheckIsAttackDamage(beforeDamageParam.Type) || beforeDamageParam.AttackerId != _dynamicId)
		{
			return;
		}
		int num = 0;
		if (_unit.BuffContainer.CheckHadBuff(_buffData.Id))
		{
			num = _unit.BuffContainer.GetStatus(_buffData.Id).GetLayer();
		}
		int num2 = 0;
		if (_unit.BuffContainer.CheckHadBuff(_buffData2.Id))
		{
			num2 = _unit.BuffContainer.GetStatus(_buffData2.Id).GetLayer();
		}
		if (num != 0 || num2 != 0)
		{
			if (num <= num2 && DamageHelper.CheckIsAttackDamage(beforeDamageParam.Type))
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.IgnoreDodge = true;
				previewUnit.IgnoreDefensePercent += _ignoreDefensePercent;
				previewUnit.IsTraverse = false;
			}
			if (num >= num2 && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
			{
				PreviewUnit previewUnit2 = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit2.DamageChangePercent += _damageAddPercent;
				beforeDamageParam.PerformData.CanAttackBack = false;
			}
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId == _unit.model.dynamicId)
		{
			_buffData.Layer = _distance.GetCounterTimes();
			_buffData2.Layer = _restDistance;
			if (_buffData.Layer != 0)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _buffData);
				_distance.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: true, 0);
			}
			if (_buffData2.Layer != 0)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _buffData2);
				_restDistance = 0;
			}
		}
	}

	private void OnProcessInterruptCheck(int id, IParam param)
	{
		ProcessInterruptCheckParam processInterruptCheckParam = param as ProcessInterruptCheckParam;
		if ((processInterruptCheckParam.Type == PerformProcessType.AttackBack || processInterruptCheckParam.Type == PerformProcessType.SkillBack) && processInterruptCheckParam.Attacker.model.dynamicId == _dynamicId)
		{
			int num = 0;
			if (_unit.BuffContainer.CheckHadBuff(_buffData.Id))
			{
				num = _unit.BuffContainer.GetStatus(_buffData.Id).GetLayer();
			}
			int num2 = 0;
			if (_unit.BuffContainer.CheckHadBuff(_buffData2.Id))
			{
				num2 = _unit.BuffContainer.GetStatus(_buffData2.Id).GetLayer();
			}
			if ((num != 0 || num2 != 0) && num >= num2)
			{
				processInterruptCheckParam.IsInterrupt = true;
			}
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
		_skillEventListener.RawRemoveListener(performData, 85);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 52);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_distance.Clear();
	}
}
