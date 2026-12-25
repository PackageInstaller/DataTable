using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class ActorSkillFactory
{
	public static ActorSkillBase _0024CFA(int p1, ISkillEnv p2)
	{
		ConfigDataSkillInfo configDataSkillInfo = _0024eFA(p1);
		if (configDataSkillInfo == null)
		{
			return null;
		}
		ActorSkillBase actorSkillBase = null;
		return configDataSkillInfo.SkillFuncType switch
		{
			SkillFuncType.SkillFuncType_AttachBuf => (ActorSkillBase)new ActorSkillAttachBuf(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_Normal => new ActorSkillNormalAttackBase(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_NonNormal => new ActorSkillNonNormalAttackBase(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_CooperateAttackAttachBuf => new ActorSkillCooperateAttackAttachBuf(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_CooperateAttackHitAttachBuf => new ActorSkillCooperateAttackHit(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_Summon => new ActorSkillSummon(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_SummonRandom => new ActorSkillSummonRandom(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_SummonRandomMultiNearby => new ActorSkillSummonRandomMultiNearby(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_Replace => new ActorSkillReplace(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_ExtraActive => new ActorSkillExtraActive(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_DisperseBuf => new ActorSkillDisperseBuf(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_StealBuf => new ActorSkillStealBuf(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_Teleport => new ActorSkillTeleport(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_AttractNearby => new ActorSkillAttractNearby(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_NonNormalExtraActive => new ActorSkillNonNormalExtraActive(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_AttachBufExtraActive => new ActorSkillAttachBufExtraActive(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_SummonFacilitie => new ActorSkillSummonFacilitie(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_ExchangePosition => new ActorSkillExchangePosition(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_DisplaceNonNormal => new ActorSkillDisplaceNonNormal(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_Traction => new ActorSkillTraction(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_HomologySkillAsParentShow => null, 
			SkillFuncType.SkillFuncType_Metamorphosis => new ActorSkillMetamorphosis(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_NonNormalWithOtherCharacter => new ActorSkillNonNormalWithOtherCharacter(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_NonNormalWithOtherCharacterV2 => new ActorSkillNonNormalWithOtherCharacterV2(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_NonNormalWithLineDampedDamage => new ActorSkillNonNormalWithLineDampedDamage(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_NonNormalWithTridentDamageShare => new ActorSkillNonNormalWithTridentDamageShare(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_NonNormalWithFirstTargetPerLine => new ActorSkillNonNormalWithFirstTargetPerLine(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_BounceFlyingObjectHit => new ActorSkillNonNormalBounceFlyingObjectHit(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_NonNormalAttackAndBounceFlyingObjectHit => new ActorSkillNonNormalAttackAndBounceFlyingObjectHit(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_NonNormalAttachBuf2TargetWithLinerChangeLevel => new ActorSkillNonNormalAttachBuf2TargetWithLinerChangeLevel(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_SummonDuplicatedCharacter => new ActorSkillSummonDuplicatedCharacter(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_NonNormalWithOtherCharacterInEffectTargets => new ActorSkillNonNormalWithOtherCharacterInEffectTargets(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_NonNormalWithDistanceDampedDamage => new ActorSkillNonNormalWithDistanceDampedDamage(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_AttachBufToMeAndTarget => new ActorSkillAttachBufToMeAndTarget(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_SummonFacilitieBothSides => new ActorSkillSummonFacilitieBothSides(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_PushByVerticalDirection => new ActorSkillPushByVerticalDirection(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_SummonOnTwoPos => new ActorSkillSummonSummonOnTwoPos(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_AttachBufOnTwoPos => new ActorSkillAttachBufOnTwoPos(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_Copy => new ActorSkillCopy(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_AttachBufWithDir => new ActorSkillAttachBufWithDir(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_PurchaseItem => new ActorSkillPurchaseItem(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_CooperateAttackHitAndAttachBufBefore => new ActorSkillCooperateAttackHitAndAttachBufBefore(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_TeleportAndCastDirSkill => new ActorSkillTeleportAndCastDirSkill(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_TeleportAndSummonRush => new ActorSkillTeleportAndSummonRush(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_AttachBufToFacilitie => new ActorSkillAttachBufToFacilitie(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_TractionWithOtherCharacter => new ActorSkillTractionWithOtherCharacter(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_DivertBufBetweenTwoSelect => new ActorSkillDivertBufBetweenTwoSelect(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_DoubleNonNormal => new ActorSkillDoubleNonNormal(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_TeleportFacilitie => new ActorSkillTeleportFacilitie(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_CopyFromFacility => new ActorSkillCopyFromFacility(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_SummonFacilitieOnTwoPos => new ActorSkillSummonFacilitieOnTwoPos(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_SelectTargetAndDirWithOtherCharacter => new ActorSkillSelectTargetAndDirWithOtherCharacter(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_SelectTargetAndDir => new ActorSkillSelectTargetAndDir(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_DisplaceToFacilitie => new ActorSkillDisplaceToFacilitie(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_NorNormalLine => new ActorSkillNorNormalLine(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_RushAndNormal => new ActorSkillRushAndNormal(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_CoverGroundBuffNonNormal => new ActorSkillCoverGroundBuffNonNormal(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_FlySling => new ActorSkillFlySling(configDataSkillInfo, p2), 
			SkillFuncType.SkillFuncType_RushAndReverseAttack => new ActorSkillRushAndReverseAttack(configDataSkillInfo, p2), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public static ActorPassiveSkill _0024dFA(int p1, ISkillEnv p2)
	{
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
		if (configDataPassiveSkillInfo == null)
		{
			DebugUtility._0024WDb("BattleActorCompPassiveSkill::InitPassiveSkill fail conf not exist passiveSkillId:{0}", p1);
			return null;
		}
		return new ActorPassiveSkill(configDataPassiveSkillInfo, p2);
	}

	public static List<ActorSkillBase> _0024DFA(int p1, ISkillEnv p2)
	{
		if (!ConfigDataLoader.Instance.IsHomologySkillParentId(p1))
		{
			DebugUtility._0024WDb("CreateHomologySkillInstancesByParentId fail .homologySkillParentId:{0} not parentId", p1);
			return null;
		}
		List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(p1);
		if (homologySkillChildIdsByParentId == null || homologySkillChildIdsByParentId.Count == 0)
		{
			DebugUtility._0024WDb("CreateHomologySkillInstancesByParentId fail .homologySkillParentId:{0} has no childId", p1);
			return null;
		}
		List<ActorSkillBase> list = new List<ActorSkillBase>();
		foreach (int item in homologySkillChildIdsByParentId)
		{
			ActorSkillBase actorSkillBase = _0024CFA(item, p2);
			if (actorSkillBase != null)
			{
				list.Add(actorSkillBase);
			}
		}
		return list;
	}

	private static ConfigDataSkillInfo _0024eFA(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
	}
}
