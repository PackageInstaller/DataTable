using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;

namespace GameLogic.GameModules.CharacterModule;

public class CharacterManager : IDisposable
{
	private Transform _charRoot;

	private Character _target;

	private List<Character> _charPool = new List<Character>();

	private Dictionary<int, CharacterAttribute> _charLevelAttributePool = new Dictionary<int, CharacterAttribute>();

	private Dictionary<int, CharacterAttribute> _buddyAwakenAttributePool = new Dictionary<int, CharacterAttribute>();

	private Dictionary<int, SkillAttribute> _skillLevelAttributePool = new Dictionary<int, SkillAttribute>();

	private Dictionary<int, CharacterAttribute> _buddyLevelBreakAttributePool = new Dictionary<int, CharacterAttribute>();

	private Dictionary<int, int> _fateAttributeBonus = new Dictionary<int, int>();

	private WorldMode _worldMode = WorldMode.Invalid;

	public Character Target => _target;

	public List<Character> Characters => _charPool;

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Character__Create>(Callback_CharacterCreate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Character__Destroy>(Callback_CharacterDestroy);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__ModeChangeResponse>(Callback_WorldModeChangeResponse);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_SceneTaskLoadBegin>(Callback_SceneTaskLoadBegin);
		UnityEngine.Object.Destroy(_charRoot.gameObject);
	}

	public Character CreateCharacter(int id)
	{
		return CreateCharacter(id, null, 0u, CharacterTag.Zero, null, null, null, string.Empty);
	}

	public Character CreateCharacter(int id, CharacterTag extraTrait)
	{
		return CreateCharacter(id, null, 0u, extraTrait, null, null, null, string.Empty);
	}

	public Character CreateCharacter(int id, uint token, CharacterTag extraTrait, CharacterAttribute ca, Vector3 pos, Quaternion rot, string groupCode, string ddgnExtrInfoStr)
	{
		return CreateCharacter(id, null, token, extraTrait, ca, pos, rot, groupCode, ddgnExtrInfoStr);
	}

	public Character CreateCharacter(int id, Buddy buddy, CharacterTag extraTrait)
	{
		return CreateCharacter(id, buddy, 0u, extraTrait, null, null, null, string.Empty);
	}

	public CharacterAttribute GetCharLevelAttributes(int id, int level)
	{
		int indexByCharIdAndLevel = GetIndexByCharIdAndLevel(id, level);
		CharacterAttribute characterAttribute = new CharacterAttribute();
		if (!_charLevelAttributePool.TryGetValue(indexByCharIdAndLevel, out var value))
		{
			return characterAttribute;
		}
		return characterAttribute.Sum(value);
	}

	public CharacterAttribute GetBuddyAwakenAttributes(int id, int awaken)
	{
		int indexByBuddyIdAndAwaken = GetIndexByBuddyIdAndAwaken(id, awaken);
		CharacterAttribute characterAttribute = new CharacterAttribute();
		if (!_buddyAwakenAttributePool.TryGetValue(indexByBuddyIdAndAwaken, out var value))
		{
			return characterAttribute;
		}
		return characterAttribute.Sum(value);
	}

	public CharacterAttribute GetBuddyLevelBreakAttributes(int id, int levelBreak)
	{
		int indexByBuddyIdAndBreak = GetIndexByBuddyIdAndBreak(id, levelBreak);
		CharacterAttribute characterAttribute = new CharacterAttribute();
		if (!_buddyLevelBreakAttributePool.TryGetValue(indexByBuddyIdAndBreak, out var value))
		{
			return characterAttribute;
		}
		return characterAttribute.Sum(value);
	}

	public SkillAttribute GetSkillLevelAttributes(int id, int level)
	{
		int indexBySkillIdAndLevel = GetIndexBySkillIdAndLevel(id, level);
		SkillAttribute skillAttribute = new SkillAttribute();
		if (!_skillLevelAttributePool.TryGetValue(indexBySkillIdAndLevel, out var value))
		{
			return skillAttribute;
		}
		return skillAttribute.Sum(value);
	}

	public List<Character> GetCharactersByID(int in_roleID)
	{
		List<Character> list = new List<Character>();
		for (int i = 0; i < _charPool.Count; i++)
		{
			if (_charPool.get_Item(i).Data.ID == in_roleID)
			{
				list.Add(_charPool.get_Item(i));
			}
		}
		return list;
	}

