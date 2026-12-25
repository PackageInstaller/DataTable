using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class SkillFuncTypeHelper
{
	public static bool _0024rEb(SkillFuncType p1)
	{
		if (p1 != SkillFuncType.SkillFuncType_AttachBufOnTwoPos && p1 != SkillFuncType.SkillFuncType_SummonOnTwoPos && p1 != SkillFuncType.SkillFuncType_TeleportAndCastDirSkill && p1 != SkillFuncType.SkillFuncType_TeleportAndSummonRush && p1 != SkillFuncType.SkillFuncType_DoubleNonNormal && p1 != SkillFuncType.SkillFuncType_DivertBufBetweenTwoSelect && p1 != SkillFuncType.SkillFuncType_SummonFacilitieOnTwoPos && p1 != SkillFuncType.SkillFuncType_SelectTargetAndDir && p1 != SkillFuncType.SkillFuncType_SelectTargetAndDirWithOtherCharacter && p1 != SkillFuncType.SkillFuncType_DisplaceToFacilitie)
		{
			return p1 == SkillFuncType.SkillFuncType_NorNormalLine;
		}
		return true;
	}

	public static bool _0024REb(SkillFuncType p1)
	{
		if (p1 != SkillFuncType.SkillFuncType_Teleport)
		{
			return p1 == SkillFuncType.SkillFuncType_TeleportFacilitie;
		}
		return true;
	}
}
