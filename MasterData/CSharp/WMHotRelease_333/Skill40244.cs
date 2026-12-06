using System.Collections.Generic;

public class Skill40244 : PassiveSkillCtrl
{
	private List<int> _targetSkillIdList = new List<int>();

	private int _targetStatus1Id = 523;

	private int _targetStatus2Id = 524;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_targetStatus1Id = _skill.skBase.BuffData.get_Item(0).Id;
		_targetStatus2Id = _skill.skBase.BuffData.get_Item(1).Id;
		string[] array = _skill.skBase.SkillParameter[0].Split(',');
		string[] array2 = array;
		foreach (string s in array2)
		{
			_targetSkillIdList.Add(int.Parse(s));
		}
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 10);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn == _unit.model.unitForce && _unit.BuffContainer.CheckHadBuff(_targetStatus1Id) && _unit.BuffContainer.CheckHadBuff(_targetStatus2Id))
		{
			int layer = _unit.BuffContainer.GetStatus(_targetStatus1Id).GetLayer();
			RawRemoveBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, null, _targetStatus1Id);
			int layer2 = _unit.BuffContainer.GetStatus(_targetStatus2Id).GetLayer();
			RawRemoveBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, null, _targetStatus2Id);
			int duration = layer + layer2;
			StatusData statusData = new StatusData(_skill.skBase.BuffData.get_Item(2));
			statusData.Duration = duration;
			RawAddBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, _unit, statusData);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || (battleUnitActEndAddBuff.Type != PerformProcessType.Attack && battleUnitActEndAddBuff.Type != PerformProcessType.Skill))
		{
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Attack)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			return;
		}
		SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
		if (_targetSkillIdList.Contains(skillCheckParam.SkillInfo.ID))
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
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
		_skillEventListener.RawRemoveListener(performData, 10);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
