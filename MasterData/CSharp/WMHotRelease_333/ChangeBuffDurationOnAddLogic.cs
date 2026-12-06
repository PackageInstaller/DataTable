using System.Collections.Generic;

public class ChangeBuffDurationOnAddLogic : BaseSkillLogic
{
	private bool _isSet;

	private int _changeCount;

	private List<int> _buffId = new List<int>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_isSet = data.SkillParamDic.get_Item("is_set").ToString() == "1";
		_changeCount = int.Parse(data.SkillParamDic.get_Item("change_count").ToString());
		string[] array = data.SkillParamDic.get_Item("buff_id").ToString().Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			_buffId.Add(int.Parse(array[i]));
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		OnStatusAddParam onStatusAddParam = inputData.EventParam as OnStatusAddParam;
		if (!_buffId.Contains(onStatusAddParam.StatusId))
		{
			return PerformData.NextPerform[0];
		}
		if (_isSet)
		{
			onStatusAddParam.Duration = _changeCount;
		}
		else
		{
			onStatusAddParam.Duration += _changeCount;
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_changeCount = 0;
		_isSet = false;
		_buffId.Clear();
	}
}
