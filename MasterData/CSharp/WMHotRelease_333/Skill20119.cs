using System.Collections.Generic;

public class Skill20119 : ActiveSkillCtrl
{
	private int _skillId;

	private int _statusId;

	private VirtualMoveComponent _virtualMoveComponent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_skillId = int.Parse(skill.skBase.SkillParameterValue[0]);
		_statusId = int.Parse(skill.skBase.SkillParameterValue[1]);
		BattleEventSystem.Inst.AddEventListener(0, OnBattleRound, this);
		_virtualMoveComponent = new VirtualMoveComponent();
		_virtualMoveComponent.Init(_unit, skill.ID, () =>
		{
			BattleUI.inst.SelectUnitUIAnim.UpdateSelfAppendSkillState(_unit, SkillInfo);
		}, () =>
		{
			BattleUI.inst.SelectUnitUIAnim.UpdateSelfAppendSkillState(_unit, SkillInfo);
		});
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (RoundManager.inst.CurRound == 1)
		{
			RawAddBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, _unit, SkillInfo.skBase.BuffData.get_Item(0));
		}
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
		enterExtraActionParam.Attacker = _unit;
		int mobilityCost = GridPathHelper.GetMobilityCost(_unit, _unit.model.OriginPos, _unit.model.pos);
		enterExtraActionParam.MovedValue = mobilityCost;
		data.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
		ChangeActiveSkillData.RawChangeActiveSkillData(data, _unit, _unit.model.CommandSkill.ID, _skillId, refreshSkilCD: true, SkillMode.Command);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		RawAddBuffCommand.CreateAndExcute(data, _unit, _unit, SkillInfo.skBase.BuffData.get_Item(1));
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId);
		if (status != null)
		{
			RawRemoveBuffCommand.CreateAndExcute(data, _unit, null, _statusId);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_virtualMoveComponent.End();
	}
}
