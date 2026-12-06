using System.Collections.Generic;
using System.Linq;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.GameModules.CharacterModule;

public class SkillSystem
{
	private Dictionary<ControlButton, List<SkillInput>> _skillInputDict = new Dictionary<ControlButton, List<SkillInput>>();

	private Dictionary<int, Skill> _skillDict = new Dictionary<int, Skill>();

	private Skill[] _selected;

	private Character _owner;

	private List<GameData_CharacterInput> _all;

	private Skill _captainSkill;

	public Dictionary<ControlButton, List<SkillInput>> SkillInputDict => _skillInputDict;

	public Skill[] Selected => _selected;

	public Skill Captain => _captainSkill;

	public Dictionary<int, Skill> SkillDict => _skillDict;

	public void Init(Character owner)
	{
		_owner = owner;
		_all = DataMisc.GetAllCharacterInputsByID(_owner.Data.skillGroupId);
		_skillInputDict.Clear();
		_skillDict.Clear();
		for (int i = 0; i < _all.Count; i++)
		{
			GameData_CharacterInput gameData_CharacterInput = _all.get_Item(i);
			if (gameData_CharacterInput == null)
			{
				continue;
			}
			SkillInput skillInput = new SkillInput(gameData_CharacterInput);
			if (gameData_CharacterInput.key < 16)
			{
				if (!_skillInputDict.ContainsKey((ControlButton)gameData_CharacterInput.key))
				{
					_skillInputDict.Add((ControlButton)gameData_CharacterInput.key, new List<SkillInput>());
				}
				_skillInputDict.get_Item((ControlButton)gameData_CharacterInput.key).Add(skillInput);
			}
			if (skillInput.Skill != null)
			{
				_skillDict.set_Item(skillInput.Skill.Data.ID, skillInput.Skill);
			}
		}
		SetSelectSkills();
	}

	public void Refresh(ProtoData_characterInfoCharSkillData[] all, int[] select)
	{
		if (all.Length == 0)
		{
			return;
		}
		if (all[0].level > 0)
		{
			List<ProtoData_characterInfoCharSkillData> list = all.ToList().FindAll((ProtoData_characterInfoCharSkillData x) => x.key < 100 && x.level > 0);
			list.AddRange(from x in _all.FindAll((GameData_CharacterInput x) => x.key >= 100)
				select new ProtoData_characterInfoCharSkillData
				{
					id = x.skillId,
					key = x.key,
					level = 1
				});
			RefreshSkillPool(list.ToArray());
			RefreshSelect(list.Select((ProtoData_characterInfoCharSkillData x) => x.id).ToArray());
		}
		else
		{
			RefreshSkillPool(all);
			RefreshSelect(select);
		}
		AddAux();
	}

	public void RefreshSkillPool(ProtoData_characterInfoCharSkillData[] all)
	{
		if (all == null || all.Length == 0)
		{
			return;
		}
		for (int i = 0; i < all.Length; i++)
		{
			if (all[i] != null && _skillDict.ContainsKey(all[i].id))
			{
				_skillDict.get_Item(all[i].id).Refresh(all[i]);
			}
		}
	}

