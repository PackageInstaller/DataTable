using System.Collections.Generic;

public class Skill10004 : ActiveSkillCtrl
{
	private int _targetNum = 1;

	private List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

	private List<int> _indexList = new List<int>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_targetNum = int.Parse(SkillInfo.skBase.SkillParameter[0]);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		_targets.AddRange(targets);
		for (int i = 0; i < _targetNum && i != targets.Count; i++)
		{
			AddTargetBuff(data, targets.get_Item(i));
		}
		_targets.Clear();
	}

	private void AddTargetBuff(PerformData data, BaseUnitCtrl target)
	{
		_indexList.Add(0);
		_indexList.Add(1);
		_indexList.Add(2);
		List<StatusData> buffData = SkillInfo.skBase.BuffData;
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
		int index = _indexList.get_Item(probabilityTriggerData.GetRandomInt(0, 3));
		AddBuffCommand(data, _unit, target, buffData.get_Item(index));
		_indexList.RemoveAt(index);
		ProbabilityTriggerData probabilityTriggerData2 = ProbabilityTriggerData.CreateAndExcute(data);
		index = _indexList.get_Item(probabilityTriggerData2.GetRandomInt(0, 2));
		AddBuffCommand(data, _unit, target, buffData.get_Item(index));
		_indexList.Clear();
	}
}
