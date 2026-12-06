using System.Collections.Generic;

public class SkillCounter : SkillComponent
{
	private int _count;

	private readonly List<int> _record = new List<int>();

	public int GetCounterTimes()
	{
		return _count;
	}

	public void SetTimes(int value)
	{
		_count = value;
	}

	public void RawChangeCount(PerformData performData, bool isSet, int value)
	{
		SkillCounterData battleData = BattleDataPool.Inst.GetBattleData<SkillCounterData>();
		battleData.Init(Id, isSet, value);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}

	public override void Clear()
	{
		base.Clear();
		_count = 0;
	}

	public override void Undo(PerformData performData)
	{
		int num = _record.Undo();
		if (num == -1)
		{
			this.RemoveUndo();
		}
		else
		{
			_count = num;
		}
	}

	public override void Record()
	{
		_record.Record(_count);
	}
}
