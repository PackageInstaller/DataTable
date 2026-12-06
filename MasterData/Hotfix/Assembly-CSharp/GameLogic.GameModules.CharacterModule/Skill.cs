using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.GameModules.CharacterModule;

public class Skill
{
	private Skill _ref;

	private GameData_Skill _data;

	private SkillAction[] _actions;

	private SkillAction _entryAction;

	private int _rawLevel;

	private int _awakenLevelUp;

	private bool _unlock;

	public int BindEquipAwakeLevel { get; set; }

	public int PassiveExecuteCount { get; set; } = 1;

	public GameData_Skill RawData => _data;

	public GameData_Skill Data => _data;

	public int RawLevelWithAwake => (_rawLevel + _awakenLevelUp).Between(0, 15);

	public int RawLevel => _rawLevel;

	public int AwakenLevelUp => _awakenLevelUp;

	public bool Unlock => _unlock;

	public SkillAction EntryAction => _entryAction;

	public SkillAction[] Actions => _actions;

	public float LongPressSkillFirstStageTime { get; }

	public Skill(GameData_Skill data)
	{
		LongPressSkillFirstStageTime = -1f;
		_data = data;
		List<SkillAction> list = new List<SkillAction>();
		for (int i = 0; i < _data.action.Length; i++)
		{
			int num = _data.action[i];
			if (num == 0)
			{
				continue;
			}
			GameData_SkillAction data2 = Singleton<DataHub>.Get().GetData<GameData_SkillAction>(num);
			if (data2 != null)
			{
				SkillAction skillAction = new SkillAction
				{
					Data = data2,
					Owner = this
				};
				list.Add(skillAction);
				if (_entryAction == null)
				{
					_entryAction = skillAction;
				}
			}
		}
		_actions = list.ToArray();
		_unlock = _data.unlock != 0;
		_rawLevel = 0;
		if (_data.pressType != 2 || _entryAction == null || _entryAction.Data == null)
		{
			return;
		}
		ActionData actionData = Singleton<DCombatActionManager>.Get().CreateActionData(_entryAction.Data.actionName);
		if (!(actionData != null))
		{
			return;
		}
		int num2 = 0;
		for (int j = 0; j < actionData.ActionLine.ListKey.Count; j++)
		{
			ActionKey actionKey = actionData.ActionLine.ListKey.get_Item(j);
			for (int k = 0; k < actionKey.ListEvent.Count; k++)
			{
				if (actionKey.ListEvent.get_Item(k).EventType == ActionEventType.InputRec && num2++ == 1)
				{
					LongPressSkillFirstStageTime = (float)actionKey.BeginInMilliSec / 1000f;
					break;
				}
			}
		}
		Singleton<DCombatActionManager>.Get().DestroyActionData(actionData);
	}

	public void SetEntryAction(int in_indexId)
	{
		if (_actions != null && in_indexId >= 0 && _actions.Length > in_indexId)
		{
			_entryAction = _actions[in_indexId];
		}
	}

	public SkillAttribute GetRawAttributes()
	{
		return GetRawAttributes(RawLevelWithAwake);
	}

	public SkillAttribute GetRawAttributes(int in_level)
	{
		SkillAttribute skillAttribute = new SkillAttribute();
		GameData_Skill data = Data;
		if (data != null)
		{
			skillAttribute.Refresh(data);
			SkillAttribute skillLevelAttributes = Singleton<CharacterManager>.Get().GetSkillLevelAttributes(Data.ID, in_level);
			skillAttribute.Sum(skillLevelAttributes);
		}
		return skillAttribute;
	}

	public SkillAttribute GetAttributes()
	{
		SkillAttribute skillAttribute = new SkillAttribute();
		SkillAttribute rawAttributes = GetRawAttributes(skillAttribute.Get(SkillAttribKey.LevelAdd));
		skillAttribute.Sum(rawAttributes);
		return skillAttribute;
	}

	public SkillAction GetAction(int actionId)
	{
		for (int i = 0; i < _actions.Length; i++)
		{
			if (_actions[i].Data.ID == actionId)
			{
				return _actions[i];
			}
		}
		return null;
	}

	public long[] GetSkillActionIds()
	{
		if (Actions == null)
		{
			return new long[0];
		}
		long[] array = new long[Actions.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (Actions[i] != null && Actions[i].Data != null)
			{
				array[i] = Actions[i].Data.ID;
			}
		}
		return array;
	}

	public void Refresh(ProtoData_characterInfoCharSkillData protoData)
	{
		_rawLevel = protoData.level;
	}

	public void SetRawLevel(int newLevel)
	{
		if (newLevel > _rawLevel)
		{
			_rawLevel = newLevel;
		}
	}

	public void SetAwakenLevelUp(int up)
	{
		_awakenLevelUp = up;
	}

	public void SetUnlock()
	{
		_unlock = true;
	}
}
