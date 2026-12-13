using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class PeakArenaDefine
{
	public static int TeamHeroNum = 15;

	public const int PickHeroNum = 5;

	public static int SpareHeroNum = 6;

	public static int MercenaryMaxNum = 4;

	public static int TeamPlusHeroNum = 22;

	public static int TeamOldWorldHeroNum = 15;

	public const int UnknownCharacterShowInfoID = 9999970;

	public const string GuideSpareTeamSaveKey = "Player_{0}_PeakArena_IsShowGuideToSpareTeam";

	public const string BlueBan = "BlueBan";

	public const string BluePick = "BluePick";

	public const string RedBan = "RedBan";

	public const string RedPick = "RedPick";

	public const string StringTable_MercenaryIsForbidden = "";

	public const string Voice_IPickHero = "HO_1218_Voice_Line_Victory_2";

	public const string Voice_IBanHero = "HO_1218_Voice_Line_Speech_1";

	public const string Voice_OpponentPickHero = "HO_1206_Voice_Line_Victory_2";

	public const string Voice_OpponentBanHero = "HO_1144_Voice_Line_Victory_1";

	public const string Voice_BluePickHero = "HO_1011_Voice_Line_Victory_1";

	public const string Voice_BlueBanHero = "HO_1011_Voice_Line_Victory_2";

	public const string Voice_RedPickHero = "HO_1118_Voice_Line_Victory_2";

	public const string Voice_RedBanHero = "HO_1118_Voice_Line_Failure_1";

	public const string RecordOpcode_BlueDecideFirstHand = "BF";

	public const string RecordOpcode_RedDecideFirstHand = "RF";

	public const string RecordOpcode_DecideFirstHand = "DF";

	public const string RecordOpcode_BlueAdjustHero = "BA";

	public const string RecordOpcode_RedAdjustHero = "RA";

	public const string RecordOpcode_AdjustHero = "AH";

	public const string RecordOpcode_BlueBan = "BB";

	public const string RecordOpcode_BluePick = "BP";

	public const string RecordOpcode_RedBan = "RB";

	public const string RecordOpcode_RedPick = "RP";

	public static void LoadSeasonConfigParam()
	{
		int num = GameStaticVar.gamePlayer._0024xuD();
		if (num > 0)
		{
			ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(num);
			if (configDataPeakArenaSeasonInfo != null)
			{
				TeamOldWorldHeroNum = (TeamHeroNum = configDataPeakArenaSeasonInfo.MaxTeamMember);
				SpareHeroNum = configDataPeakArenaSeasonInfo.MaxBackupTeamMember;
				MercenaryMaxNum = configDataPeakArenaSeasonInfo.MaxMercenary;
				TeamPlusHeroNum = configDataPeakArenaSeasonInfo.PlusMaxTeamMember;
				return;
			}
		}
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo2 = PeakArenaUtils.PrevSeasonCfg();
		if (configDataPeakArenaSeasonInfo2 != null)
		{
			TeamOldWorldHeroNum = (TeamHeroNum = configDataPeakArenaSeasonInfo2.MaxTeamMember);
			SpareHeroNum = configDataPeakArenaSeasonInfo2.MaxBackupTeamMember;
			MercenaryMaxNum = configDataPeakArenaSeasonInfo2.MaxMercenary;
			TeamPlusHeroNum = configDataPeakArenaSeasonInfo2.PlusMaxTeamMember;
		}
		else
		{
			TeamOldWorldHeroNum = (TeamHeroNum = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_PeakArenaMaxTeamMember));
			SpareHeroNum = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_PeakArenaMaxBackupTeamMember);
			MercenaryMaxNum = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_PeakArenaMaxMercenary);
			TeamPlusHeroNum = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_PeakArenaPlusMaxTeamMember);
		}
	}
}
