namespace Lens.Gameplay.Modules.BigWorld;

public struct NextSkillParam
{
	public int nextSkillId;

	public int nextSkillIndex;

	public bool ignoreSkillCd;

	public static NextSkillParam Default => new NextSkillParam
	{
		nextSkillId = -1,
		nextSkillIndex = -1,
		ignoreSkillCd = false
	};
}
