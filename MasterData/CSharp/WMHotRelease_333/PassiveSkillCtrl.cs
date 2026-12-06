using System.Collections.Generic;

public class PassiveSkillCtrl : ITrigger
{
	protected BaseUnitCtrl _unit;

	protected SkillInfo _skill;

	protected int _dynamicId;

	private SkillCounter _pauseCount;

	protected List<GridVector> RangeGrids = new List<GridVector>();

	public virtual void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		_unit = unit;
		_skill = skill;
		_dynamicId = ((!(_unit != null)) ? (-1) : _unit.model.dynamicId);
		_pauseCount = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		RangeGrids.Clear();
		RangeGrids.AddRange(_skill.skBase.rangeGrids);
	}

	public virtual void Start(PerformData performData)
	{
	}

	public virtual void OnPause(PerformData performData)
	{
	}

	public virtual void OnContinue(PerformData performData)
	{
	}

	public void Pause(PerformData performData)
	{
		_pauseCount.RawChangeCount(performData, isSet: false, 1);
		if (_pauseCount.GetCounterTimes() == 1)
		{
			OnPause(performData);
		}
	}

	public void Continue(PerformData performData)
	{
		if (_pauseCount.GetCounterTimes() > 0)
		{
			_pauseCount.RawChangeCount(performData, isSet: false, -1);
			if (_pauseCount.GetCounterTimes() == 0)
			{
				OnContinue(performData);
			}
		}
	}

	public bool IsPausing()
	{
		return _pauseCount.GetCounterTimes() > 0;
	}

	public SkillInfo GetSkillInfo()
	{
		return _skill;
	}

	public virtual void Disable(PerformData performData)
	{
	}

	public virtual void Clear()
	{
		_unit = null;
		_skill = null;
		_dynamicId = -1;
	}

	public virtual void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public virtual void RevertTrigger(int index, TriggerParam param)
	{
	}

	public virtual void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
