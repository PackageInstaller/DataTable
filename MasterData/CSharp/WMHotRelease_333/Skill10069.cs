using System.Collections.Generic;

public class Skill10069 : ActiveSkillCtrl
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
	}

	public override void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam = null)
	{
		base.GetSkillPerform(data, targets);
		EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
		enterExtraActionParam.Attacker = _unit;
		data.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
	}

	public override void Clear()
	{
		base.Clear();
		_virtualMoveComponent.End();
	}
}
