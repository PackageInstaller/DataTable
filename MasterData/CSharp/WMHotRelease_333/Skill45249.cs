using UnityEngine;

public class Skill45249 : PassiveSkillCtrl
{
	private int _repairPercent = 20;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_repairPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && (battleUnitActEndAddBuff.Type == PerformProcessType.Move || battleUnitActEndAddBuff.Type == PerformProcessType.Idle))
		{
			int value = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _repairPercent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, value, onlyArmor: true);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
