using BlackJack.ProjectU.Common;

namespace behaviac;

public class CompareValue_BlackJack_ProjectU_Common_SkillCastPreview : ICompareValue<SkillCastPreview>
{
	public override bool _0024YYc(SkillCastPreview p1, SkillCastPreview p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(SkillCastPreview p1, SkillCastPreview p2)
	{
		return !_0024YYc(p1, p2);
	}
}
