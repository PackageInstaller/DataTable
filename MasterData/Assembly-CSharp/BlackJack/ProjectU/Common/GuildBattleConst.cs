using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class GuildBattleConst
{
	public static int DefaultGrade = GuildBattleHelper._0024qIb(GuildBattleGrade.GuildBattleGrade_Bronze, 0);

	public const int InvalidSeasonId = -1;

	public const int InvalidConfigId = -1;

	public const int InvalidRank = -1;

	public const int InvalidGroupId = -1;

	public const int UniqueGroupIdOffset = 10000;

	public const int CrystalHPUnchangngedTag = int.MinValue;

	public const int CrystalKilledTag = 10000;

	public const int AlreadyReachDestinationRank = 999;

	public const int BattleTypeTagInvalid = -1;

	public const int BattleTypeTagAttack = 0;

	public const int BattleTypeTagSimulateAttack = 1;

	public const int NumPveLevelGroup = 2;

	public const int PVELevelCount = 3;

	public const int GuildPVELibraryID1 = 1;

	public const int GuildPVELibraryID2 = 2;

	public const int HeroCountPerLevel = 5;

	public const int HeroNumber = 15;

	public const int MaxTeamMember = 10;

	public const int SingleCharacterPickNum = 10;

	public const int PVEDataGenerateCountPerGuildBattle = 5;

	public static int[] PVEHeroActorIds = new int[5] { 301, 302, 303, 304, 305 };

	public const long EntityAutoSaveVersionChangeCount = 100L;

	public const int EntityAutoSaveTimeIntervalSec = 1800;

	public const int GroupAutoSaveTimeIntervalSec = 1800;
}
