public class Skill40150 : PassiveSkillCtrl
{
	private bool _moved;

	private int _cd;

	private SkillCounter _cdCounter;

	private GridVector _oldPos = GridVector.zero;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_cd = int.Parse(_skill.skBase.SkillParameter[0]);
		_cdCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 3);
		_skillEventListener.RawAddListener(performData, 15);
		_skillEventListener.RawAddListener(performData, 85);
		TropicLogic(performData);
	}

	private void TropicLogic(PerformData performData)
	{
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
		if (MapCtrl.inst.mapData.climate == Climate.Tropic)
		{
			RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, -1);
		}
	}

	private void RevertTropicLogic(PerformData performData)
	{
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(1).Id);
		if (MapCtrl.inst.mapData.climate == Climate.Tropic)
		{
			RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, -1);
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		_moved = false;
		_oldPos.x = 0;
		_oldPos.y = 0;
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == _dynamicId)
		{
			_cdCounter.RawChangeCount(battleUnitActEndEvtParam.PerformData, isSet: false, -1);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack && battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && _cdCounter.GetCounterTimes() <= 0 && _moved)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(_oldPos);
			if (byPos != null)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, byPos, _skill.skBase.BuffData.get_Item(0));
				_cdCounter.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: true, _cd);
			}
		}
	}

	private void OnUnitReachGrid(int eventId, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId == _unit.model.dynamicId && battleReachGridEvtParam.isChangePos)
		{
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.GridVector = battleReachGridEvtParam.leavePos;
			RawTriggerCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, battleData, finishOnTrigger: false);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RevertTropicLogic(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		TropicLogic(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 15);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_cdCounter.Clear();
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_moved = true;
		_oldPos.x = param.GridVector.x;
		_oldPos.y = param.GridVector.y;
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_moved = false;
		_oldPos.x = 0;
		_oldPos.y = 0;
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
