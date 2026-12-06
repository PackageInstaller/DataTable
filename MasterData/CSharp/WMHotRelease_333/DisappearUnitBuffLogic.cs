using System.Collections.Generic;

public class DisappearUnitBuffLogic : BaseSkillLogic
{
	private int _count;

	private bool _isPositive = true;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_count = int.Parse(data.SkillParamDic.get_Item("count").ToString());
		_isPositive = data.SkillParamDic.get_Item("is_positive").ToString() == "1";
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		if (inputData.Target == null)
		{
			return PerformData.NextPerform[0];
		}
		if (inputData.Target.model.IsDead)
		{
			return PerformData.NextPerform[0];
		}
		List<BaseSkillStatus> isPositiveStatus = inputData.Target.BuffContainer.GetIsPositiveStatus(isPositive: true);
		if (isPositiveStatus == null || isPositiveStatus.Count == 0)
		{
			return PerformData.NextPerform[0];
		}
		int num = 0;
		for (int i = 0; i < isPositiveStatus.Count; i++)
		{
			if (isPositiveStatus.get_Item(i).statusInfo.CanDisperse)
			{
				RawRemoveBuffCommand.CreateAndExcute(data, inputData.Target, null, isPositiveStatus.get_Item(i).StatusId);
				num++;
				if (_count > 0 && num >= _count)
				{
					break;
				}
			}
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
