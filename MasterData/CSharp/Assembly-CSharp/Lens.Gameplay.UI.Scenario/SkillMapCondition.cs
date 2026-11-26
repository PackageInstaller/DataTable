namespace Lens.Gameplay.UI.Scenario;

public struct SkillMapCondition
{
	public enum SkillMapCondType
	{
		Attr,
		Unlock
	}

	public SkillMapCondType condType;

	public int attribute;

	public int rank;

	public bool isUnlock;

	public string condDesc;
}
