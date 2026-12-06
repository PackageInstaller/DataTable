using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class BuddySystem
{
	private Dictionary<int, Buddy> _buddyPool = new Dictionary<int, Buddy>();

	private Dictionary<int, Buddy> _virtualBuddyPool = new Dictionary<int, Buddy>();

	public Player OwnerPlayer { get; }

	public Buddy Current { get; private set; }

	public Buddy Main { get; private set; }

	public Buddy[] Collection { get; private set; }

	public BuddySystem(Player owner)
	{
		OwnerPlayer = owner;
	}

	public void Dispose()
	{
		foreach (KeyValuePair<int, Buddy> item in _buddyPool)
		{
			item.Value.Dispose();
		}
		_buddyPool.Clear();
		foreach (KeyValuePair<int, Buddy> item2 in _virtualBuddyPool)
		{
			item2.Value.Dispose();
		}
		_virtualBuddyPool.Clear();
		Current = null;
		Main = null;
		Collection = null;
	}

	public Buddy GetBuddy(int id)
	{
		if (!_buddyPool.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	public Buddy GetVirtualBuddy(int id, bool isMax = false)
	{
		if (!_virtualBuddyPool.TryGetValue(id, out var value))
		{
			GameData_CharacterPlayer data = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(id);
			if (data == null)
			{
				return value;
			}
			value = new Buddy(data, OwnerPlayer);
			GameData_Character data2 = Singleton<DataHub>.Get().GetData<GameData_Character>(data.ID);
			ProtoData_characterInfo protoData_characterInfo = new ProtoData_characterInfo
			{
				id = data2.ID
			};
			ProtoData_characterInfoCharSkillData protoData_characterInfoCharSkillData = new ProtoData_characterInfoCharSkillData();
			protoData_characterInfo._skills = new ProtoData_characterInfoCharSkillData[1] { protoData_characterInfoCharSkillData };
			protoData_characterInfoCharSkillData.id = protoData_characterInfo.id;
			List<int> characterSkills = DataMisc.GetCharacterSkills(data2.ID);
			protoData_characterInfo.sel_skill = characterSkills.ToArray();
			protoData_characterInfo._skills = new ProtoData_characterInfoCharSkillData[protoData_characterInfo.sel_skill.Length];
			for (int i = 0; i < protoData_characterInfo.sel_skill.Length; i++)
			{
				protoData_characterInfo._skills[i] = new ProtoData_characterInfoCharSkillData
				{
					id = protoData_characterInfo.sel_skill[i],
					level = 1
				};
			}
			Singleton<DataHub>.Get().GetDataList(out List<GameData_ModelAvatar> dataList);
			for (int j = 0; j < dataList.Count; j++)
			{
				if (dataList.get_Item(j).charId == id && dataList.get_Item(j).defaultModel == 1)
				{
					protoData_characterInfo.skin_id = dataList.get_Item(j).ID;
					break;
				}
			}
			if (protoData_characterInfo.skin_id == 0)
			{
				for (int k = 0; k < dataList.Count; k++)
				{
					if (dataList.get_Item(k).charId == data2.ID && dataList.get_Item(k).defaultModel == 1)
					{
						protoData_characterInfo.skin_id = dataList.get_Item(k).ID;
						break;
					}
				}
			}
			if (!string.IsNullOrEmpty(data.equip))
			{
				string[] array = data.equip.Split(';');
				if (array.Length >= 4)
				{
					int.TryParse(array[0], out var result);
					int.TryParse(array[1], out var result2);
					int.TryParse(array[2], out var result3);
					int.TryParse(array[3], out var result4);
					ProtoData_Item protoData_Item = Singleton<EquipManager>.Get().CreateVirtualEquip(result, result2, result3, result4);
					if (protoData_Item != null)
					{
						protoData_characterInfo.core1 = protoData_Item.itemId;
					}
				}
			}
			for (int l = 0; l < data.suits.Length; l++)
			{
				if (string.IsNullOrEmpty(data.suits[l]))
				{
					continue;
				}
				string[] array2 = data.suits[l].Split(';');
				if (array2.Length < 3)
				{
					continue;
				}
				int.TryParse(array2[0], out var result5);
				int.TryParse(array2[1], out var result6);
				int.TryParse(array2[2], out var result7);
				List<VecInt2> list = new List<VecInt2>();
				int num = 3;
				int num2 = 4;
				while (num < array2.Length && num2 < array2.Length)
				{
					int.TryParse(array2[num], out var result8);
					int.TryParse(array2[num2], out var result9);
					list.Add(new VecInt2(result8, result9));
					num += 2;
					num2 += 2;
				}
				ProtoData_Item protoData_Item2 = Singleton<EquipManager>.Get().CreateVirtualSuit(result5, result6, result7, list);
				GameData_EquipSuit data3 = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(protoData_Item2.cItemId);
				int num3 = 0;
				if (data3 != null)
				{
					num3 = data3.seat;
				}
				if (protoData_Item2 != null)
				{
					switch (num3)
					{
					case 1:
						protoData_characterInfo.suit1 = protoData_Item2.itemId;
						break;
					case 2:
						protoData_characterInfo.suit2 = protoData_Item2.itemId;
						break;
					case 3:
						protoData_characterInfo.suit3 = protoData_Item2.itemId;
						break;
					case 4:
						protoData_characterInfo.suit4 = protoData_Item2.itemId;
						break;
					case 5:
						protoData_characterInfo.suit5 = protoData_Item2.itemId;
						break;
					case 6:
						protoData_characterInfo.suit6 = protoData_Item2.itemId;
						break;
					}
				}
			}
			value.Refresh(protoData_characterInfo);
			value.IsVirtual = true;
			value.Level = data2.level;
			_virtualBuddyPool.Add(id, value);
		}
		if ((value != null) & isMax)
		{
			value.LevelBreak = DataMisc.GetBuddyLevelBreakMax(id);
			value.Level = DataMisc.GetBuddyLvMax(id);
			value.Archive.Refresh(0, 0, 0);
			Character bindChar = value.BindChar;
			Dictionary<int, Skill> skillDict = bindChar.SkillSystem.SkillDict;
			List<GameData_Skill> buddySkillIDs = bindChar.SkillSystem.GetBuddySkillIDs();
			for (int m = 0; m < buddySkillIDs.Count; m++)
			{
				skillDict.TryGetValue(buddySkillIDs.get_Item(m).ID, out var value2);
				List<GameData_SkillLevel> skillLevels = DataMisc.GetSkillLevels(value2.Data.ID);
				value2.SetRawLevel(skillLevels.Count);
			}
		}
		return value;
	}

	public void RemoveVirtualBuddy(int id)
	{
		if (_virtualBuddyPool.ContainsKey(id))
		{
			_virtualBuddyPool.Remove(id);
		}
	}

	public void Refresh(ProtoData_characterInfo[] buddyList, int buddyID)
	{
		List<Buddy> list = new List<Buddy>();
		for (int i = 0; i < buddyList.Length; i++)
		{
			GameData_CharacterPlayer data = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(buddyList[i].id);
			if (data != null)
			{
				if (!_buddyPool.TryGetValue(data.ID, out var value))
				{
					value = new Buddy(data, OwnerPlayer);
				}
				else
				{
					_buddyPool.Remove(data.ID);
				}
				value.Refresh(buddyList[i]);
				list.Add(value);
			}
		}
		foreach (KeyValuePair<int, Buddy> item in _buddyPool)
		{
			item.Value.Dispose();
		}
		_buddyPool.Clear();
		Collection = list.ToArray();
		for (int j = 0; j < Collection.Length; j++)
		{
			_buddyPool.set_Item(Collection[j].ID, Collection[j]);
		}
		SetMainBuddy(buddyID);
	}

	public void SetMainBuddy(int buddyID)
	{
		ChangeBuddy(buddyID);
		Main = Current;
	}

	public void ChangeBuddy(int buddyID)
	{
		Buddy buddy = GetBuddy(buddyID);
		if (buddy == Current)
		{
			if (Current != null)
			{
				return;
			}
			buddy = ((Collection != null && Collection.Length != 0) ? Collection[0] : null);
		}
		if (OwnerPlayer.IsMaster())
		{
			Character character = null;
			bool flag = false;
			if (Current != null)
			{
				character = Current.BindChar;
				flag = character.Active;
				if (flag)
				{
					character.Deactivate(dontDestroyAvatarModels: false);
				}
			}
			if (buddy != null)
			{
				Character bindChar = buddy.BindChar;
				if (flag)
				{
					bindChar.Activate(needCreateAvatarModels: true, ModelType.Show);
				}
				else
				{
					bindChar.Deactivate(dontDestroyAvatarModels: false);
				}
				if (character != null)
				{
					bindChar.SetLocation(character.Position, character.Rotation);
					if (Singleton<CharacterManager>.Get().Target == character)
					{
						Singleton<CharacterManager>.Get().SetTargetCharacter(bindChar);
					}
				}
			}
		}
		Current = buddy;
	}

	public void UpdateEquipWear_change(long in_id, int in_num)
	{
		if (Collection != null)
		{
			for (int i = 0; i < Collection.Length; i++)
			{
				Collection[i].EquipWear.UpdateData_Unwear(in_id);
			}
		}
	}

	public void Update_AwakenLevel(int buddyId, int curAwaken)
	{
		if (Collection == null)
		{
			return;
		}
		for (int i = 0; i < Collection.Length; i++)
		{
			if (Collection[i].ID == buddyId)
			{
				Collection[i].UpdateAwakenLevel(curAwaken);
				_buddyPool.set_Item(Collection[i].ID, Collection[i]);
				break;
			}
		}
	}

	public void Update_BuddyLike(ProtoData_LikeResult[] likeResult)
	{
		if (likeResult == null)
		{
			return;
		}
		for (int i = 0; i < likeResult.Length; i++)
		{
			for (int j = 0; j < Collection.Length; j++)
			{
				if (Collection[j] != null && likeResult[i].id == Collection[j].ID)
				{
					Collection[j].Archive.Refresh(likeResult[i].newLevel, likeResult[i].curExp, likeResult[i].addExp);
					break;
				}
			}
		}
	}
}
