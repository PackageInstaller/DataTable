using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;

namespace GameLogic.GameModules.CombatModule;

public class DCombatGroupManager : IDisposable, DCombatDefine.IFrameUpdator
{
	private Dictionary<string, CharacterGroup> _groupPool = new Dictionary<string, CharacterGroup>();

	public Dictionary<string, CharacterGroup> GroupPool => _groupPool;

	protected DCombatGroupManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Character__GroupCreate>(Callback_CreateGroup);
		Singleton<SignalManager>.Get().Subscribe<Signal_Character__GroupFirstSpawned>(Callback_InitGroup);
		Singleton<SignalManager>.Get().Subscribe<Signal_Character__GroupEmpty>(Callback_DestroyGroup);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterFail>(Callback_CombatCombaterFail);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterDying>(Callback_CombatCombaterDying);
	}

	public void Dispose()
	{
		foreach (KeyValuePair<string, CharacterGroup> item in _groupPool)
		{
			item.Value.Dispose();
		}
		_groupPool.Clear();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Character__GroupCreate>(Callback_CreateGroup);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Character__GroupFirstSpawned>(Callback_InitGroup);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Character__GroupEmpty>(Callback_DestroyGroup);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterFail>(Callback_CombatCombaterFail);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterDying>(Callback_CombatCombaterDying);
	}

	public int GetTimeScale()
	{
		return 2;
	}

	public void Update(DCombatDefine.FrameWatch time)
	{
		if (time.phase % 2 != 0)
		{
			return;
		}
		foreach (KeyValuePair<string, CharacterGroup> item in _groupPool)
		{
			item.Value.Tick(time.deltaTime);
		}
	}

	public void Play()
	{
	}

	public void Stop()
	{
	}

	public void SpawnNow()
	{
		foreach (KeyValuePair<string, CharacterGroup> item in _groupPool)
		{
			if (item.Value.WillSpawn != null)
			{
				for (int i = 0; i < item.Value.WillSpawn.Count; i++)
				{
					item.Value.WillSpawn.get_Item(i).DelayTime = 0f;
				}
			}
		}
	}

	public int GetNum(string code, uint token)
	{
		if (_groupPool.ContainsKey(code))
		{
			return _groupPool.get_Item(code).GetNum(token);
		}
		return 0;
	}

	public bool IsEmpty(string code, uint token)
	{
		if (_groupPool.ContainsKey(code))
		{
			return _groupPool.get_Item(code).IsEmpty(token);
		}
		return true;
	}

	public CharacterGroup GetCharacterGroup(string code)
	{
		if (_groupPool.ContainsKey(code))
		{
			return _groupPool.get_Item(code);
		}
		return null;
	}

	private void Callback_CreateGroup(string code, CharacterGroup newCg)
	{
		if (_groupPool.TryGetValue(code, out var value))
		{
			value.Merge(newCg);
		}
		else
		{
			_groupPool.set_Item(code, newCg);
		}
	}

	private void Callback_InitGroup(string code)
	{
		Singleton<DCombatManager>.Get().GetManualCombater()?.BindChar.PlaySfxVoice("Prefab/SkillSound/meet_monster_vo");
	}

	private void Callback_DestroyGroup(string code, Character lastCharacter)
	{
		if (_groupPool.TryGetValue(code, out var value))
		{
			value.Dispose();
			_groupPool.Remove(code);
		}
	}

	private void Callback_CombatCombaterFail(DCombater combater)
	{
		string groupCode = combater.BindChar.GroupCode;
		if (!string.IsNullOrEmpty(groupCode) && _groupPool.TryGetValue(groupCode, out var value))
		{
			value.RemoveCharacter(combater.BindChar);
		}
	}

	private void Callback_CombatCombaterDying(DCombater combater, DCombater sourceCombater)
	{
		string groupCode = combater.BindChar.GroupCode;
		if (!string.IsNullOrEmpty(groupCode) && _groupPool.TryGetValue(groupCode, out var value) && value.IsSpawnedOut() && value.CheckSpawned((Character character) =>
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(character);
			return validCombater == null || !validCombater.Valid || !validCombater.Alive;
		}))
		{
			Singleton<SignalManager>.Get().Find<Signal_Dungeon__GroupPurge>()?.Invoke(groupCode);
		}
	}
}
