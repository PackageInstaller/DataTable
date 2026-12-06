using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class TeamSystem : IDisposable
{
	public static readonly int TEAMPOOL_COUNT_MAX = 5;

	public static readonly int TEAM_COUNT_MAX = 3;

	private Team[] _teamPool;

	private Dictionary<int, Team> _dictLimitTeam;

	private int _current = 1;

	private Player OwnerPlayer { get; }

	public int TeamCount => _teamPool.Length;

	public TeamSystem(Player player)
	{
		OwnerPlayer = player;
		if (_teamPool == null || _teamPool.Length == 0 || _teamPool[0] == null)
		{
			_teamPool = new Team[TEAMPOOL_COUNT_MAX];
			if (_dictLimitTeam != null)
			{
				_dictLimitTeam.Clear();
			}
			else
			{
				_dictLimitTeam = new Dictionary<int, Team>();
			}
		}
	}

	public void Dispose()
	{
		ClearAll();
		_teamPool = null;
		_dictLimitTeam = null;
	}

	public void Init(int current, ProtoData_TeamBuddy[] teamData)
	{
		ClearAll();
		if (teamData != null)
		{
			if (current < 1 || current > TEAMPOOL_COUNT_MAX)
			{
				current = 1;
			}
			_current = current;
			foreach (ProtoData_TeamBuddy protoData_TeamBuddy in teamData)
			{
				if (protoData_TeamBuddy.dungeon_id > 0)
				{
					STeamCondition dungeonCondition = Singleton<TeamManager>.Get().GetDungeonCondition(protoData_TeamBuddy.dungeon_id);
					if (dungeonCondition.limited)
					{
						Team teamPool = CreateTeam(protoData_TeamBuddy.dungeon_id, protoData_TeamBuddy.name, protoData_TeamBuddy._arr, dungeonCondition);
						SetTeamPool(teamPool);
					}
				}
				else
				{
					STeamCondition cond = STeamCondition.Default;
					Team teamPool2 = CreateTeam(protoData_TeamBuddy.id, protoData_TeamBuddy.name, protoData_TeamBuddy._arr, cond);
					SetTeamPool(teamPool2);
				}
			}
		}
		else
		{
			_current = 1;
		}
		for (int j = 0; j < _teamPool.Length; j++)
		{
			if (_teamPool[j] == null)
			{
				int teamId = j + 1;
				string text = Localization.Get("CS_AutoExportText62") + teamId;
				STeamCondition cond2 = STeamCondition.Default;
				int num = 1;
				if (OwnerPlayer.BuddySubSystem.Main != null)
				{
					num = OwnerPlayer.BuddySubSystem.Main.ID;
				}
				Team team = CreateTeam(teamId, text, new int[3] { num, 0, 0 }, cond2);
				Singleton<TeamManager>.Get().Proto_SetTeam(teamId, text, 0, team.Standings, null, null);
			}
		}
	}

	public Team CreateTeam(int teamId, string name, int[] standings, STeamCondition cond)
	{
		Buddy[] array = new Buddy[TEAM_COUNT_MAX];
		if (cond.listVirtualBuddy != null && cond.listVirtualBuddy.Count > 0)
		{
			for (int i = 0; i < array.Length && i < cond.listVirtualBuddy.Count; i++)
			{
				Buddy virtualBuddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(cond.listVirtualBuddy.get_Item(i));
				if (virtualBuddy != null)
				{
					array[i] = virtualBuddy;
				}
			}
		}
		Buddy[] collection = OwnerPlayer.BuddySubSystem.Collection;
		if (cond.listLockBuddy != null && cond.listLockBuddy.Count > 0 && collection != null && collection.Length != 0)
		{
			int j = 0;
			for (int k = 0; k < cond.listLockBuddy.Count; k++)
			{
				foreach (Buddy buddy in collection)
				{
					if (buddy == null || buddy.ID != cond.listLockBuddy.get_Item(k))
					{
						continue;
					}
					for (; j < array.Length; j++)
					{
						if (array[j] == null)
						{
							array[j] = buddy;
							j++;
							break;
						}
					}
					break;
				}
			}
		}
		if (standings != null)
		{
			foreach (int num in standings)
			{
				if (cond.listBanBuddy != null && cond.listBanBuddy.Contains(num))
				{
					continue;
				}
				bool flag = false;
				for (int n = 0; n < array.Length; n++)
				{
					if (array[n] != null && num == array[n].ID)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					continue;
				}
				for (int num2 = 0; num2 < array.Length; num2++)
				{
					if (array[num2] == null)
					{
						if (cond.listOptionBuddy != null && cond.listOptionBuddy.Contains(num))
						{
							array[num2] = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(num);
						}
						else
						{
							array[num2] = OwnerPlayer.BuddySubSystem.GetBuddy(num);
						}
						break;
					}
				}
			}
		}
		int num3 = 0;
		for (int num4 = 0; num4 < array.Length; num4++)
		{
			if (array[num4] != null)
			{
				num3++;
			}
			if (num3 > TEAM_COUNT_MAX - cond.banNum)
			{
				array[num4] = null;
			}
		}
		bool flag2 = true;
		for (int num5 = 0; num5 < array.Length; num5++)
		{
			if (array[num5] != null)
			{
				flag2 = false;
				break;
			}
		}
		if (flag2 && (cond.listOptionBuddy == null || cond.listOptionBuddy.Count == 0))
		{
			if (collection != null)
			{
				for (int num6 = 0; num6 < collection.Length; num6++)
				{
					if (collection[num6] != null && cond.listBanBuddy != null && !cond.listBanBuddy.Contains(collection[num6].ID))
					{
						array[0] = collection[num6];
						break;
					}
				}
			}
			else
			{
				int id = 1;
				if (OwnerPlayer.BuddySubSystem.Main != null)
				{
					id = OwnerPlayer.BuddySubSystem.Main.ID;
				}
				array[0] = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(id);
			}
		}
		Team team = new Team();
		team.Init(teamId, name, array, cond);
		return team;
	}

	public Team Current(int dungeonId = 0, bool setTeam = true)
	{
		Team team = null;
		if (dungeonId > 0)
		{
			if (_dictLimitTeam.ContainsKey(dungeonId))
			{
				team = _dictLimitTeam.get_Item(dungeonId);
				STeamCondition dungeonCondition = Singleton<TeamManager>.Get().GetDungeonCondition(dungeonId);
				if (dungeonCondition.limited)
				{
					int[] array = new int[team.Standings.Length];
					for (int i = 0; i < array.Length; i++)
					{
						if (team.Standings[i] != null)
						{
							array[i] = team.Standings[i].ID;
						}
					}
					team = CreateTeam(dungeonId, "队伍1", array, dungeonCondition);
				}
			}
			else
			{
				STeamCondition dungeonCondition2 = Singleton<TeamManager>.Get().GetDungeonCondition(dungeonId);
				if (dungeonCondition2.limited & setTeam)
				{
					int num = 1;
					if (dungeonCondition2.listVirtualBuddy.Count > 0)
					{
						num = dungeonCondition2.listVirtualBuddy.get_Item(0);
						team = CreateTeam(dungeonId, "队伍1", new int[3] { num, 0, 0 }, dungeonCondition2);
					}
					else
					{
						if (OwnerPlayer.BuddySubSystem.Main != null)
						{
							num = OwnerPlayer.BuddySubSystem.Main.ID;
						}
						team = ((dungeonCondition2.listOptionBuddy != null && dungeonCondition2.listOptionBuddy.Count != 0) ? CreateTeam(dungeonId, "队伍1", null, dungeonCondition2) : CreateTeam(dungeonId, "队伍1", new int[3] { num, 0, 0 }, dungeonCondition2));
					}
					Singleton<TeamManager>.Get().Proto_SetTeam(team.ID, team.GetTeamName(), dungeonId, team.Standings, null, null);
				}
				else
				{
					team = _teamPool[_current - 1];
				}
			}
		}
		else
		{
			team = _teamPool[_current - 1];
		}
		return team;
	}

	public Team GetTeam(int index)
	{
		if (index >= _teamPool.Length)
		{
			return null;
		}
		return _teamPool[index];
	}

	public void SetCurrent(int index)
	{
		if (index > 0 && index <= _teamPool.Length)
		{
			_current = index;
		}
	}

	public int GetCurrent()
	{
		return _current;
	}

	public void SetTeamPool(Team team)
	{
		if (team == null || team.ID <= 0)
		{
			return;
		}
		if (team.ID <= TEAMPOOL_COUNT_MAX)
		{
			_teamPool[team.ID - 1] = team;
		}
		else if (_dictLimitTeam.ContainsKey(team.ID))
		{
			if (_dictLimitTeam.get_Item(team.ID) != team)
			{
				_dictLimitTeam.get_Item(team.ID).Dispose();
				_dictLimitTeam.set_Item(team.ID, team);
			}
		}
		else
		{
			_dictLimitTeam.Add(team.ID, team);
		}
	}

	private void ClearAll()
	{
		for (int i = 0; i < _teamPool.Length; i++)
		{
			_teamPool[i]?.Dispose();
		}
		_teamPool = new Team[TEAMPOOL_COUNT_MAX];
		foreach (KeyValuePair<int, Team> item in _dictLimitTeam)
		{
			item.Value?.Dispose();
		}
		_dictLimitTeam.Clear();
	}
}
