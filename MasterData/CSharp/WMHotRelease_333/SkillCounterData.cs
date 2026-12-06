public class SkillCounterData : BattlePerformData
{
	private int _componentId = -1;

	private int _value;

	private bool _isSet;

	private int _oldValue;

	public void Init(int componentId, bool isSet, int value)
	{
		_componentId = componentId;
		_isSet = isSet;
		_value = value;
	}

	public override void PreExcute()
	{
		base.PreExcute();
		SkillCounter componentInUseById = SkillComponentManager.Inst.GetComponentInUseById<SkillCounter>(_componentId);
		_oldValue = componentInUseById.GetCounterTimes();
		int num = 0;
		if (_isSet)
		{
			num = _value;
		}
		else
		{
			num = _oldValue + _value;
			if (num < 0)
			{
				num = 0;
			}
		}
		componentInUseById.SetTimes(num);
	}

	public override void Undo()
	{
		base.Undo();
		SkillCounter componentInUseById = SkillComponentManager.Inst.GetComponentInUseById<SkillCounter>(_componentId);
		componentInUseById.SetTimes(_oldValue);
	}

	public override void Clear()
	{
		base.Clear();
		_componentId = -1;
		_value = 0;
		_oldValue = 0;
		_isSet = false;
	}
}
