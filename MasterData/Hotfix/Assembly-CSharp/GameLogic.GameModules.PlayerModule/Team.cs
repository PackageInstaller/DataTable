using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class Team : IDisposable
{
	private int _id;

	private string _name;

	private List<Buddy> _substitutes = new List<Buddy>();

	private List<Buddy> _members = new List<Buddy>();

	private STeamCondition _cond;

	public int ID => _id;

	public bool IsLimited => _cond.limited;

	public Buddy Captain => Standings[0];

	public int ActiveIndex { get; private set; } = int.MaxValue;

	public Buddy Active
	{
		get
		{
			if (_members == null || ActiveIndex >= _members.Count)
			{
				return null;
			}
			return _members.get_Item(ActiveIndex);
		}
	}

	public int Count => _members?.Count ?? 0;

	public Buddy this[int index]
	{
		get
		{
			if (_members == null || index >= _members.Count)
			{
				return null;
			}
			return _members.get_Item(index);
		}
	}

	public Buddy[] Standings { get; } = new Buddy[3];

	public Buddy[] Substitutes => _substitutes.ToArray();

	public int Power
	{
		get
		{
			int num = 0;
			for (int i = 0; i < Standings.Length; i++)
			{
				if (Standings[i] != null)
				{
					num += Standings[i].Attributes.ToPower(Standings[i].BindChar.Data.ID);
				}
			}
			return num;
		}
	}

	public void Dispose()
	{
		if (_members != null)
		{
			for (int i = 0; i < _members.Count; i++)
			{
				if (_members.get_Item(i) != null && _members.get_Item(i).OwnerPlayer == null)
				{
					_members.get_Item(i).Dispose();
				}
			}
			_members = null;
		}
		for (int j = 0; j < 3; j++)
		{
			Standings[j] = null;
		}
		_substitutes.Clear();
		ActiveIndex = int.MaxValue;
	}

	public void Init(int teamId, string name, Buddy[] standings, STeamCondition cond, Buddy[] substitutes = null)
	{
		_id = teamId;
		_name = name;
		_cond = cond;
		int num = Mathf.Min(TeamSystem.TEAM_COUNT_MAX, standings.Length);
		for (int i = 0; i < num; i++)
		{
			Standings[i] = standings[i];
		}
		if (substitutes != null)
		{
			_substitutes.Clear();
			for (int j = 0; j < substitutes.Length; j++)
			{
				if (!standings.ArrayContains(substitutes[j]))
				{
					_substitutes.Add(substitutes[j]);
				}
			}
		}
		RefreshMembers();
	}

	public void Refresh(Buddy[] newStandings)
	{
		for (int i = 0; i < Standings.Length; i++)
		{
			if (i < newStandings.Length)
			{
				Standings[i] = newStandings[i];
			}
			else
			{
				Standings[i] = null;
			}
		}
	}

	public Skill GetTeamSkill()
	{
		Skill result = null;
		if (Captain != null)
		{
			result = Captain.BindChar.SkillSystem.Captain;
		}
		return result;
	}

	public int GetSeat(int buddyID)
	{
		int result = 0;
		for (int i = 0; i < Standings.Length; i++)
		{
			if (Standings[i] != null && Standings[i].ID == buddyID)
			{
				result = i + 1;
				break;
			}
		}
		return result;
	}

	public TeammateState GetTeammateState(int index)
	{
		if (index < 0 || index >= TeamSystem.TEAM_COUNT_MAX)
		{
			return TeammateState.Lock;
		}
		if (_cond.limited)
		{
			if (index >= TeamSystem.TEAM_COUNT_MAX - _cond.banNum)
			{
				return TeammateState.Lock;
			}
			if (Standings[index] != null)
			{
				if (_cond.listVirtualBuddy != null && _cond.listVirtualBuddy.Contains(Standings[index].ID))
				{
					return TeammateState.Special;
				}
				if (_cond.listLockBuddy != null && _cond.listLockBuddy.Contains(Standings[index].ID))
				{
					return TeammateState.Static;
				}
			}
		}
		return TeammateState.Common;
	}

	public void AddBuddy(int pos, Buddy buddy)
	{
		Standings[pos] = buddy;
		RefreshMembers();
	}

	public void RemoveBuddy(int buddyID)
	{
		for (int i = 0; i < Standings.Length; i++)
		{
			if (Standings[i] != null && Standings[i].ID == buddyID)
			{
				Standings[i] = null;
				break;
			}
		}
		RefreshMembers();
	}

	public void SubstituteBuddy(int standingPos, int subsBuddyID)
	{
		Buddy buddy = null;
		for (int i = 0; i < _substitutes.Count; i++)
		{
			if (_substitutes.get_Item(i).ID == subsBuddyID)
			{
				buddy = _substitutes.get_Item(i);
				break;
			}
		}
		if (standingPos < 3 && standingPos >= 0)
		{
			Buddy buddy2 = Standings[standingPos];
			Standings[standingPos] = buddy;
			if (buddy != null)
			{
				_substitutes.Remove(buddy);
			}
			if (buddy2 != null)
			{
				_substitutes.Add(buddy2);
			}
		}
		RefreshMembers();
	}

	public void SoulSkillActivate(int charId, Vector3 in_pos)
	{
		QteActivate(charId, in_pos);
	}

	public void QteActivate(int charId, Vector3 in_pos)
	{
		if (_members == null)
		{
			return;
		}
		for (int i = 0; i < _members.Count; i++)
		{
			Buddy buddy = _members.get_Item(i);
			if (buddy != null)
			{
				Character bindChar = buddy.BindChar;
				if (bindChar != null && bindChar.Data != null && bindChar.Data.ID == charId)
				{
					bindChar.Activate(needCreateAvatarModels: true, ModelType.Default);
					bindChar.SetLocation(in_pos, Quaternion.identity);
					break;
				}
			}
		}
	}

	public void Activate(int index, ModelType type, bool respawn)
	{
		if (_members == null || index >= _members.Count)
		{
			return;
		}
		Buddy active = Active;
		ActiveIndex = index;
		Buddy active2 = Active;
		Vector3? vector = null;
		Quaternion? quaternion = null;
		if (active != null)
		{
			Character bindChar = active.BindChar;
			if (bindChar != null)
			{
				vector = bindChar.Position;
				quaternion = bindChar.Rotation;
				bindChar.Deactivate(dontDestroyAvatarModels: true);
			}
		}
		if (active2 != null)
		{
			Character bindChar2 = active2.BindChar;
			if (bindChar2 != null)
			{
				bindChar2.Activate(needCreateAvatarModels: true, type);
				if (vector.HasValue)
				{
					bindChar2.SetLocation(vector.Value, quaternion.Value);
				}
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Player__TeamActivate>()?.Invoke(this, active2, respawn);
	}

	public void Deactivate(bool dontDestroyAvatarModels)
	{
		if (_members == null)
		{
			return;
		}
		for (int i = 0; i < _members.Count; i++)
		{
			if (_members.get_Item(i) != null && _members.get_Item(i).BindChar != null)
			{
				_members.get_Item(i).BindChar.Deactivate(dontDestroyAvatarModels);
			}
		}
		ActiveIndex = int.MaxValue;
	}

	public string GetTeamName()
	{
		return _name;
	}

	public void SetTeamName(string in_name)
	{
		_name = in_name;
	}

	private void RefreshMembers()
	{
		_members.Clear();
		for (int i = 0; i < Standings.Length; i++)
		{
			if (Standings[i] != null)
			{
				_members.Add(Standings[i]);
			}
		}
		for (int j = 0; j < _substitutes.Count; j++)
		{
			if (_substitutes.get_Item(j) != null)
			{
				_members.Add(_substitutes.get_Item(j));
			}
		}
	}
}
