using System.Collections.Generic;

public class Skill10090 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	private int _addForcePercent = 50;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_addForcePercent = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		int num = 0;
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(207);
		if (status != null)
		{
			num = status.GetLayer();
		}
		_phaseList.Add("Phase_ready");
		_phaseList.Add("Phase_1");
		for (int i = 0; i < num; i++)
		{
			_phaseList.Add("Phase_add");
		}
		_phaseList.Add("Phase_end");
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage, _phaseList);
		_phaseList.Clear();
		BaseUnitCtrl target2 = targets.get_Item(0);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		DamageCheck.GetSkillDamageData(data, _unit, target2, SkillInfo.skBase.DamageCount, isAoe: false, SkillInfo.ID, "damage", num == 0, hitPos);
		for (int j = 0; j < num; j++)
		{
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _addForcePercent);
			DamageCheck.GetSkillDamageData(data, _unit, target2, 1, isAoe: false, SkillInfo.ID, "damage", j == num - 1, hitPos);
			if (_unit.skillCtrl.GetActiveSkill(10091) != null)
			{
				ChargePowerData battleData = BattleDataPool.Inst.GetBattleData<ChargePowerData>();
				battleData.Init(_unit, 10091, 1);
				battleData.PreExcute();
				data.AppendPerform(battleData);
			}
		}
		if (num > 0)
		{
			RawRemoveBuffCommand.CreateAndExcute(data, _unit, null, status.StatusId);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}
}
