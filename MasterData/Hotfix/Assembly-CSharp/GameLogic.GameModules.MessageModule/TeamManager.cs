using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.MessageModule;

public class TeamManager : IDisposable
{
	private TeamManager()
	{
	}

	public void Dispose()
	{
	}

	public void Proto_GetTeam(Player player, Action<Player> success, Action fail)
	{
		if (player != null)
		{
			Player onwer = player;
			if (onwer.UserID == Singleton<PlayerManager>.Get().Master.UserID)
			{
				string url = Proto_Team_getAll.GetUrl();
				Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Team_getAll proto, string errorOrText) =>
				{
					if (proto != null && proto.RESULT == 1)
					{
						player.TeamSubSystem.Init(proto.DATA.curTeamId, proto.DATA._list);
						success?.Invoke(onwer);
					}
					else
					{
						Debug.LogError("Response error: " + errorOrText);
						fail?.Invoke();
					}
				});
			}
			else
			{
				success(onwer);
			}
		}
		else
		{
			fail?.Invoke();
		}
	}

	public void Proto_TeamSelect(int teamId, Action success, Action fail)
	{
		string url = Proto_Team_Select.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Team_Select proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.TeamSubSystem.SetCurrent(teamId);
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, teamId);
	}

	public void Proto_SetTeam(int teamId, string teamName, int dungeonId, Buddy[] standings, Action success, Action fail, bool login = false)
	{
		int[] arrbuddyId = new int[TeamSystem.TEAM_COUNT_MAX];
		if (standings != null)
		{
			for (int i = 0; i < arrbuddyId.Length; i++)
			{
				if (i < standings.Length && standings[i] != null)
				{
					arrbuddyId[i] = standings[i].ID;
				}
				else
				{
					arrbuddyId[i] = 0;
				}
			}
		}
		else
		{
			int num = 1;
			if (Singleton<PlayerManager>.Get().Master.BuddySubSystem.Main != null)
			{
				num = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Main.ID;
			}
			arrbuddyId = new int[3] { num, 0, 0 };
		}
		string url = Proto_Team_Adjust.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Team_Adjust proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (!login)
				{
					MasterPlayer master = Singleton<PlayerManager>.Get().Master;
					STeamCondition dungeonCondition = Singleton<TeamManager>.Get().GetDungeonCondition(dungeonId);
					Team teamPool = master.TeamSubSystem.CreateTeam(teamId, teamName, arrbuddyId, dungeonCondition);
					master.TeamSubSystem.SetTeamPool(teamPool);
				}
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, teamId, teamName, dungeonId, arrbuddyId);
	}

	public STeamCondition GetDungeonCondition(int dungeonId)
	{
		STeamCondition result = STeamCondition.Default;
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonId);
		if (data == null)
		{
			return result;
		}
		bool limited = false;
		int num = 0;
		List<int> list = null;
		List<int> list2 = null;
		List<int> list3 = null;
		List<int> list4 = null;
		num = Mathf.Min(data.lockNumber, TeamSystem.TEAM_COUNT_MAX);
		if (num > 0)
		{
			limited = true;
		}
		string[] array = data.lockUserCharId.Split('|');
		if (array != null && array.Length != 0)
		{
			list = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result2) && result2 > 0)
				{
					list.Add(result2);
					limited = true;
				}
			}
		}
		string[] array2 = data.lockVirtualCharId.Split('|');
		if (array2 != null && array2.Length != 0)
		{
			list2 = new List<int>();
			for (int j = 0; j < array2.Length; j++)
			{
				if (int.TryParse(array2[j], out var result3) && result3 > 0)
				{
					list2.Add(result3);
					limited = true;
				}
			}
		}
		string[] array3 = data.forbidCharId.Split('|');
		if (array3 != null && array3.Length != 0)
		{
			list3 = new List<int>();
			for (int k = 0; k < array3.Length; k++)
			{
				if (int.TryParse(array3[k], out var result4) && result4 > 0)
				{
					list3.Add(result4);
					limited = true;
				}
			}
		}
		string[] array4 = data.optionalVirtualCharId.Split('|');
		if (array4 != null && array4.Length != 0)
		{
			list4 = new List<int>();
			for (int l = 0; l < array4.Length; l++)
			{
				if (int.TryParse(array4[l], out var result5) && result5 > 0)
				{
					list4.Add(result5);
					limited = true;
				}
			}
		}
		result.limited = limited;
		result.banNum = num;
		result.listVirtualBuddy = list2;
		result.listBanBuddy = list3;
		result.listLockBuddy = list;
		result.listOptionBuddy = list4;
		return result;
	}

	public STeamCondition GetDungeonCondition(GameData_Rogue rogueData)
	{
		return STeamCondition.Default;
	}

	public STeamCondition GetDungeonCondition(GameData_AbyssStage abyssStage)
	{
		STeamCondition result = STeamCondition.Default;
		result.limited = true;
		return result;
	}

	public STeamCondition GetDungeonCondition(GameData_RotationDungeon rotationDungeon)
	{
		STeamCondition result = STeamCondition.Default;
		bool limited = false;
		List<int> list = null;
		if (rotationDungeon != null)
		{
			int dungeonId = rotationDungeon.GetDungeonId(0);
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonId);
			if (data != null)
			{
				string[] array = data.optionalVirtualCharId.Split('|');
				if (array != null && array.Length != 0)
				{
					list = new List<int>();
					for (int i = 0; i < array.Length; i++)
					{
						if (int.TryParse(array[i], out var result2) && result2 > 0)
						{
							list.Add(result2);
							limited = true;
						}
					}
				}
			}
		}
		result.limited = limited;
		result.listOptionBuddy = list;
		return result;
	}
}
