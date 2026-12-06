using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class Buddy : IDisposable
{
	private GameData_CharacterPlayer _data;

	private Player _ownerPlayer;

	private EquipWear _equipWear;

	private Talent _talent;

	private Archive _archive;

	private Character[] _characters;

	private Character[] _unlockedChars;

	private Character _bindChar;

	private ModelAvatar _avatar;

	private int _awaken;

	private int _awakenStageLv;

	private int _levelBreak;

	private List<int> _listRecSuitGroup = new List<int>();

	private int _level;

	private int _exp;

	private int _power;

	public GameData_CharacterPlayer Data => _data;

	public int ID
	{
		get
		{
			if (_data != null)
			{
				return _data.ID;
			}
			if (_bindChar != null && _bindChar.Data != null)
			{
				return _bindChar.Data.ID;
			}
			UnityEngine.Debug.LogError("error buddy");
			return 0;
		}
	}

	public int Trait
	{
		get
		{
			if (!(_bindChar == null))
			{
				return _bindChar.Data.attackType;
			}
			return 0;
		}
	}

	public int Awaken => _awaken;

	public int AwakenStageLv => _awakenStageLv;

	public int Stars
	{
		get
		{
			if (_data != null)
			{
				return _data.buddyStar;
			}
			return 0;
		}
	}

	public string ElementType
	{
		get
		{
			if (!(_bindChar == null))
			{
				return _bindChar.Data.element_type;
			}
			return "1";
		}
	}

	public int LevelBreak
	{
		get
		{
			return _levelBreak;
		}
		set
		{
			_levelBreak = value;
			_talent.UpdateTalentPoint();
		}
	}

	public int Level
	{
		get
		{
			return _level;
		}
		set
		{
			if (!IsVirtual)
			{
				int buddyMaxLevel = DataMisc.GetBuddyMaxLevel(this, _levelBreak);
				int level = Mathf.Min(value, buddyMaxLevel);
				_level = level;
			}
			else
			{
				_level = value;
			}
		}
	}

	public ModelAvatar Avatar => _avatar;

	public Character BindChar => _bindChar;

	public Character[] Characters => _characters;

	public Character[] UnlockedChars => _unlockedChars;

	public CharacterAttribute Attributes => CharacterAttribute.Sum(new CharacterAttribute[1] { _equipWear.GetAttributes() }).Sum(_talent.GetTalentAttrs()).Sum(_archive.GetAttributes());

	public Player OwnerPlayer => _ownerPlayer;

	public EquipWear EquipWear => _equipWear;

	public Talent Talent => _talent;

	public Archive Archive => _archive;

	public bool IsVirtual { get; set; }

	public List<int> RecSuitGroups => _listRecSuitGroup;

	public int Exp
	{
		get
		{
			return _exp;
		}
		set
		{
			_exp = value;
		}
	}

	public int Power
	{
		get
		{
			_power = _bindChar.GetCombatPower();
			return _power;
		}
	}

	public Buddy(GameData_CharacterPlayer data, Player owner)
	{
		_data = data;
		_ownerPlayer = owner;
		_equipWear = new EquipWear(this);
		_avatar = new ModelAvatar(this);
		_listRecSuitGroup.Clear();
		List<Character> list = new List<Character>();
		int iD = _data.ID;
		if (iD != 0)
		{
			CharacterTag zero = CharacterTag.Zero;
			zero.Add(TagEnum.Player);
			if (_ownerPlayer != null && _ownerPlayer.IsMaster())
			{
				zero.Add(TagEnum.Master);
			}
			Character item = Singleton<CharacterManager>.Get().CreateCharacter(iD, this, zero);
			list.Add(item);
		}
		_characters = list.ToArray();
		if (_characters.Length != 0)
		{
			_bindChar = _characters[0];
		}
		_talent = new Talent(this);
		_archive = new Archive(this);
		if (_data == null)
		{
			return;
		}
		GameData_CharacterPlayerEx data2 = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayerEx>(_data.ID);
		if (data2 == null || string.IsNullOrEmpty(data2.recSuitGroup))
		{
			return;
		}
		string[] array = data2.recSuitGroup.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			int.TryParse(array[i], out var result);
			if (!_listRecSuitGroup.Contains(result))
			{
				_listRecSuitGroup.Add(result);
			}
		}
	}

	public void Dispose()
	{
		for (int i = 0; i < _characters.Length; i++)
		{
			if (_characters[i] != null && _characters[i].ActiveModel != null)
			{
				Misc.SetLayer(_characters[i].ActiveModel.ListNodeNeedChangelayer, 11);
			}
			_characters[i].Term();
		}
		_data = null;
		_avatar = null;
		_characters = null;
		_unlockedChars = null;
		_bindChar = null;
		_listRecSuitGroup.Clear();
	}

	public void Refresh(ProtoData_characterInfo protoData)
	{
		_awaken = protoData.awaken;
		_awakenStageLv = DataMisc.GetCharacterAwakenStage(ID, Awaken);
		_levelBreak = protoData.lvl_break;
		Level = protoData.lvl;
		Exp = protoData.exp;
		List<Character> list = new List<Character>();
		Character characterByID = GetCharacterByID(protoData.id);
		if (characterByID != null)
		{
			list.Add(characterByID);
			characterByID.SetCharacterData(protoData.skin_id);
			if (protoData._skills != null)
			{
				characterByID.SkillSystem.Refresh(protoData._skills, protoData.sel_skill);
			}
		}
		long weaponId = 0L;
		if (_data != null && _ownerPlayer != null)
		{
			ProtoData_Item itemOfCsvId = _ownerPlayer.PackageSubSystem.GetItemOfCsvId(_data.weapon);
			if (itemOfCsvId != null)
			{
				weaponId = itemOfCsvId.itemId;
			}
		}
		_unlockedChars = list.ToArray();
		_equipWear.Refresh(protoData, weaponId);
		_bindChar = GetCharacterByID(protoData.id);
		SetAvatar(protoData.skin_id);
		_talent.RefreshTalentProtoData(protoData.talents);
		_archive.Refresh(protoData);
		UpdateAwakenSkillLevelUp();
		if (characterByID != null)
		{
			characterByID.SkillSystem.AddAux();
		}
	}

	public void UpdateAwakenLevel(int awakenLevel)
	{
		_awaken = awakenLevel;
		_awakenStageLv = DataMisc.GetCharacterAwakenStage(ID, Awaken);
		UpdateAwakenSkillLevelUp();
		_bindChar.SkillSystem.AddAux();
		_talent.UpdateTalentPoint();
	}

	private void UpdateAwakenSkillLevelUp()
	{
		GameData_CharacterAwaken awakenData = DataMisc.GetAwakenData(ID, Awaken);
		if (awakenData != null && !awakenData.skillLevelUp.IsNullOrEmpty() && !(_bindChar == null) && _bindChar.SkillSystem != null)
		{
			GLMisc.ParseMultiVec2FromStr_noCache(awakenData.skillLevelUp).ForEach((VecInt2 vec) =>
			{
				_bindChar.SkillSystem.GetSkillById(vec.x)?.SetAwakenLevelUp(vec.y);
			});
		}
	}

	public void SetAvatar(int id)
	{
		_avatar?.SetAvatarID(id);
	}

	public void EarnExp(int in_exp)
	{
		if (in_exp <= 0)
		{
			return;
		}
		int num = in_exp;
		int buddyMaxLevel = DataMisc.GetBuddyMaxLevel(this, _levelBreak);
		int i;
		for (i = _level; i < buddyMaxLevel; i++)
		{
			if (num == 0)
			{
				break;
			}
			int buddyLvExpNeed = DataMisc.GetBuddyLvExpNeed(ID, i);
			if (num < buddyLvExpNeed)
			{
				break;
			}
			num -= buddyLvExpNeed;
		}
		if (i == buddyMaxLevel)
		{
			num = 0;
		}
		if (i > Level)
		{
			Level = i;
		}
		if (Exp != num)
		{
			Exp = num;
		}
	}

	public Character GetCharacterByID(int id)
	{
		for (int i = 0; i < _characters.Length; i++)
		{
			Character character = _characters[i];
			if (character.Data.ID == id)
			{
				return character;
			}
		}
		return null;
	}

	public GameData_Equip GetEquipWeaponData()
	{
		GameData_Equip result = null;
		long in_itemId = EquipWear[EnumEquipSlot.Weapon];
		ProtoData_Item item = OwnerPlayer.PackageSubSystem.GetItem(in_itemId);
		if (item != null)
		{
			result = DataMisc.GetEquipDataOfItemCsvId(item.cItemId);
		}
		return result;
	}

	public GameData_Equip GetEquipCoreData()
	{
		GameData_Equip result = null;
		long in_itemId = EquipWear[EnumEquipSlot.Core];
		ProtoData_Item item = OwnerPlayer.PackageSubSystem.GetItem(in_itemId);
		if (item != null)
		{
			result = DataMisc.GetEquipDataOfItemCsvId(item.cItemId);
		}
		return result;
	}
}
