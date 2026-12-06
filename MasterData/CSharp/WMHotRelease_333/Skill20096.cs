using System.Collections.Generic;

public class Skill20096 : ActiveSkillCtrl, ITrigger
{
	private VirtualMoveComponent _virtualMoveComponent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_virtualMoveComponent = new VirtualMoveComponent();
		_virtualMoveComponent.Init(_unit, skill.ID, () =>
		{
			InActiveAndRefreshUI();
		}, () =>
		{
			ActiveAndRefreshUI();
		});
		BattleEventSystem.Inst.AddEventListener(1, OnUnitHPAndArmorChange, this);
	}

	private void InActiveAndRefreshUI(bool needCheckArmor = false)
	{
		if (!needCheckArmor || (int)_unit.model.Armor <= 0)
		{
			BattleUI.inst.SelectUnitUIAnim.UpdateSelfAppendSkillState(_unit, SkillInfo);
		}
	}

	private void ActiveAndRefreshUI(bool needCheckArmor = false)
	{
		if (!needCheckArmor || (int)_unit.model.Armor > 0)
		{
			BattleUI.inst.SelectUnitUIAnim.UpdateSelfAppendSkillState(_unit, SkillInfo);
		}
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _unit.model.dynamicId && unitHpAndArmorChangeEvtParam.NewArmor != unitHpAndArmorChangeEvtParam.OldArmor)
		{
			if (unitHpAndArmorChangeEvtParam.NewArmor <= 0)
			{
				RawTriggerCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, null, finishOnTrigger: false);
			}
			else if (unitHpAndArmorChangeEvtParam.OldArmor <= 0 && unitHpAndArmorChangeEvtParam.NewArmor > 0)
			{
				RawTriggerCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, null, finishOnTrigger: false);
			}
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
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			InActive();
			InActiveAndRefreshUI(needCheckArmor: true);
		}
		else
		{
			Active();
			ActiveAndRefreshUI(needCheckArmor: true);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_virtualMoveComponent.End();
		BattleEventSystem.Inst.RemoveEventListener(1, OnUnitHPAndArmorChange, this);
	}
}