	public void CharacterFacePlayer(int in_roleID)
	{
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater == null || validCombater.BindChar == null)
		{
			return;
		}
		List<Character> charactersByID = GetCharactersByID(in_roleID);
		for (int i = 0; i < charactersByID.Count; i++)
		{
			Character character = charactersByID.get_Item(i);
			if (!(character == null) && character.gameObject.activeInHierarchy && !(character.ActiveModel == null))
			{
				character.Face(validCombater.BindChar.Position, SmoothType.Fatest);
			}
		}
	}

	public Character GetCharacter(uint in_remoteSerial)
	{
		Character result = null;
		for (int i = 0; i < _charPool.Count; i++)
		{
			if (_charPool.get_Item(i).RemoteSerial == in_remoteSerial)
			{
				result = _charPool.get_Item(i);
				break;
			}
		}
		return result;
	}

	public void SetTargetCharacter(Character character)
	{
		_target = character;
		ListenerFollowTarget();
		Singleton<SignalManager>.Get().Find<Signal_World__TargetChange>()?.Invoke(_target);
	}

	public void SetCharacterAwakenLevel(int charId, int level)
	{
		if (charId > 0 && level > 0)
		{
			List<Character> charactersByID = GetCharactersByID(charId);
			if (charactersByID != null && charactersByID.Count != 0)
			{
				(charactersByID.get_Item(0)?.OwnerBuddy)?.UpdateAwakenLevel(level);
			}
		}
	}

	public void SetCharacterTalentState(int charId, int talentId, bool active)
	{
		if (charId > 0 && talentId > 0)
		{
			List<Character> charactersByID = GetCharactersByID(charId);
			if (charactersByID != null && charactersByID.Count != 0)
			{
				(charactersByID.get_Item(0)?.OwnerBuddy?.Talent)?.SetTalentActive(talentId, active);
			}
		}
	}

	private CharacterManager()
	{
		_charRoot = new GameObject("Characters").transform;
		_charRoot.gameObject.layer = 11;
		if (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().showCombatLog)
		{
			_charRoot.gameObject.AddComponent<DCombatBuffGroupSetter>();
		}
		UnityEngine.Object.DontDestroyOnLoad(_charRoot);
		InitAuxAttributePool();
		Singleton<SignalManager>.Get().Subscribe<Signal_Character__Create>(Callback_CharacterCreate);
		Singleton<SignalManager>.Get().Subscribe<Signal_Character__Destroy>(Callback_CharacterDestroy);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__ModeChangeResponse>(Callback_WorldModeChangeResponse);
		Singleton<SignalManager>.Get().Subscribe<Signal_SceneTaskLoadBegin>(Callback_SceneTaskLoadBegin);
	}

	private Character CreateCharacter(int id, Buddy buddy, uint token, CharacterTag extraTrait, CharacterAttribute ca, Vector3? pos, Quaternion? rot, string groupCode, string ddgnExtrInfoStr = "")
	{
		Character character = null;
		if (id != 0)
		{
			GameObject gameObject = new GameObject();
			gameObject.AddComponent<Character>();
			gameObject.name = $"{id}_{gameObject.GetInstanceID()}";
			gameObject.layer = _charRoot.gameObject.layer;
			Misc.SetParent(gameObject.transform, _charRoot);
			character = gameObject.GetComponent<Character>();
			character.SetLocation(pos ?? Vector3.zero, rot ?? Quaternion.identity);
			character.Init(id, buddy, token, extraTrait, ca, groupCode, ddgnExtrInfoStr);
		}
		return character;
	}

	private int GetIndexByCharIdAndLevel(int id, int level)
	{
		return id * 1000 + level;
	}

	private int GetIndexByBuddyIdAndAwaken(int id, int awaken)
	{
		return id * 1000 + awaken;
	}

	private int GetIndexByBuddyIdAndBreak(int id, int breakRank)
	{
		return id * 1000 + breakRank;
	}

	private int GetIndexBySkillIdAndLevel(int id, int level)
	{
		return id * 1000 + level;
	}

	private void InitAuxAttributePool()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterLevel> dataList);
		if (dataList != null)
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				int indexByCharIdAndLevel = GetIndexByCharIdAndLevel(dataList.get_Item(i).characterID, dataList.get_Item(i).level);
				CharacterAttribute characterAttribute = new CharacterAttribute();
				characterAttribute.Refresh(dataList.get_Item(i));
				_charLevelAttributePool.set_Item(indexByCharIdAndLevel, characterAttribute);
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterAwaken> dataList2);
		if (dataList2 != null)
		{
			for (int j = 0; j < dataList2.Count; j++)
			{
				int indexByBuddyIdAndAwaken = GetIndexByBuddyIdAndAwaken(dataList2.get_Item(j).characterID, dataList2.get_Item(j).level);
				CharacterAttribute characterAttribute2 = new CharacterAttribute();
				characterAttribute2.Refresh(dataList2.get_Item(j));
				_buddyAwakenAttributePool.set_Item(indexByBuddyIdAndAwaken, characterAttribute2);
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_SkillLevel> dataList3);
		if (dataList3 != null)
		{
			for (int k = 0; k < dataList3.Count; k++)
			{
				int indexBySkillIdAndLevel = GetIndexBySkillIdAndLevel(dataList3.get_Item(k).skillId, dataList3.get_Item(k).skillLevel);
				SkillAttribute skillAttribute = new SkillAttribute();
				skillAttribute.Refresh(dataList3.get_Item(k));
				_skillLevelAttributePool.set_Item(indexBySkillIdAndLevel, skillAttribute);
			}
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterLevelBreak> dataList4);
		if (dataList4 != null)
		{
			for (int l = 0; l < dataList4.Count; l++)
			{
				int indexByBuddyIdAndBreak = GetIndexByBuddyIdAndBreak(dataList4.get_Item(l).characterId, dataList4.get_Item(l).rank);
				CharacterAttribute characterAttribute3 = new CharacterAttribute();
				characterAttribute3.Refresh(dataList4.get_Item(l));
				_buddyLevelBreakAttributePool.set_Item(indexByBuddyIdAndBreak, characterAttribute3);
			}
		}
	}

	private void ListenerFollowTarget()
	{
		Transform listener = MonoSingleton<WwiseAudioMgr>.Get().listener;
		if (!(listener != null))
		{
			return;
		}
		Transform transform = ((!(_target != null)) ? null : _target.ActiveModel?.CachedTrans);
		if (transform != null)
		{
			Transform rotTarget = null;
			if (MonoSingleton<GameMain>.Valid() && MonoSingleton<GameMain>.Get().MainCamera != null)
			{
				rotTarget = MonoSingleton<GameMain>.Get().MainCamera.transform;
			}
			FollowTransform.Follow(listener, transform, 0f, 0f, rotTarget);
		}
		else
		{
			listener.localPosition = new Vector3(0f, 500f, 0f);
		}
	}

	private void Callback_CharacterCreate(Character character)
	{
		if (_worldMode != WorldMode.Invalid)
		{
			character.SetActiveModel((int)_worldMode);
		}
		_charPool.Add(character);
	}

	private void Callback_CharacterDestroy(Character character)
	{
		_charPool.Remove(character);
	}

	private void Callback_WorldModeChangeResponse(WorldMode mode, WorldChangeMode changeMode)
	{
		_worldMode = mode;
		if ((changeMode & WorldChangeMode.Role) != 0)
		{
			for (int i = 0; i < _charPool.Count; i++)
			{
				_charPool.get_Item(i).SetActiveModel((int)mode);
				CommonModel activeModel = _charPool.get_Item(i).ActiveModel;
				if (activeModel != null)
				{
					string replacedReadyAction = _charPool.get_Item(i).ActiveModelData.replacedReadyAction;
					if ((changeMode & WorldChangeMode.ReplaceReady) != 0 && !string.IsNullOrEmpty(replacedReadyAction))
					{
						activeModel.ChangeDefaultActionName(replacedReadyAction);
					}
					else
					{
						activeModel.ResetDefaultActionName();
					}
					activeModel.PlayDefault(queued: false, 0f);
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_Input__RefreshAxis>()?.Invoke();
		}
		ListenerFollowTarget();
	}

	private void Callback_SceneTaskLoadBegin(int id)
	{
		SetTargetCharacter(null);
	}
}
