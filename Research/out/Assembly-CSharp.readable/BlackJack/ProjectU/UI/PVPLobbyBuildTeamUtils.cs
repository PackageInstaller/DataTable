using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class PVPLobbyBuildTeamUtils
{
	public static ConfigDataPVPLobbyBattleModeInfo BanPickModeCnf()
	{
		PVPLobbyBattleModeType p = PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic;
		return ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)p);
	}

	public static ConfigDataPVPLobbyBattleModeInfo PlusModeCnf()
	{
		PVPLobbyBattleModeType p = PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus;
		return ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)p);
	}

	public static ConfigDataPVPLobbyBattleTeamInfo GetTeamCnf(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleTeamInfo(p1);
	}

	public static bool IsForbiddenChar(int p1)
	{
		GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024vDe();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null)
		{
			return false;
		}
		return gSPVPLobbyInfo.CurRoomInfo._0024QKb(p1);
	}

	public static List<int> ForbiddenChars()
	{
		GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024vDe();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null)
		{
			return null;
		}
		return gSPVPLobbyInfo.CurRoomInfo._0024rKb();
	}

	public static EquipSeparatorType ESType()
	{
		return ConfigDataPVPLobbySetupInfo.Default.ESType;
	}
}
