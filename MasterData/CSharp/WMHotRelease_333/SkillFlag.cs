using System.Collections.Generic;

public class SkillFlag : SkillComponent
{
	private bool _flag;

	private readonly List<int> _record = new List<int>();

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool flag)
	{
		_flag = flag;
	}

	public void RawSetFlag(PerformData performData, bool value)
	{
		SkillFlagData battleData = BattleDataPool.Inst.GetBattleData<SkillFlagData>();
		battleData.Init(Id, value);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}

	public override void Clear()
	{
		base.Clear();
		_flag = false;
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
			_flag = num == 1;
		}
	}

	public override void Record()
	{
		_record.Record(_flag ? 1 : 0);
	}
}
