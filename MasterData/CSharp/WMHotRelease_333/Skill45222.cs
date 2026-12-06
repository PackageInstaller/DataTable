using UnityEngine;

public class Skill45222 : PassiveSkillCtrl
{
	private int _percent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(119, OnBeforeDeadUnitDestroy, this);
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventControlTag);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 119);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnBattleRound(int eventId, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		BigCrabAnimGroup bigCrabAnimGroup = BaseBattleScene.inst.unitAnimGroup as BigCrabAnimGroup;
		BaseUnitView core = bigCrabAnimGroup.GetCore();
		BaseUnitModel model = core.model;
		if ((int)model.Armor != (int)model.MaxArmor)
		{
			int value = Mathf.FloorToInt((float)((int)model.MaxArmor * _percent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, core.ctrl, value, onlyArmor: true);
		}
	}

	private void OnBeforeDeadUnitDestroy(int eventId, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId == _unit.model.dynamicId)
		{
			BigCrabAnimGroup bigCrabAnimGroup = BaseBattleScene.inst.unitAnimGroup as BigCrabAnimGroup;
			BaseUnitView core = bigCrabAnimGroup.GetCore();
			BaseUnitModel model = core.model;
			int num = Mathf.CeilToInt((float)model.GetOrigin(AttributeType.MaxArmor) * 0.5f);
			int num2 = (int)model.MaxArmor - num;
			if (num2 < 0)
			{
				num2 = 0;
			}
			RawSetAttributeCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, battleUnitDeadEvtParam.victimDynamicId, core.ctrl, AttributeType.MaxArmor, num2);
			if (num2 < (int)model.Armor)
			{
				RawSetAttributeCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, battleUnitDeadEvtParam.victimDynamicId, core.ctrl, AttributeType.Armor, num2);
			}
			RefreshHpBarData.RawRefreshHpBar(battleUnitDeadEvtParam.PerformData, core.ctrl);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		_unit.BuffContainer.RemovePassiveTag(BuffTag.PreventControlTag);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventControlTag);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 119);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
