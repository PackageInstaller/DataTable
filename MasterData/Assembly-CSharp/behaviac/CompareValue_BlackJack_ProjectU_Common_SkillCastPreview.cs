using BlackJack.ProjectU.Common;

namespace behaviac;

public class CompareValue_BlackJack_ProjectU_Common_SkillCastPreview : ICompareValue<SkillCastPreview>
{
	public override bool _0024HTc(SkillCastPreview _1, SkillCastPreview _1)
	{
		return _1 == _1;
	}

	public override bool _0024iTc(SkillCastPreview _1, SkillCastPreview _1)
	{
		return !_0024HTc(_1, _1);
	}
}
