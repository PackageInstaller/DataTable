using System.Collections.Generic;

public class ChangeWarningTimesLogic : BaseSkillLogic
{
	private int _changeCount;

	private List<int> _buffId = new List<int>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_changeCount = int.Parse(data.SkillParamDic.get_Item("change_count").ToString());
		string[] array = data.SkillParamDic.get_Item("buff_id").ToString().Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			_buffId.Add(int.Parse(array[i]));
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		if (_changeCount != 0)
		{
			BaseUnitCtrl target = inputData.Target;
			for (int i = 0; i < _buffId.Count; i++)
			{
				int id = _buffId.get_Item(i);
				if (target.BuffContainer.CheckHadBuff(id))
				{
					RawCounterCommand.CreateAndExcute(data, target, _changeCount, TriggerFrom.Buff, id, finishOnCount0: true);
					break;
				}
			}
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_changeCount = 0;
	}
}
