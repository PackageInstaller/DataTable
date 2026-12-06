using System.Collections.Generic;

public class SkillAttackRandom : SkillPerformLogic
{
	private int _randomCount = 3;

	private int _forcePercent = 100;

	private List<BaseUnitCtrl> _randomTargets = new List<BaseUnitCtrl>();

	private List<int> _indexList = new List<int>();

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_randomCount = int.Parse(performData.SkillParam[0]);
		_forcePercent = int.Parse(performData.SkillParam[1]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		if (targets.Count == 0)
		{
			return PerformData.NextPerform[0];
		}
		if (targets.Count <= _randomCount)
		{
			_randomTargets.AddRange(targets);
		}
		else
		{
			GetRandomTarget(data, targets);
		}
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < _randomTargets.Count; i++)
		{
			BaseUnitCtrl target = _randomTargets.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, target, 1, isAoe: false, PerformData.SkillId, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		_randomTargets.Clear();
		return PerformData.NextPerform[0];
	}

	private void GetRandomTarget(PerformData data, List<BaseUnitCtrl> targets)
	{
		for (int i = 0; i < targets.Count; i++)
		{
			_indexList.Add(i);
		}
		for (int j = 0; j < _randomCount; j++)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
			int randomInt = probabilityTriggerData.GetRandomInt(0, _indexList.Count);
			int index = _indexList.get_Item(randomInt);
			_indexList.RemoveAt(randomInt);
			_randomTargets.Add(targets.get_Item(index));
		}
		_indexList.Clear();
	}
}
