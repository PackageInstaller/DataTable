public class SkillEventListenerData : BattlePerformData
{
	private int _componentId = -1;

	private int _eventId = -1;

	private bool _add = true;

	public void Init(int componentId, int eventId, bool add)
	{
		_componentId = componentId;
		_eventId = eventId;
		_add = add;
	}

	public override void PreExcute()
	{
		base.PreExcute();
		SkillEventListener componentInUseById = SkillComponentManager.Inst.GetComponentInUseById<SkillEventListener>(_componentId);
		if (_add)
		{
			componentInUseById.AddListener(_eventId);
		}
		else
		{
			componentInUseById.RemoveListener(_eventId);
		}
	}

	public override void Undo()
	{
		base.Undo();
		SkillEventListener componentInUseById = SkillComponentManager.Inst.GetComponentInUseById<SkillEventListener>(_componentId);
		if (_add)
		{
			componentInUseById.RemoveListener(_eventId);
		}
		else
		{
			componentInUseById.AddListener(_eventId);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_componentId = -1;
		_eventId = -1;
		_add = true;
	}
}