	public void RefreshSelect(int[] select)
	{
		if (select == null || select.Length == 0)
		{
			return;
		}
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < select.Length; i++)
		{
			if (_skillDict.ContainsKey(select[i]))
			{
				list.Add(_skillDict.get_Item(select[i]));
			}
		}
		_selected = list.ToArray();
	}

	public void AddAux()
	{
		List<Skill> list = new List<Skill>(_selected);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list.get_Item(num) != null && list.get_Item(num).Data != null && list.get_Item(num).Data.type == 6)
			{
				list.RemoveAt(num);
			}
		}
		if (_skillDict.Count > 0)
		{
			foreach (Skill value in _skillDict.Values)
			{
				if (value == null)
				{
					continue;
				}
				if (value.Data.type == 6)
				{
					if (value.Data.AuxUnlockParam.IsNullOrEmpty())
					{
						list.Add(value);
					}
					else if (GLMisc.IsUnlockParamFullFill(_owner, value.Data.AuxUnlockParam))
					{
						list.Add(value);
					}
				}
				else if (value.Data.type == 9)
				{
					_captainSkill = value;
				}
			}
		}
		_selected = list.ToArray();
	}

	public void SetEntryAction(int in_skillId, int in_indexId)
	{
		foreach (KeyValuePair<ControlButton, List<SkillInput>> item in _skillInputDict)
		{
			List<SkillInput> value = item.Value;
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i) != null && value.get_Item(i).Skill != null && value.get_Item(i).Skill.Data != null && value.get_Item(i).Skill.Data.ID == in_skillId)
				{
					value.get_Item(i).Skill.SetEntryAction(in_indexId);
				}
			}
		}
	}

	public void SetSkillInput(int in_skillId, ControlButton key)
	{
		if (key >= ControlButton.Max)
		{
			return;
		}
		GameData_CharacterInput gameData_CharacterInput = null;
		for (int i = 0; i < _all.Count; i++)
		{
			if (_all.get_Item(i).skillId == in_skillId)
			{
				gameData_CharacterInput = _all.get_Item(i);
				break;
			}
		}
		if (gameData_CharacterInput != null)
		{
			SkillInput item = new SkillInput(gameData_CharacterInput);
			if (!_skillInputDict.ContainsKey(key))
			{
				_skillInputDict.Add(key, new List<SkillInput>());
			}
			else
			{
				_skillInputDict.get_Item(key).Clear();
			}
			_skillInputDict.get_Item(key).Add(item);
		}
	}

	public SkillAction GetSkillAction(int skillActionId)
	{
		foreach (KeyValuePair<int, Skill> item in _skillDict)
		{
			SkillAction action = item.Value.GetAction(skillActionId);
			if (action != null)
			{
				return action;
			}
		}
		return null;
	}

	public Skill GetSkillById(int skillId)
	{
		Skill result = null;
		foreach (Skill value in _skillDict.Values)
		{
			if (value.Data.ID == skillId)
			{
				result = value;
			}
		}
		return result;
	}

	public List<GameData_Skill> GetBuddySkillIDs()
	{
		List<GameData_Skill> list = new List<GameData_Skill>();
		List<int> characterSkills = DataMisc.GetCharacterSkills(_owner.OwnerBuddy.ID);
		for (int i = 0; i < characterSkills.Count; i++)
		{
			GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(characterSkills.get_Item(i));
			if (data.showType != 0 && !list.Contains(data))
			{
				list.Add(data);
			}
		}
		list.Sort((GameData_Skill left, GameData_Skill right) =>
		{
			if (left.showType > right.showType)
			{
				return 1;
			}
			return (left.showType != right.showType) ? (-1) : 0;
		});
		return list;
	}

	public Skill GetCorePassiveSkill()
	{
		List<int> characterSkills = DataMisc.GetCharacterSkills(_owner.OwnerBuddy.ID);
		for (int i = 0; i < characterSkills.Count; i++)
		{
			GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(characterSkills.get_Item(i));
			if (data.showType == 7)
			{
				return GetSkillById(data.ID);
			}
		}
		return null;
	}

	public Skill GetSelectSkillByKey(ControlButton key, DCombater combater)
	{
		if (_skillInputDict.ContainsKey(key))
		{
			List<SkillInput> list = _skillInputDict.get_Item(key);
			SkillInput skillInput = null;
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i) != null && list.get_Item(i).CanRelease(combater) && (skillInput == null || list.get_Item(i).Priority > skillInput.Priority))
				{
					skillInput = list.get_Item(i);
				}
			}
			if (skillInput != null)
			{
				return skillInput.Skill;
			}
		}
		return null;
	}

	public void SetSelectSkills()
	{
		Skill[] array = new Skill[_skillDict.Count];
		int num = 0;
		foreach (Skill value in _skillDict.Values)
		{
			array[num] = value;
			num++;
		}
		_selected = array;
	}

	public Skill GetSkillByType(SkillType type)
	{
		Skill result = null;
		for (int i = 0; i < _selected.Length; i++)
		{
			Skill skill = _selected[i];
			if (skill != null && skill.Data.type == (int)type)
			{
				result = skill;
				break;
			}
		}
		return result;
	}

	public void GetSkillBonus_combatRank(int in_skillId, out int out_combatRankPointAdd, out float out_combatRankPointAddRatio)
	{
		out_combatRankPointAdd = 0;
		out_combatRankPointAddRatio = 0f;
	}
}
