using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.WorldModule;

public class StandalonePKManager : IDisposable
{
	private class TeamParam
	{
		public int[] chosenBuddies = new int[3];

		public Dictionary<int, int[]> skillsDict = new Dictionary<int, int[]>();
	}

	private TeamParam[] _params = new TeamParam[2];

	public void Dispose()
	{
	}

	public void SetBuddyPos(int in_teamIndex, int in_teamPos, int buddyID)
	{
		_params[in_teamIndex].chosenBuddies[in_teamPos] = buddyID;
	}

	public void SetSelectSkills(int in_teamIndex, int buddyID, int[] sels)
	{
		_params[in_teamIndex].skillsDict.set_Item(buddyID, sels);
	}

	public int[] GetSelectSkills(int in_teamIndex, int buddyID)
	{
		if (!_params[in_teamIndex].skillsDict.TryGetValue(buddyID, out var value))
		{
			return null;
		}
		return value;
	}

	public Team GetTeam(int in_teamIndex)
	{
		_ = _params[in_teamIndex];
		Team team = Singleton<TeamSystem>.Get().GetTeam(in_teamIndex);
		_ = new Buddy[3];
		Singleton<PlayerManager>.Get().Master.TeamSubSystem.SetTeamPool(team);
		return team;
	}

	public void Init()
	{
		for (int i = 0; i < _params.Length; i++)
		{
			_params[i] = new TeamParam();
		}
	}
}
