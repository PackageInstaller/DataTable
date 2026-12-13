using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class SkillFuncTypeHelper
{
	public static bool _0024keb(SkillFuncType _1)
	{
		if (_1 != SkillFuncType.SkillFuncType_AttachBufOnTwoPos && _1 != SkillFuncType.SkillFuncType_SummonOnTwoPos && _1 != SkillFuncType.SkillFuncType_TeleportAndCastDirSkill && _1 != SkillFuncType.SkillFuncType_TeleportAndSummonRush && _1 != SkillFuncType.SkillFuncType_DoubleNonNormal && _1 != SkillFuncType.SkillFuncType_SummonFacilitieOnTwoPos && _1 != SkillFuncType.SkillFuncType_SelectTargetAndDir && _1 != SkillFuncType.SkillFuncType_DisplaceToFacilitie)
		{
			return _1 == SkillFuncType.SkillFuncType_NorNormalLine;
		}
		return true;
	}

	public static bool _0024Keb(SkillFuncType _1)
	{
		if (_1 != SkillFuncType.SkillFuncType_Teleport)
		{
			return _1 == SkillFuncType.SkillFuncType_TeleportFacilitie;
		}
		return true;
	}
}
