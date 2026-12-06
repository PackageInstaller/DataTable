using System.Collections.Generic;

public class CounterChangeLogic : BaseSkillLogic
{
	private int _skillId = -1;

	private int _changeCount = 1;

	private string _changeType = "0";

	private string _counterId = "-1";

	private string _counterFrom = "0";

	private List<int> _buffId = new List<int>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_counterId = data.SkillParamDic.get_Item("counter_id").ToString();
		_counterFrom = data.SkillParamDic.get_Item("counter_from").ToString();
		if (data.SkillParamDic.ContainsKey("change_count"))
		{
			_changeCount = int.Parse(data.SkillParamDic.get_Item("change_count").ToString());
		}
		if (data.SkillParamDic.ContainsKey("change_type"))
		{
			_changeType = data.SkillParamDic.get_Item("change_type").ToString();
		}
		if (_counterFrom == "1")
		{
			string[] array = data.SkillParamDic.get_Item("skill_id").ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				_buffId.Add(int.Parse(array[i]));
			}
		}
		else
		{
			_skillId = int.Parse(data.SkillParamDic.get_Item("skill_id").ToString());
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		CounterChangeData battleData = BattleDataPool.Inst.GetBattleData<CounterChangeData>();
		int skillId = GetSkillId();
		if (skillId == -1)
		{
			return PerformData.NextPerform[0];
		}
		if (_grid != null)
		{
			battleData.Init(_grid, skillId, _counterId, _counterFrom, _changeType, _changeCount);
		}
		else
		{
			battleData.Init(_unit, skillId, _counterId, _counterFrom, _changeType, _changeCount);
		}
		battleData.PreExcute();
		data.AppendPerform(battleData);
		return PerformData.NextPerform[0];
	}

	private int GetSkillId()
	{
		int skillId = _skillId;
		if (_counterFrom == "1")
		{
			BaseBuffContainer baseBuffContainer = ((!(_unit == null)) ? _unit.BuffContainer : _grid.BuffContainer);
			for (int i = 0; i < _buffId.Count; i++)
			{
				int result = _buffId.get_Item(i);
				if (baseBuffContainer.CheckHadBuff(_buffId.get_Item(i)))
				{
					return result;
				}
			}
			return -1;
		}
		return skillId;
	}

	public override void Clear()
	{
		base.Clear();
		_counterId = "-1";
		_counterFrom = "0";
		_skillId = -1;
		_changeCount = 1;
		_changeType = "0";
	}
}
