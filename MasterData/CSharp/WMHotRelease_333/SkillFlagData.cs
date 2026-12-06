public class SkillFlagData : BattlePerformData
{
	private int _componentId = -1;

	private bool _value = true;

	public void Init(int componentId, bool value)
	{
		_componentId = componentId;
		_value = value;
	}

	public override void PreExcute()
	{
		base.PreExcute();
		SkillFlag componentInUseById = SkillComponentManager.Inst.GetComponentInUseById<SkillFlag>(_componentId);
		componentInUseById.SetFlag(_value);
	}

	public override void Undo()
	{
		base.Undo();
		SkillFlag componentInUseById = SkillComponentManager.Inst.GetComponentInUseById<SkillFlag>(_componentId);
		componentInUseById.SetFlag(!_value);
	}

	public override void Clear()
	{
		base.Clear();
		_componentId = -1;
		_value = true;
	}
}
