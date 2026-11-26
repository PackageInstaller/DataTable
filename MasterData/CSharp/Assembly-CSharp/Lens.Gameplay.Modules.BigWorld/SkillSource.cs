using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

public struct SkillSource
{
	public ulong relatedIndex;

	public SkillVerifyType skillVerifyType;

	public uint source_id;

	public static SkillSource s_null;
}
