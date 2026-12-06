using System.Collections.Generic;

public class Skill20094 : ActiveSkillCtrl
{
	private VirtualMoveComponent _virtualMoveComponent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_virtualMoveComponent = new VirtualMoveComponent();
		_virtualMoveComponent.Init(_unit, skill.ID, () =>
		{
			BattleUI.inst.SelectUnitUIAnim.UpdateSelfAppendSkillState(_unit, SkillInfo);
		}, () =>
		{
			BattleUI.inst.SelectUnitUIAnim.UpdateSelfAppendSkillState(_unit, SkillInfo);
		});
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		int mobilityCost = GridPathHelper.GetMobilityCost(_unit, _unit.model.OriginPos, _unit.model.pos);
		EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
		enterExtraActionParam.Attacker = _unit;
		enterExtraActionParam.MovedValue = mobilityCost;
		data.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
	}

	public override void Clear()
	{
		base.Clear();
		_virtualMoveComponent.End();
	}
}
