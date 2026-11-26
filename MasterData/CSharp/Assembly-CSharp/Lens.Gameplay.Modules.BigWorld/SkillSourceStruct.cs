namespace Lens.Gameplay.Modules.BigWorld;

public struct SkillSourceStruct(int skillId, int skillIndex = 0, ulong? sourceParam = null)
{
	public int skillId = skillId;

	public int skillIndex = skillIndex;

	public ulong? sourceParam = sourceParam;

	public static SkillSourceStruct s_default = s_default;
}
