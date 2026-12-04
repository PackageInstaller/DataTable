using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Entitas.Utils;
using ProtoObject;

namespace Model;

public struct CGameBattleTeamData
{
	public ulong teamId;

	public CUserMatchBattleInfo[] allUsers;

	public int modeId;

	public int lobbyModeId;

	public E_Battle_Team_State teamState;

	public long startMatchTime;

	public bool isInTeam;

	public bool isOwner;

	public bool isRecruit;

	public int modeParam;

	public bool bRecruit;

	public bool bTeamUp;

	public CGameBattleTeamData(GameBattleTeam battleTeam)
	{
		int num = 0;
		teamId = battleTeam.TeamId;
		lobbyModeId = battleTeam.LobbyModeId;
		allUsers = new CUserMatchBattleInfo[battleTeam.AllUsers.Count];
		isOwner = false;
		isRecruit = battleTeam.Recruit;
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		foreach (UserMatchBattleInfo allUser in battleTeam.AllUsers)
		{
			if (allUser.UserBaseSimpleShow != null)
			{
				allUsers[num] = new CUserMatchBattleInfo(allUser, num);
				if (allUser.UserBaseSimpleShow.UserId == model.RoleId && allUser.Owner)
				{
					isOwner = true;
				}
			}
			else
			{
				allUsers[num] = new CUserMatchBattleInfo(null, num);
			}
			num++;
		}
		modeId = battleTeam.ModeId;
		teamState = (E_Battle_Team_State)battleTeam.TeamState;
		startMatchTime = battleTeam.StartMatchTime;
		isInTeam = true;
		modeParam = battleTeam.ModeParam;
		bRecruit = battleTeam.Recruit;
		bTeamUp = battleTeam.TeamUp;
	}

	public CGameBattleTeamData GetSortCopy()
	{
		CGameBattleTeamData result = (CGameBattleTeamData)this.PublicMemberClone();
		if (result.allUsers != null)
		{
			result.allUsers = (CUserMatchBattleInfo[])result.allUsers.Clone();
		}
		else
		{
			result.allUsers = new CUserMatchBattleInfo[0];
		}
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		if (result.allUsers != null)
		{
			int i = 0;
			for (int num = result.allUsers.Length; i < num; i++)
			{
				CUserMatchBattleInfo cUserMatchBattleInfo = result.allUsers[i];
				if (i != 0 && cUserMatchBattleInfo.user_base.userId == model.UserData.userId)
				{
					CUserMatchBattleInfo cUserMatchBattleInfo2 = result.allUsers[0];
					result.allUsers[0] = cUserMatchBattleInfo;
					result.allUsers[i] = cUserMatchBattleInfo2;
				}
			}
		}
		return result;
	}

	public void ChangeState(E_Battle_Team_State m_state)
	{
		teamState = m_state;
	}

	public void ChangeModeLobbyId(int m_modeLobbyId)
	{
		lobbyModeId = m_modeLobbyId;
	}

	public void ChangeModeParam(int m_modeParam)
	{
		modeParam = m_modeParam;
	}

	public void ChangeRecruit(bool recruit)
	{
		if (isRecruit != recruit)
		{
			isRecruit = recruit;
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips((ulong)(int)(isRecruit ? 110018u : 110019u));
		}
	}

	public void ChangeStartTime(long timeStamp)
	{
		startMatchTime = timeStamp;
	}

	public void ChangeUserList(IReadOnlyList<UserMatchBattleInfo> userList)
	{
		int num = 0;
		allUsers = new CUserMatchBattleInfo[userList.Count];
		isOwner = false;
		foreach (UserMatchBattleInfo user in userList)
		{
			if (user.UserBaseSimpleShow != null)
			{
				allUsers[num] = new CUserMatchBattleInfo(user, num);
				if (user.UserBaseSimpleShow.UserId == ModelFacade4All.GetModel<ModelPlayer>().RoleId && user.Owner)
				{
					isOwner = true;
				}
			}
			else
			{
				allUsers[num] = new CUserMatchBattleInfo(null, num);
			}
			num++;
		}
	}
}
