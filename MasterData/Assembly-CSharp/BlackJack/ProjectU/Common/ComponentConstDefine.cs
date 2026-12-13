using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public static class ComponentConstDefine
{
	public static class Basic
	{
		public const int GameDailyFreshTimeHour = 5;

		public const int GameWeekFreshTimeHour = 5;

		public const int UserSummaryCacheOverdueSeconds = 120;

		public const int UpdateRedisOnlineInfoPeriod = 30000;

		public const int RedisUserSummaryExpiredSec = 180;

		public const int ClientTickSyncServerPeriond = 5000;

		public const int GuildSummaryExpiredSec = 180;

		public const int RedisCharInstanceInfoExpiredSec = 180;

		public const int Voucher2StoreItemPriceRatio = 10;
	}

	public static class Character
	{
		public const int RedisCharSimpleInfoExpiredSec = 180;

		public static List<int> LeadingRole = new List<int> { 100100000, 100100200, 100100700 };

		public const int OneClickInnerForceRefinedAddPoint = 2;

		public const int InnerForceRefinedMaxPoint = 6;
	}

	public static class Mail
	{
		public const int CustomMailTemplateId = 0;
	}

	public static class Chat
	{
		public const int DefaultChatBroadcastAbandonMaxMsgSize = 10000;

		public const int DefaultChatMsgCacheCountMaxInWorldChannel = 1000;

		public const int ChatVoiceTimeoutInWorldChannel = 7200000;

		public const int ChatVoiceCacheCountMaxInWorldChannel = 1000;

		public const int DefaultChatMsgLengthPerTick = 5;

		public const int DefaultChatMsgCacheCountMaxInSystemChannel = 1000;

		public const int ChatIntervalCD = 2000;

		public const int DefaultChatMsgQueueMaxSize = 200;

		public const int ChatMsgCacheCountMaxInGuildChannel = 1000;

		public const int ChatMsgNeedBroadcastMaxSecondPeriond = 10;
	}

	public static class Friend
	{
		public const int BussinessCardShowCharacterCount = 5;

		public const int GsInviteFriendCountCache = 50;

		public const int BusinessCardCustomCharacterCount = 5;
	}

	public static class DelegateMission
	{
		public const int DelegateMissionTickInterval = 5;

		public const int DelegateMissionMaxRewardRatio = 120;

		public const int DelegateMissionRatioPerCond = 5;

		public const double DelegateMissionLeaderTimePercent = 0.75;
	}

	public static class Arena
	{
		public const int ArenaMinArenaPoints = 100;

		public const int ArenaOpponentNumsPerZone = 1;

		public const int ArenaOpponentNums = 3;

		public const int ArenaThisWeekBattleIdNums = 3;

		public const int ArenaThisWeekRuleIdNums = 3;

		public const int ArenaRevengeOpponentIndex = 1;
	}

	public static class Mission
	{
		public const int NoviceMissionLastDays = 7;

		public const int MissionTickPeriod = 5000;

		public const int DailyMissionScoreReachHundred = 100;
	}

	public static class Team
	{
		public const int DefaultMaxTeamCapacity = 3;

		public const int NonPublicLeaderKickOutTimeSeconds = 300;

		public const int PublicLeaderKickOutTimeSeconds = 180;

		public const int TeamMemberDisconnectTimeQuitTeam = 30;

		public const int TeamPrepareTimeoutCD = 10;

		public const int TeamViewCD = 2;

		public const int TeamViewMaxSize = 200;

		public const int TeamInitFormationCharacterCount = 5;
	}

	public static class Guild
	{
		public const int SearchGuildShowMaxSize = 5;

		public const int TickGuildMissionPeriond = 10;

		public const int TickGuildMomentPeriond = 10;

		public const int TickGuildActivityPeriond = 10;

		public const int RemoveGuildMomentMaxCount = 10;
	}

	public static class RankingList
	{
		public const int ExactTopCount = 100;

		public const int QueryPeriod = 5000;

		public const int TopFive = 5;

		public const int TopFifteen = 15;

		public const int ChampionChar = 1;

		public const int CachePeriod = 180;
	}

	public static class LoginQueue
	{
		public const string LoginQueueUrlPrefixesSign = "321.*-abc.*";
	}

	public static class Chasm
	{
		public const int SubmitItemCacheCount = 100;
	}

	public static class PeakArena
	{
		public const int MaxDegradeCount = 2;

		public const int MaxHotChangeValue = 400;

		public const int SingleCharacterPickNum = 10;
	}

	public static class SoulStone
	{
		public const int RedefineSuccessPrecentMaxValue = 10000;

		public const int SoulFilterPlanMaxFilterInfoCount = 32;

		public const int SoulFilterPlanExportExpireDays = 30;

		public const int SuhunMinLockedPropertyCount = 1;
	}

	public static class Home
	{
		public const int TickPeriod = 5;

		public static readonly List<RectificationParam> EmptyRectificationParams = new List<RectificationParam>();
	}

	public static class JewelryPlan
	{
		public const int MaxPlanPerChar = 3;

		public const int JewelryPlanNameLengthUpperLimit = 6;
	}

	public static class YunShan
	{
		public const ushort MaxEquipGuardCount = 2;

		public const ushort MaxGuardCount = 2000;

		public const ushort MaxTeamMemberCount = 20;
	}

	public static class StarShift
	{
		public const short MaxWeaponGrade = 4;

		public const short MaxCommonStargazingCount = 4;
	}

	public static class FengShen
	{
		public const int DefaultInvalidRoundId = 0;

		public const int DefaultScheduleId = -1;
	}

	public static class HotSpring
	{
		public const int MaxLevelHeartCount = 1000;

		public const int MaxHeartCount = 99999;

		public const int MaxLevelFinishWishCount = 1000;

		public const int MaxFinishWishCount = 99999;

		public const int MaxLevelFinishTimeLimitWishCount = 1000;

		public const int MaxFinishTimeLimitWishCount = 99999;

		public const int DefaultStartLevelId = 0;

		public const int DefaultStartRandomSeed = 0;

		public const int MaxGlobalBroadcastCacheCount = 100;
	}
}
