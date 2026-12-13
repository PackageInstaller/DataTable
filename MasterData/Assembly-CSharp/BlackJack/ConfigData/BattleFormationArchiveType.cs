using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BattleFormationArchiveType
{
	[OriginalName("BattleFormationArchiveType_None")]
	BattleFormationArchiveType_None = 0,
	[OriginalName("BattleFormationArchiveType_Scenario")]
	BattleFormationArchiveType_Scenario = 1,
	[OriginalName("BattleFormationArchiveType_WayPointEvent")]
	BattleFormationArchiveType_WayPointEvent = 2,
	[OriginalName("BattleFormationArchiveType_WayPointRandomEvent")]
	BattleFormationArchiveType_WayPointRandomEvent = 3,
	[OriginalName("BattleFormationArchiveType_ArenaAttack")]
	BattleFormationArchiveType_ArenaAttack = 6,
	[OriginalName("BattleFormationArchiveType_SecretsCreateLife")]
	BattleFormationArchiveType_SecretsCreateLife = 7,
	[OriginalName("BattleFormationArchiveType_SecretsSpiritLight")]
	BattleFormationArchiveType_SecretsSpiritLight = 8,
	[OriginalName("BattleFormationArchiveType_SecretsArrestWarrant")]
	BattleFormationArchiveType_SecretsArrestWarrant = 9,
	[OriginalName("BattleFormationArchiveType_PVP")]
	BattleFormationArchiveType_PVP = 10,
	[OriginalName("BattleFormationArchiveType_SecretsTeamFire")]
	BattleFormationArchiveType_SecretsTeamFire = 11,
	[OriginalName("BattleFormationArchiveType_SecretsTeamIce")]
	BattleFormationArchiveType_SecretsTeamIce = 12,
	[OriginalName("BattleFormationArchiveType_SecretsTeamElectricity")]
	BattleFormationArchiveType_SecretsTeamElectricity = 13,
	[OriginalName("BattleFormationArchiveType_SecretsTeamLight")]
	BattleFormationArchiveType_SecretsTeamLight = 14,
	[OriginalName("BattleFormationArchiveType_SecretsTeamShadow")]
	BattleFormationArchiveType_SecretsTeamShadow = 15,
	[OriginalName("BattleFormationArchiveType_SecretsTeamExpInstance")]
	BattleFormationArchiveType_SecretsTeamExpInstance = 16,
	[OriginalName("BattleFormationArchiveType_ArenaBattle")]
	BattleFormationArchiveType_ArenaBattle = 17,
	[OriginalName("BattleFormationArchiveType_OldRegionTeam")]
	BattleFormationArchiveType_OldRegionTeam = 19,
	[OriginalName("BattleFormationArchiveType_BuddhaDaily")]
	BattleFormationArchiveType_BuddhaDaily = 20,
	[OriginalName("BattleFormationArchiveType_BuddhaChallenge")]
	BattleFormationArchiveType_BuddhaChallenge = 21,
	[OriginalName("BattleFormationArchiveType_PeakArena")]
	BattleFormationArchiveType_PeakArena = 22,
	[OriginalName("BattleFormationArchiveType_ClimbTower")]
	BattleFormationArchiveType_ClimbTower = 23,
	[OriginalName("BattleFormationArchiveType_YunShan")]
	BattleFormationArchiveType_YunShan = 24,
	[OriginalName("BattleFormationArchiveType_SelfBuildSect")]
	BattleFormationArchiveType_SelfBuildSect = 25,
	[OriginalName("BattleFormationArchiveType_SecretsSpiritLightFire")]
	BattleFormationArchiveType_SecretsSpiritLightFire = 101,
	[OriginalName("BattleFormationArchiveType_SecretsSpiritLightIce")]
	BattleFormationArchiveType_SecretsSpiritLightIce = 102,
	[OriginalName("BattleFormationArchiveType_SecretsSpiritLightElectricity")]
	BattleFormationArchiveType_SecretsSpiritLightElectricity = 103,
	[OriginalName("BattleFormationArchiveType_SecretsSpiritLightLight")]
	BattleFormationArchiveType_SecretsSpiritLightLight = 104,
	[OriginalName("BattleFormationArchiveType_SecretsSpiritLightDark")]
	BattleFormationArchiveType_SecretsSpiritLightDark = 105,
	[OriginalName("BattleFormationArchiveType_SecretsSpiritLightDusk")]
	BattleFormationArchiveType_SecretsSpiritLightDusk = 106,
	[OriginalName("BattleFormationArchiveType_SecretsCreateLifeFire")]
	BattleFormationArchiveType_SecretsCreateLifeFire = 201,
	[OriginalName("BattleFormationArchiveType_SecretsCreateLifeIce")]
	BattleFormationArchiveType_SecretsCreateLifeIce = 202,
	[OriginalName("BattleFormationArchiveType_SecretsCreateLifeElectricity")]
	BattleFormationArchiveType_SecretsCreateLifeElectricity = 203,
	[OriginalName("BattleFormationArchiveType_SecretsCreateLifeDark")]
	BattleFormationArchiveType_SecretsCreateLifeDark = 204,
	[OriginalName("BattleFormationArchiveType_SecretsExpInstance")]
	BattleFormationArchiveType_SecretsExpInstance = 301,
	[OriginalName("BattleFormationArchiveType_SecretsTeamSpiritLightFire")]
	BattleFormationArchiveType_SecretsTeamSpiritLightFire = 401,
	[OriginalName("BattleFormationArchiveType_SecretsTeamSpiritLightIce")]
	BattleFormationArchiveType_SecretsTeamSpiritLightIce = 402,
	[OriginalName("BattleFormationArchiveType_SecretsTeamSpiritLightElectricity")]
	BattleFormationArchiveType_SecretsTeamSpiritLightElectricity = 403,
	[OriginalName("BattleFormationArchiveType_SecretsTeamSpiritLightLight")]
	BattleFormationArchiveType_SecretsTeamSpiritLightLight = 404,
	[OriginalName("BattleFormationArchiveType_SecretsTeamSpiritLightDark")]
	BattleFormationArchiveType_SecretsTeamSpiritLightDark = 405,
	[OriginalName("BattleFormationArchiveType_SecretsTeamSpiritLightDusk")]
	BattleFormationArchiveType_SecretsTeamSpiritLightDusk = 406,
	[OriginalName("BattleFormationArchiveType_SecretsTeamCreateLifeFire")]
	BattleFormationArchiveType_SecretsTeamCreateLifeFire = 501,
	[OriginalName("BattleFormationArchiveType_SecretsTeamCreateLifeIce")]
	BattleFormationArchiveType_SecretsTeamCreateLifeIce = 502,
	[OriginalName("BattleFormationArchiveType_SecretsTeamCreateLifeElectricity")]
	BattleFormationArchiveType_SecretsTeamCreateLifeElectricity = 503,
	[OriginalName("BattleFormationArchiveType_SecretsTeamCreateLifeDark")]
	BattleFormationArchiveType_SecretsTeamCreateLifeDark = 504,
	[OriginalName("BattleFormationArchiveType_GuildBattleAttack")]
	BattleFormationArchiveType_GuildBattleAttack = 601,
	[OriginalName("BattleFormationArchiveType_JiuruTowerMain")]
	BattleFormationArchiveType_JiuruTowerMain = 701,
	[OriginalName("BattleFormationArchiveType_JiuruTowerFire")]
	BattleFormationArchiveType_JiuruTowerFire = 702,
	[OriginalName("BattleFormationArchiveType_JiuruTowerIce")]
	BattleFormationArchiveType_JiuruTowerIce = 703,
	[OriginalName("BattleFormationArchiveType_JiuruTowerElectricity")]
	BattleFormationArchiveType_JiuruTowerElectricity = 704,
	[OriginalName("BattleFormationArchiveType_JiuruTowerLight")]
	BattleFormationArchiveType_JiuruTowerLight = 705,
	[OriginalName("BattleFormationArchiveType_JiuruTowerDark")]
	BattleFormationArchiveType_JiuruTowerDark = 706,
	[OriginalName("BattleFormationArchiveType_JiuruTowerShadow")]
	BattleFormationArchiveType_JiuruTowerShadow = 707,
	[OriginalName("BattleFormationArchiveType_AbysslChallengeNewHard")]
	BattleFormationArchiveType_AbysslChallengeNewHard = 708,
	[OriginalName("BattleFormationArchiveType_GDTribulation")]
	BattleFormationArchiveType_GDTribulation = 709,
	[OriginalName("BattleFormationArchiveType_CTriditionalStyle")]
	BattleFormationArchiveType_CTriditionalStyle = 710,
	[OriginalName("BattleFormationArchiveType_PeakArenaLobby")]
	BattleFormationArchiveType_PeakArenaLobby = 711,
	[OriginalName("BattleFormationArchiveType_PeakArenaOldWorld")]
	BattleFormationArchiveType_PeakArenaOldWorld = 712,
	[OriginalName("BattleFormationArchiveType_SixXuanXu")]
	BattleFormationArchiveType_SixXuanXu = 713
}
