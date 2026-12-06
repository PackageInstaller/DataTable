using System.Collections.Generic;

public class Skill10154 : ActiveSkillCtrl, ITrigger
{
	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, GetTimelineName(SkillInfo), DamageType.SkillDamage);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		List<BaseSkillStatus> byTag = baseUnitCtrl.BuffContainer.GetByTag(BuffTag.WarningTag);
		for (int i = 0; i < byTag.Count; i++)
		{
			RawRemoveBuffCommand.CreateAndExcute(data, baseUnitCtrl, null, byTag.get_Item(i).StatusId);
		}
		int dynamicId = baseUnitCtrl.model.dynamicId;
		OnlyUnitIdEvtParam onlyUnitIdEvtParam = new OnlyUnitIdEvtParam();
		onlyUnitIdEvtParam.dynamicId = dynamicId;
		onlyUnitIdEvtParam.PerformData = data;
		BattleEventSystem.Inst.DispatchEvent(138, onlyUnitIdEvtParam);
		TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData.IntValue = dynamicId;
		RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, battleData, finishOnTrigger: false);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(param.IntValue);
		unitCtrl.UnitAI.SetNotActed();
	}
}
