using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class ActorSkillFactory
{
	public static ActorSkillBase _0024zfA(int _1, ISkillEnv _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = _0024AFA(_1);
		if (configDataSkillInfo == null)
		{
			return null;
		}
		ActorSkillBase actorSkillBase = null;
		return configDataSkillInfo.SkillFuncType switch
		{
			SkillFuncType.SkillFuncType_AttachBuf => (ActorSkillBase)new ActorSkillAttachBuf(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_Normal => new ActorSkillNormalAttackBase(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_NonNormal => new ActorSkillNonNormalAttackBase(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_CooperateAttackAttachBuf => new ActorSkillCooperateAttackAttachBuf(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_CooperateAttackHitAttachBuf => new ActorSkillCooperateAttackHit(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_Summon => new ActorSkillSummon(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_SummonRandom => new ActorSkillSummonRandom(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_SummonRandomMultiNearby => new ActorSkillSummonRandomMultiNearby(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_Replace => new ActorSkillReplace(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_ExtraActive => new ActorSkillExtraActive(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_DisperseBuf => new ActorSkillDisperseBuf(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_StealBuf => new ActorSkillStealBuf(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_Teleport => new ActorSkillTeleport(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_AttractNearby => new ActorSkillAttractNearby(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_NonNormalExtraActive => new ActorSkillNonNormalExtraActive(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_AttachBufExtraActive => new ActorSkillAttachBufExtraActive(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_SummonFacilitie => new ActorSkillSummonFacilitie(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_ExchangePosition => new ActorSkillExchangePosition(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_DisplaceNonNormal => new ActorSkillDisplaceNonNormal(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_Traction => new ActorSkillTraction(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_HomologySkillAsParentShow => null, 
			SkillFuncType.SkillFuncType_Metamorphosis => new ActorSkillMetamorphosis(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_NonNormalWithOtherCharacter => new ActorSkillNonNormalWithOtherCharacter(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_NonNormalWithOtherCharacterV2 => new ActorSkillNonNormalWithOtherCharacterV2(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_NonNormalWithLineDampedDamage => new ActorSkillNonNormalWithLineDampedDamage(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_NonNormalWithTridentDamageShare => new ActorSkillNonNormalWithTridentDamageShare(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_NonNormalWithFirstTargetPerLine => new ActorSkillNonNormalWithFirstTargetPerLine(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_BounceFlyingObjectHit => new ActorSkillNonNormalBounceFlyingObjectHit(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_NonNormalAttackAndBounceFlyingObjectHit => new ActorSkillNonNormalAttackAndBounceFlyingObjectHit(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_NonNormalAttachBuf2TargetWithLinerChangeLevel => new ActorSkillNonNormalAttachBuf2TargetWithLinerChangeLevel(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_SummonDuplicatedCharacter => new ActorSkillSummonDuplicatedCharacter(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_NonNormalWithOtherCharacterInEffectTargets => new ActorSkillNonNormalWithOtherCharacterInEffectTargets(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_NonNormalWithDistanceDampedDamage => new ActorSkillNonNormalWithDistanceDampedDamage(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_AttachBufToMeAndTarget => new ActorSkillAttachBufToMeAndTarget(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_SummonFacilitieBothSides => new ActorSkillSummonFacilitieBothSides(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_PushByVerticalDirection => new ActorSkillPushByVerticalDirection(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_SummonOnTwoPos => new ActorSkillSummonSummonOnTwoPos(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_AttachBufOnTwoPos => new ActorSkillAttachBufOnTwoPos(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_Copy => new ActorSkillCopy(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_AttachBufWithDir => new ActorSkillAttachBufWithDir(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_PurchaseItem => new ActorSkillPurchaseItem(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_CooperateAttackHitAndAttachBufBefore => new ActorSkillCooperateAttackHitAndAttachBufBefore(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_TeleportAndCastDirSkill => new ActorSkillTeleportAndCastDirSkill(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_TeleportAndSummonRush => new ActorSkillTeleportAndSummonRush(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_AttachBufToFacilitie => new ActorSkillAttachBufToFacilitie(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_TractionWithOtherCharacter => new ActorSkillTractionWithOtherCharacter(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_DoubleNonNormal => new ActorSkillDoubleNonNormal(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_TeleportFacilitie => new ActorSkillTeleportFacilitie(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_CopyFromFacility => new ActorSkillCopyFromFacility(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_SummonFacilitieOnTwoPos => new ActorSkillSummonFacilitieOnTwoPos(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_SelectTargetAndDir => new ActorSkillSelectTargetAndDir(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_DisplaceToFacilitie => new ActorSkillDisplaceToFacilitie(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_NorNormalLine => new ActorSkillNorNormalLine(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_RushAndNormal => new ActorSkillRushAndNormal(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_CoverGroundBuffNonNormal => new ActorSkillCoverGroundBuffNonNormal(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_FlySling => new ActorSkillFlySling(configDataSkillInfo, _1), 
			SkillFuncType.SkillFuncType_RushAndReverseAttack => new ActorSkillRushAndReverseAttack(configDataSkillInfo, _1), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public static ActorPassiveSkill _0024ZfA(int _1, ISkillEnv _1)
	{
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
		if (configDataPassiveSkillInfo == null)
		{
			DebugUtility._0024Pdb("BattleActorCompPassiveSkill::InitPassiveSkill fail conf not exist passiveSkillId:{0}", _1);
			return null;
		}
		return new ActorPassiveSkill(configDataPassiveSkillInfo, _1);
	}

	public static List<ActorSkillBase> _0024aFA(int _1, ISkillEnv _1)
	{
		if (!ConfigDataLoader.Instance.IsHomologySkillParentId(_1))
		{
			DebugUtility._0024Pdb("CreateHomologySkillInstancesByParentId fail .homologySkillParentId:{0} not parentId", _1);
			return null;
		}
		List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(_1);
		if (homologySkillChildIdsByParentId == null || homologySkillChildIdsByParentId.Count == 0)
		{
			DebugUtility._0024Pdb("CreateHomologySkillInstancesByParentId fail .homologySkillParentId:{0} has no childId", _1);
			return null;
		}
		List<ActorSkillBase> list = new List<ActorSkillBase>();
		foreach (int item in homologySkillChildIdsByParentId)
		{
			ActorSkillBase actorSkillBase = _0024zfA(item, _1);
			if (actorSkillBase != null)
			{
				list.Add(actorSkillBase);
			}
		}
		return list;
	}

	private static ConfigDataSkillInfo _0024AFA(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
	}
}
