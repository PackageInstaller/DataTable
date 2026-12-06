using System.Collections.Generic;

public class CheckTargetHadBuff : SkillPerformLogic
{
	private List<int> _buffId = new List<int>();

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		for (int i = 0; i < performData.StaticParam.Length; i++)
		{
			_buffId.Add(int.Parse(performData.StaticParam[i]));
		}
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		if (baseUnitCtrl.BuffContainer.CheckHadBuff(_buffId))
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}
}
