using System.Collections.Generic;

public class Skill15096 : ActiveSkillCtrl
{
	private int _forcePercent = 200;

	private int _maxReducePercent = -90;

	private int _everyStepAddPercent = -15;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_everyStepAddPercent = int.Parse(skill.skBase.SkillParameter[1]);
		_maxReducePercent = int.Parse(skill.skBase.SkillParameter[2]);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, GetTimelineName(SkillInfo), DamageType.SkillDamage);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		int num = _unit.model.OriginPos.ManhattanDistanceTo(_unit.model.pos);
		int num2 = ((num * _everyStepAddPercent < _maxReducePercent) ? _maxReducePercent : (num * _everyStepAddPercent));
		previewUnit.DamageChangePercent += num2;
		DamageCheck.GetSkillDamageData(data, _unit, target, SkillInfo.skBase.DamageCount, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	public override void Clear()
	{
		base.Clear();
	}
}
