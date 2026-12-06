using System.Collections.Generic;

public class Skill10079 : ActiveSkillCtrl
{
	private VirtualMoveComponent _virtualMoveComponent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_virtualMoveComponent = new VirtualMoveComponent();
		_virtualMoveComponent.Init(_unit, skill.ID, () =>
		{
			InActive();
			BattleUI.inst.SelectUnitUIAnim.UpdateSelfActiveSkillState(_unit, SkillInfo);
		}, () =>
		{
			Active();
			BattleUI.inst.SelectUnitUIAnim.UpdateSelfActiveSkillState(_unit, SkillInfo);
		});
		BattleEventSystem.Inst.AddEventListener(49, OnBeforePerformCheck, this);
	}

	private void OnBeforePerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (SkillInfo.ID == skillCheckParam.SkillInfo.ID)
			{
				RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, SkillInfo.skBase.BuffData.get_Item(0));
			}
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	public override void Clear()
	{
		base.Clear();
		_virtualMoveComponent.End();
		BattleEventSystem.Inst.RemoveEventListener(49, OnBeforePerformCheck, this);
	}
}
