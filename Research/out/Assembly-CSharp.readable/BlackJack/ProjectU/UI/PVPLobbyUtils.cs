using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class PVPLobbyUtils
{
	public static Dictionary<GameInitParamType, int> DefaultRoomSettings;

	public static List<PVPLobbyBattleModeType> AllRoomModeTypes;

	public static int m_roomNameLength;

	public static int m_roomPwdLength;

	public static float m_roomRefreshTime;

	public static float m_roomAutoRefreshTime;

	static PVPLobbyUtils()
	{
		AllRoomModeTypes = new List<PVPLobbyBattleModeType>
		{
			PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPNormal,
			PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic,
			PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus
		};
		ConfigDataPVPLobbySetupInfo configDataPVPLobbySetupInfo = ConfigDataPVPLobbySetupInfo.Default;
		m_roomNameLength = configDataPVPLobbySetupInfo.RoomNameMax;
		m_roomPwdLength = configDataPVPLobbySetupInfo.RoomPwdMax;
		m_roomRefreshTime = configDataPVPLobbySetupInfo.LobbyRefreshTime;
		m_roomAutoRefreshTime = configDataPVPLobbySetupInfo.LobbyRoomAutoRefreshTime;
		DefaultRoomSettings = new Dictionary<GameInitParamType, int>();
		foreach (Settings defaultSetting in configDataPVPLobbySetupInfo.DefaultSettings)
		{
			switch (defaultSetting.SettingType)
			{
			case PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_RoundNumMax:
				DefaultRoomSettings.set_Item(GameInitParamType.PVPLobby_RoundNumMax, defaultSetting.SettingValue);
				break;
			case PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_RoundTime:
				DefaultRoomSettings.set_Item(GameInitParamType.PVPLobby_RoundTime, defaultSetting.SettingValue);
				break;
			case PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_BackupTime:
				DefaultRoomSettings.set_Item(GameInitParamType.PVPLobby_BackupTime, defaultSetting.SettingValue);
				break;
			case PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_FormationCharNum:
				DefaultRoomSettings.set_Item(GameInitParamType.PVPLobby_FormationCharNum, defaultSetting.SettingValue);
				break;
			case PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_BattleMode:
				DefaultRoomSettings.set_Item(GameInitParamType.PVPLobby_BattleMode, defaultSetting.SettingValue);
				break;
			}
		}
	}

	public static bool IsFuncOpen(bool p1 = true)
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_PVPLobby, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_PVPLobby);
			}
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024uDe())
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(15601, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		return true;
	}

	public static void ModifyPlayerInfo(PVPLobbyBattleReport p1)
	{
		if (p1 == null)
		{
			return;
		}
		PVPLobbyPlayerSimpleInfo attackerInfo = p1.ReportInfo.AttackerInfo;
		PVPLobbyPlayerSimpleInfo defenderInfo = p1.ReportInfo.DefenderInfo;
		long headIcon = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallCharacterId) << 16;
		bool flag = p1.BattleRecord._0024hfb(attackerInfo.UserId);
		Dictionary<int, ConfigDataBattleReportWallPlayerName> allConfigDataBattleReportWallPlayerName = ConfigDataLoader.Instance.GetAllConfigDataBattleReportWallPlayerName();
		string text = ((allConfigDataBattleReportWallPlayerName != null && allConfigDataBattleReportWallPlayerName.Count > 0) ? ConfigDataUtils._0024Shb(allConfigDataBattleReportWallPlayerName.get_Item(0).NameStrKey) : string.Empty);
		string text2 = ((allConfigDataBattleReportWallPlayerName != null && allConfigDataBattleReportWallPlayerName.Count > 4) ? ConfigDataUtils._0024Shb(allConfigDataBattleReportWallPlayerName.get_Item(4).NameStrKey) : text);
		attackerInfo.Name = (flag ? text : text2);
		attackerInfo.HeadIcon = headIcon;
		defenderInfo.Name = (flag ? text2 : text);
		defenderInfo.HeadIcon = headIcon;
		foreach (PlayerTeamBattleFormationInfo playerFormation in p1.BattleRecord.m_playerFormationList)
		{
			if (playerFormation.m_playerInfo.UserId == attackerInfo.UserId)
			{
				playerFormation.m_playerInfo.Name = attackerInfo.Name;
				playerFormation.m_playerInfo.HeadIcon = attackerInfo.HeadIcon;
				playerFormation.m_playerInfo.BattleShowIcon = attackerInfo.BattleShowIcon;
			}
			else if (playerFormation.m_playerInfo.UserId == defenderInfo.UserId)
			{
				playerFormation.m_playerInfo.Name = defenderInfo.Name;
				playerFormation.m_playerInfo.HeadIcon = defenderInfo.HeadIcon;
				playerFormation.m_playerInfo.BattleShowIcon = defenderInfo.BattleShowIcon;
			}
		}
	}
}
