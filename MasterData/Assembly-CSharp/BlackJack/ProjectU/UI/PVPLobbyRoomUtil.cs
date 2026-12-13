using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class PVPLobbyRoomUtil
{
	public static ConfigDataPVPLobbySetupInfo SetUpCnf => ConfigDataPVPLobbySetupInfo.Default;

	public static bool HaveRoom(bool _1 = false)
	{
		if (!PVPLobbyUtils.IsFuncOpen(_1))
		{
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024MCe();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyRoomNotExist);
			}
			return false;
		}
		return true;
	}

	public static void SendQuitRoomReq()
	{
		GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024MCe();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null)
		{
			return;
		}
		new PVPLobbyRoomQuitReqNetTask(gSPVPLobbyInfo.CurRoomInfo.RoomId).Send((PVPLobbyRoomQuitReqNetTask pVPLobbyRoomQuitReqNetTask) =>
		{
			if (pVPLobbyRoomQuitReqNetTask.IsNetworkError)
			{
				CommonUtility.ShowErrorCodeStringInfo(pVPLobbyRoomQuitReqNetTask.Result);
			}
		});
	}

	public static PVPLobbyRoomBaseInfo GetRoomInfo()
	{
		if (!HaveRoom())
		{
			return null;
		}
		return GameStaticVar.gamePlayer._0024MCe().CurRoomInfo;
	}

	public static int GetRoomId()
	{
		if (!HaveRoom())
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024MCe().CurRoomInfo.RoomId;
	}

	public static PVPLobbyRoomPlayerBaseInfo GetHostPlayerInfo()
	{
		if (!HaveRoom())
		{
			return null;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024MCe();
		foreach (KeyValuePair<string, PVPLobbyRoomPlayerBaseInfo> playerInfo in gSPVPLobbyInfo.CurRoomInfo.PlayerInfos)
		{
			if (playerInfo.Key == gSPVPLobbyInfo.CurRoomInfo.HostUserId)
			{
				return playerInfo.Value;
			}
		}
		return null;
	}

	public static PVPLobbyRoomPlayerBaseInfo GetGuestPlayerInfo()
	{
		if (!HaveRoom())
		{
			return null;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = GameStaticVar.gamePlayer._0024MCe();
		foreach (KeyValuePair<string, PVPLobbyRoomPlayerBaseInfo> playerInfo in gSPVPLobbyInfo.CurRoomInfo.PlayerInfos)
		{
			if (playerInfo.Key != gSPVPLobbyInfo.CurRoomInfo.HostUserId)
			{
				return playerInfo.Value;
			}
		}
		return null;
	}

	public static bool HaveForbidCharInTeam()
	{
		if (!HaveRoom())
		{
			return false;
		}
		ConfigDataPVPLobbyBattleModeInfo configDataPVPLobbyBattleModeInfo = GetRoomInfo().InitInfo._0024ikb() switch
		{
			PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus => PVPLobbyBuildTeamUtils.PlusModeCnf(), 
			PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic => PVPLobbyBuildTeamUtils.BanPickModeCnf(), 
			_ => null, 
		};
		if (configDataPVPLobbyBattleModeInfo == null)
		{
			return false;
		}
		ConfigDataPVPLobbyBattleTeamInfo configDataPVPLobbyBattleTeamInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleTeamInfo(configDataPVPLobbyBattleModeInfo.BattleTeamId);
		if (configDataPVPLobbyBattleTeamInfo == null)
		{
			return false;
		}
		foreach (int item in GameStaticVar.gamePlayer._0024MCe()._0024Pkb(configDataPVPLobbyBattleTeamInfo.ID))
		{
			if (PVPLobbyBuildTeamUtils.IsForbiddenChar(item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckTeamOk()
	{
		if (!HaveRoom())
		{
			return false;
		}
		object obj;
		switch (GetRoomInfo().InitInfo._0024ikb())
		{
		case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPNormal:
			return true;
		default:
			obj = null;
			break;
		case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus:
			obj = PVPLobbyBuildTeamUtils.PlusModeCnf();
			break;
		case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic:
			obj = PVPLobbyBuildTeamUtils.BanPickModeCnf();
			break;
		}
		ConfigDataPVPLobbyBattleModeInfo configDataPVPLobbyBattleModeInfo = (ConfigDataPVPLobbyBattleModeInfo)obj;
		if (configDataPVPLobbyBattleModeInfo == null)
		{
			return false;
		}
		ConfigDataPVPLobbyBattleTeamInfo configDataPVPLobbyBattleTeamInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleTeamInfo(configDataPVPLobbyBattleModeInfo.BattleTeamId);
		if (configDataPVPLobbyBattleTeamInfo == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024MCe()._0024Pkb(configDataPVPLobbyBattleTeamInfo.ID).Count > 0;
	}

	public static bool IsHost()
	{
		PVPLobbyRoomPlayerBaseInfo hostPlayerInfo = GetHostPlayerInfo();
		if (hostPlayerInfo != null)
		{
			return hostPlayerInfo._0024pkb() == GameStaticVar.gamePlayer._0024ojD();
		}
		return false;
	}
}
