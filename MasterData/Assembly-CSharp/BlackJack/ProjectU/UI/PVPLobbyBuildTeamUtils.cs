using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class PVPLobbyBuildTeamUtils
{
	public static ConfigDataPVPLobbyBattleModeInfo BanPickModeCnf()
	{
		PVPLobbyBattleModeType pVPLobbyBattleModeType = PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic;
		return ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)pVPLobbyBattleModeType);
	}

	public static ConfigDataPVPLobbyBattleModeInfo PlusModeCnf()
	{
		PVPLobbyBattleModeType pVPLobbyBattleModeType = PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus;
		return ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)pVPLobbyBattleModeType);
	}

	public static ConfigDataPVPLobbyBattleTeamInfo GetTeamCnf(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleTeamInfo(_1);
	}

	public static bool IsForbiddenChar(int _1)
	{
		GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024OxD();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null)
		{
			return false;
		}
		return gSPVPLobbyInfo.CurRoomInfo._0024hkb(_1);
	}

	public static List<int> ForbiddenChars()
	{
		GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024OxD();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null)
		{
			return null;
		}
		return gSPVPLobbyInfo.CurRoomInfo._0024Hkb();
	}

	public static EquipSeparatorType ESType()
	{
		return ConfigDataPVPLobbySetupInfo.Default.ESType;
	}
}
