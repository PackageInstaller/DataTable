namespace Azur.Gameplay.Rogue;

public class RogueSkillLine
{
	public int skillIdA;

	public int skillIdB;

	public ERogueSkillPointLineState state;

	public RogueSkillLine(int skillIdA, int skillIdB)
	{
		skillIdA = skillIdA;
		skillIdB = skillIdB;
	}
}
