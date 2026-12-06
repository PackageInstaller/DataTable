public class ChangeAttributeData : BattlePerformData
{
	public AttributeType AttributeType;

	public int OldValue;

	public int NewValue;

	public BaseUnitCtrl Target;

	public int CasterId = -1;

	public override void PreExcute()
	{
		if (Target != null && OldValue != NewValue)
		{
			SetUnitAttribute.SetAttribute(Target, AttributeType, NewValue, CasterId);
		}
	}

	public override void Undo()
	{
		if (Target != null && OldValue != NewValue)
		{
			SetUnitAttribute.SetAttribute(Target, AttributeType, OldValue, CasterId);
		}
	}

	public override void Clear()
	{
		base.Clear();
		AttributeType = AttributeType.None;
		OldValue = 0;
		NewValue = 0;
		Target = null;
		CasterId = -1;
	}
}
