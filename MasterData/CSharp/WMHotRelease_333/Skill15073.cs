using System.Collections.Generic;

public class Skill15073 : PreWarningSkillCtrl
{
	private int _forcePercent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_isWarning = true;
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		CameraFocusData battleData = BattleDataPool.Inst.GetBattleData<CameraFocusData>();
		battleData.focusPos = _unit.model.pos - new GridVector((_unit.model.faceTo != FaceTo.Left) ? (-3) : 3, 0);
		battleData.TimelineEvent = "cameraFocus";
		data.AppendPerform(battleData);
		HitEffectData battleData2 = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData2.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData2);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl target = targets.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, target, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
