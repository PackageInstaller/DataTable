using System.Collections.Generic;
using UnityEngine;

public class CounterLogic : BaseSkillLogic, IUndo
{
	private int _times = 1;

	private string _counterId = "-1";

	private readonly List<int> _record = new List<int>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		UndoCtrl.inst.Add(this);
		base.Init(data, unit, grid);
		_times = int.Parse(data.SkillParamDic.get_Item("times").ToString());
		_counterId = data.Id;
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		return PerformData.NextPerform[0];
	}

	public int GetCounterTimes()
	{
		return _times;
	}

	public string GetCounterId()
	{
		return _counterId;
	}

	public void ReduceTimes(int value)
	{
		if (_times == 0 && HotApp.inst.IsEditor)
		{
			Debug.LogError("_times已经为0了还在扣除次数，技能：" + PerformData.SkillId);
		}
		_times -= value;
	}

	public void AddTimes(int value)
	{
		_times += value;
	}

	public void SetTimes(int value)
	{
		_times = value;
	}

	public override void Clear()
	{
		base.Clear();
		_times = 1;
		_counterId = "-1";
	}

	public void Undo(PerformData performData)
	{
		int num = _record.Undo();
		if (num == -1)
		{
			this.RemoveUndo();
		}
		else
		{
			_times = num;
		}
	}

	public void Record()
	{
		_record.Record(_times);
	}
}
