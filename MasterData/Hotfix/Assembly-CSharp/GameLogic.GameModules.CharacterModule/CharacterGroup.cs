using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.CharacterModule;

public class CharacterGroup : IDisposable
{
	private string _code;

	private Camp _camp;

	private CharacterTag _extraTag;

	private List<GroupMember> _willSpawn = new List<GroupMember>();

	private List<GroupMember> _spawned = new List<GroupMember>();

	public List<GroupMember> WillSpawn => _willSpawn;

	public List<GroupMember> Spawned => _spawned;

	public static CharacterGroup Create(string code, Camp camp, GroupMember[] mps, CharacterTag ct, CharacterAttribute ca, bool immediate = false)
	{
		CharacterGroup characterGroup = new CharacterGroup
		{
			_code = code,
			_camp = camp,
			_extraTag = ct
		};
		for (int i = 0; i < mps.Length; i++)
		{
			mps[i].ExtraAttributes = ca;
		}
		characterGroup._willSpawn.AddRange(mps);
		if (immediate)
		{
			characterGroup.Tick(0f);
		}
		Singleton<SignalManager>.Get().Find<Signal_Character__GroupCreate>()?.Invoke(code, characterGroup);
		return characterGroup;
	}

	private CharacterGroup()
	{
	}

	public void Dispose()
	{
		_willSpawn.Clear();
		_spawned.Clear();
	}

	public void Tick(float deltaTime)
	{
		if (_willSpawn == null)
		{
			_willSpawn = new List<GroupMember>();
		}
		else
		{
			if (_willSpawn.Count <= 0)
			{
				return;
			}
			List<GroupMember> list = new List<GroupMember>();
			for (int i = 0; i < _willSpawn.Count; i++)
			{
				_willSpawn.get_Item(i).DelayTime -= deltaTime;
				if (_willSpawn.get_Item(i).DelayTime > 0f)
				{
					list.Add(_willSpawn.get_Item(i));
					continue;
				}
				_willSpawn.get_Item(i).Spawn(_camp, _extraTag, _code);
				_spawned.Add(_willSpawn.get_Item(i));
				if (_spawned.Count == 1)
				{
					Singleton<SignalManager>.Get().Find<Signal_Character__GroupFirstSpawned>()?.Invoke(_code);
				}
			}
			_willSpawn = list;
		}
	}

	public void Merge(CharacterGroup group)
	{
		if (_code == group._code)
		{
			_willSpawn.AddRange(group._willSpawn);
			_spawned.AddRange(group._spawned);
			group._willSpawn.Clear();
			group._spawned.Clear();
			group.Dispose();
		}
	}

	public bool IsSpawnedOut()
	{
		return _willSpawn.Count == 0;
	}

	public bool CheckSpawned(Func<Character, bool> predicate)
	{
		bool flag = true;
		for (int i = 0; i < _spawned.Count; i++)
		{
			flag &= predicate(_spawned.get_Item(i).MemberChar);
		}
		return flag;
	}

	public int GetNum()
	{
		int num = 0;
		num += _willSpawn.Count;
		for (int i = 0; i < _spawned.Count; i++)
		{
			if (_spawned.get_Item(i).MemberChar != null)
			{
				num++;
			}
		}
		return num;
	}

	public Character GetCharacter(int in_charId)
	{
		for (int i = 0; i < _spawned.Count; i++)
		{
			if (_spawned.get_Item(i) != null && _spawned.get_Item(i).MemberChar != null && _spawned.get_Item(i).MemberChar.Data != null && _spawned.get_Item(i).MemberChar.Data.ID == in_charId)
			{
				return _spawned.get_Item(i).MemberChar;
			}
		}
		return null;
	}

	public int GetNumOfAlias(string in_alias, Character in_except)
	{
		int num = 0;
		for (int i = 0; i < _willSpawn.Count; i++)
		{
			if (_willSpawn.get_Item(i).MemberChar != null && _willSpawn.get_Item(i).MemberChar.Data != null && _willSpawn.get_Item(i).MemberChar.Data.alias.LineSpliteContain_and(in_alias))
			{
				num++;
			}
		}
		for (int j = 0; j < _spawned.Count; j++)
		{
			if (_spawned.get_Item(j).MemberChar != null && _spawned.get_Item(j).MemberChar != in_except && _spawned.get_Item(j).MemberChar.Data != null && _spawned.get_Item(j).MemberChar.Data.alias.LineSpliteContain_and(in_alias))
			{
				num++;
			}
		}
		return num;
	}

	public int GetNum(uint token)
	{
		int num = 0;
		if (token == 0)
		{
			return GetNum();
		}
		for (int i = 0; i < _willSpawn.Count; i++)
		{
			if (_willSpawn.get_Item(i).Token == token)
			{
				num++;
			}
		}
		for (int j = 0; j < _spawned.Count; j++)
		{
			if (_spawned.get_Item(j).Token == token && _spawned.get_Item(j).MemberChar != null)
			{
				num++;
			}
		}
		return num;
	}

	public bool IsEmpty()
	{
		bool flag = _willSpawn.Count == 0;
		if (flag)
		{
			for (int i = 0; i < _spawned.Count; i++)
			{
				flag &= _spawned.get_Item(i).MemberChar == null;
			}
		}
		return flag;
	}

	public bool IsEmpty(uint token)
	{
		if (token == 0)
		{
			return IsEmpty();
		}
		bool flag = true;
		for (int i = 0; i < _willSpawn.Count; i++)
		{
			flag &= _willSpawn.get_Item(i).Token != token;
		}
		if (flag)
		{
			for (int j = 0; j < _spawned.Count; j++)
			{
				flag &= _spawned.get_Item(j).Token != token || _spawned.get_Item(j).MemberChar == null;
			}
		}
		return flag;
	}

	public void RemoveCharacter(Character character)
	{
		for (int i = 0; i < _spawned.Count; i++)
		{
			if (_spawned.get_Item(i).MemberChar == character)
			{
				_spawned.get_Item(i).MemberChar = null;
				break;
			}
		}
		if (IsEmpty())
		{
			Singleton<SignalManager>.Get().Find<Signal_Character__GroupEmpty>()?.Invoke(_code, character);
		}
	}
}
