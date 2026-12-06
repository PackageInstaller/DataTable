using System.Collections.Generic;

public class BaseSkillCDCtrl : IUndo
{
	protected bool _isPause;

	protected int _dynamicId = -1;

	protected SkillInfo _skill;

	private readonly List<int> _record = new List<int>();

	public virtual void Init(int dynamicId, SkillInfo skill)
	{
		UndoCtrl.inst.Add(this);
		_dynamicId = dynamicId;
		_skill = skill;
	}

	public virtual void SetPause(bool isPause)
	{
		_isPause = isPause;
	}

	public virtual void OnBattleStart()
	{
	}

	public virtual void AfterSkillTrigger(int newCD = -1)
	{
	}

	public virtual void Clear()
	{
	}

	public virtual void SetSkillReady()
	{
	}

	public virtual void SetSkillReadyDebug()
	{
	}

	public virtual void SetCD(int num)
	{
	}

	public virtual int GetCD()
	{
		return 0;
	}

	public virtual void Undo(PerformData performData)
	{
		int num = _record.Undo();
		if (num == -1)
		{
			this.RemoveUndo();
		}
		else
		{
			_isPause = num == 1;
		}
	}

	public virtual void Record()
	{
		_record.Record(_isPause ? 1 : 0);
	}
}
