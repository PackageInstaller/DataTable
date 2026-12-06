using System.Collections.Generic;

public class Skill20128 : ActiveSkillCtrl, ITrigger
{
	private int _skillId;

	private int _activeSkill1;

	private int _activeSkill2;

	private int _buffId = 473;

	private VirtualMoveComponent _virtualMoveComponent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_skillId = int.Parse(skill.skBase.SkillParameterValue[0]);
		_activeSkill1 = int.Parse(skill.skBase.SkillParameterValue[1]);
		_activeSkill2 = int.Parse(skill.skBase.SkillParameterValue[2]);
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
		ChangeActiveSkillData.RawChangeActiveSkillData(data, _unit, _unit.model.CommandSkill.ID, _skillId, refreshSkilCD: true, SkillMode.Command);
		ChangeActiveSkillData.RawChangeActiveSkillData(data, _unit, _unit.model.ActiveSkill.get_Item(0).ID, _activeSkill1, refreshSkilCD: false, SkillMode.Active);
		SkillChargeCtrl skillChargeCtrl = _unit.skillCtrl.GetActiveSkill(_unit.model.ActiveSkill.get_Item(1).ID).CDCtrl as SkillChargeCtrl;
		int cD = skillChargeCtrl.GetCD();
		ChargePowerData.RawChargePower(data, _unit, _unit.model.ActiveSkill.get_Item(1).ID, -cD);
		ChangeActiveSkillData.RawChangeActiveSkillData(data, _unit, _unit.model.ActiveSkill.get_Item(1).ID, _activeSkill2, refreshSkilCD: false, SkillMode.Active);
		ChargePowerData.RawChargePower(data, _unit, _activeSkill2, cD);
		if (_unit.BuffContainer.CheckHadBuff(_buffId))
		{
			RawRemoveBuffCommand.CreateAndExcute(data, _unit, null, _buffId);
		}
		AddBuffCommand(data, _unit, _unit, SkillInfo.skBase.BuffData.get_Item(0));
		RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, null, finishOnTrigger: false);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	public override void Clear()
	{
		base.Clear();
		_virtualMoveComponent.End();
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		_unit.model.ChangeArmySoldier(ArmySoldier.LandTanks);
		_unit.model.ChangeAttackPos("1;2", "1;2");
		_unit.model.SetAttackToLandTimeline("Attack_2");
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		_unit.model.ChangeArmySoldier(ArmySoldier.LandCar);
		_unit.model.ChangeAttackPos("2;3", "1;2");
		_unit.model.SetAttackToLandTimeline("Attack_1");
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		_unit.view.SwitchAnimCtrl(AnimCtrollerType.Feidinan_Tanke, immediately: true);
	}
}
