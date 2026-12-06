using UnityEngine;

public class Skill40163 : PassiveSkillCtrl
{
	private int _addPercent = 15;

	private int _addBuffRound;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		int num = int.Parse(_skill.skBase.SkillParameter[1]);
		int num2 = ((RoundManager.inst.CurRound <= 0) ? 1 : RoundManager.inst.CurRound);
		_addBuffRound = num2 + num;
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 0);
		AddAttribute(performData);
	}

	private void AddAttribute(PerformData performData)
	{
		if (MapCtrl.inst.mapData.climate == Climate.Tropic)
		{
			int origin = _unit.model.GetOrigin(AttributeType.WeaponForce);
			int origin2 = _unit.model.GetOrigin(AttributeType.Defense);
			int changeValue = Mathf.FloorToInt((float)(origin * _addPercent) * 0.01f);
			int changeValue2 = Mathf.FloorToInt((float)(origin2 * _addPercent) * 0.01f);
			RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, changeValue);
			RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.Defense, changeValue2);
		}
	}

	private void RevertAttribute(PerformData performData)
	{
		if (MapCtrl.inst.mapData.climate == Climate.Tropic)
		{
			int origin = _unit.model.GetOrigin(AttributeType.WeaponForce);
			int origin2 = _unit.model.GetOrigin(AttributeType.Defense);
			int changeValue = Mathf.FloorToInt((float)(origin * _addPercent) * 0.01f);
			int changeValue2 = Mathf.FloorToInt((float)(origin2 * _addPercent) * 0.01f);
			RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, changeValue);
			RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.Defense, changeValue2);
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (RoundManager.inst.CurRound == _addBuffRound)
		{
			RawAddBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RevertAttribute(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		AddAttribute(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 0);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
