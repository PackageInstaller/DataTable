using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyItemPoolName
{
	public const string Item = "Item";

	public const string ItemDown = "ItemDown";

	public const string ItemDownName = "ItemDownName";

	public const string ItemUpActivity = "ItemUpActivity";

	public const string ItemUpPeak = "ItemUpPeak";

	public const string ItemUpPeakRank = "ItemUpPeakRank";

	public const string ItemUpPlay = "ItemUpPlay";

	public const string ItemUpPlayMain = "ItemUpPlayMain";

	public const string ItemUpPlayerInfo = "ItemUpPlayerInfo";

	public const string ItemUpSBV = "ItemSBV";

	public const string ItemUpSouShenMain = "ItemSSMain";

	public const string ItemUpBaiChuan = "ItemUpBaiChuan";

	public const string ItemUpBaiChuanN = "ItemUpBaiChuanN";

	public const string ItemUpXiaZhu = "ItemUpXiaZhu";

	public static string Type2PoolName(TianDiJourneyMilestoneType _1)
	{
		switch (_1)
		{
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Join:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Open:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Miss:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_AbyssChallengeNormal:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_AbyssChallengeHard:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_BuddhaReachMax:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_TearlessGameReachMax:
			return "ItemUpActivity";
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GDTribulation_Boss:
			return "ItemUpBaiChuan";
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GDTribulation_Challenge:
			return "ItemUpBaiChuanN";
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonStart:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonRecord:
			return "ItemUpPeak";
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaRank_SeasonStart:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaRank_SeasonRecord:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaPlayOff_SeasonStart:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaPlayOff_SeasonRecord:
			return "ItemUpPeakRank";
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SelfBuildSect_SeasonStart:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SelfBuildSect_SeasonEnd:
			return "ItemSBV";
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_FirstGain:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_Star6:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_GainSkin:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_DivineWeaponEnhance:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Jewelry:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_HeadFrame:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Pet:
			return "ItemDown";
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_MingPai:
			return "ItemDownName";
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Main:
			return "ItemUpPlayMain";
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SouShen_MainEvent:
			return "ItemSSMain";
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Rift:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_YiJianLu:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Clique:
			return "ItemUpPlay";
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_CreateRole:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_ReachLevel:
			return "ItemUpPlayerInfo";
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_BotGame:
			return "ItemUpXiaZhu";
		default:
			return "Item";
		}
	}
}
