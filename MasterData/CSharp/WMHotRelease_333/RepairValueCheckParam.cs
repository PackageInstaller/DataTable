using System.Collections.Generic;

public class RepairValueCheckParam : IParam
{
	public DamageType Type;

	public BaseUnitCtrl Target;

	public BaseUnitCtrl Attacker;

	public int SkillId = -1;

	public Dictionary<AttributeType, float> AttributeChange = new Dictionary<AttributeType, float>();

	public PerformData PerformData;

	public void AddAttributeChange(AttributeType type, float number)
	{
		if (AttributeChange.ContainsKey(type))
		{
			AttributeChange.get_Item(type) += number;
		}
		else
		{
			AttributeChange.Add(type, number);
		}
	}

	public override void Clear()
	{
		SkillId = -1;
		Type = DamageType.None;
		AttributeChange.Clear();
		PerformData = null;
		Attacker = null;
		Target = null;
	}
}
