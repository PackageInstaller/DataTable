using UnityEngine;

public class Skill40021Buff : PassiveSkillCtrl
{
	private int _chargCount = 1;

	private int _repairPercent = 10;

	private int _skill1 = 10014;

	private int _skill2 = 10015;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_repairPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 4);
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId == _unit.model.dynamicId)
		{
			int value = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _repairPercent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, _unit, value, onlyArmor: true);
			ChangeActiveSkillCDData battleData = BattleDataPool.Inst.GetBattleData<ChangeActiveSkillCDData>();
			battleData.Init(_unit, setSkillReady: true, isChangeMaxCD: false, 1, _skill1);
			battleData.PreExcute();
			battleUnitDeadEvtParam.PerformData.AppendPerform(battleData);
			ChargePowerData battleData2 = BattleDataPool.Inst.GetBattleData<ChargePowerData>();
			battleData2.Init(_unit, _skill2, _chargCount);
			battleData2.PreExcute();
			battleUnitDeadEvtParam.PerformData.AppendPerform(battleData2);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 4);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
