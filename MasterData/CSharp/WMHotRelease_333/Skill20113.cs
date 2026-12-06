using System.Collections.Generic;

public class Skill20113 : ActiveSkillCtrl, ITrigger
{
	private SkillInfo _skill20122;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		int skId = int.Parse(skill.skBase.SkillParameterValue[0]);
		_skill20122 = SkillInfoManager.inst.GetSkillInfo(SkillMode.Command, skId, 0);
		_unit.skillCtrl.CreateActiveSkill(_skill20122);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.None);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = baseUnitCtrl;
		battleData.IsTimelineMove = false;
		GridVector iNVALID = GridVector.INVALID;
		battleData.SetMovePos(baseUnitCtrl.model.pos, iNVALID);
		battleData.AddEffect("VFX_warp01", baseUnitCtrl.model.OriginPos);
		data.AppendPerform(battleData);
		TriggerParam battleData2 = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData2.IntValue = baseUnitCtrl.model.dynamicId;
		battleData2.GridVector = iNVALID;
		RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, battleData2, finishOnTrigger: false);
		List<BaseSkillStatus> allStatus = baseUnitCtrl.BuffContainer.GetAllStatus();
		for (int i = 0; i < allStatus.Count; i++)
		{
			if (allStatus.get_Item(i).statusInfo.CanForceDelete)
			{
				RawRemoveBuffCommand.CreateAndExcute(data, baseUnitCtrl, null, allStatus.get_Item(i).StatusId);
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		RawAddBuffCommand.CreateAndExcute(data, _unit, _unit, SkillInfo.skBase.BuffData.get_Item(0));
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(param.IntValue);
		unitCtrl.model.UpdatePosition(param.GridVector);
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(param.IntValue);
		unitCtrl.model.RevertToOriginPosition();
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(param.IntValue);
		unitCtrl.model.UpdateOriginPosition();
		ActiveSkillCtrl activeSkillCtrl = _unit.skillCtrl.CreateActiveSkill(_skill20122);
		_unit.model.CommandSkill = _skill20122;
		Skill20122 skill = activeSkillCtrl as Skill20122;
		skill.SetLoadUnitInfo(unitCtrl);
		unitCtrl.UnitAI.SetActedExceptEvent();
		unitCtrl.UnitAI.SetAIEnable(isEnable: false);
		if (unitCtrl.model.ArmySoldier == ArmySoldier.LandSelfGun)
		{
			ISPGMode iSPGMode = unitCtrl.UnitAI as ISPGMode;
			if (iSPGMode.GetSPGMode() == SelfPropelledArtilleryMode.SetUp)
			{
				iSPGMode.SetSPGMode(SelfPropelledArtilleryMode.Move);
				unitCtrl.view.SwitchAnimCtrl(AnimCtrollerType.SFG_Move);
				SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Command, 20100, 0);
				ActiveSkillCtrl activeSkillCtrl2 = unitCtrl.skillCtrl.CreateActiveSkill(skillInfo);
				activeSkillCtrl2.Start(null);
				unitCtrl.model.CommandSkill = skillInfo;
			}
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
