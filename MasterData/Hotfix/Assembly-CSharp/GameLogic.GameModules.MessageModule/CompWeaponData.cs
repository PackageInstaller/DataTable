using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.MessageModule;

public struct CompWeaponData : IDynamicData
{
	private ProtoData_Item _proto;

	private GameData_Equip _weapon;

	private GameData_Item _item;

	private List<GameData_Skill> _skill;

	public int sortValue;

	public ProtoData_Item Proto => _proto;

	public GameData_Equip Weapon => _weapon;

	public GameData_EquipLevel WeaponLevel
	{
		get
		{
			if (Valid())
			{
				return DataMisc.GetEquipLevelData(_proto.cItemId, _proto.level);
			}
			return null;
		}
	}

	public GameData_EquipLevelBreak WeaponLevelBreak
	{
		get
		{
			if (Valid())
			{
				return DataMisc.GetEquipLevelLimit(_proto.cItemId, _proto.level_break);
			}
			return null;
		}
	}

	public GameData_EquipAwake WeaponAwake
	{
		get
		{
			if (Valid())
			{
				return DataMisc.GetEquipAwakeData(_proto.cItemId, _proto.awake);
			}
			return null;
		}
	}

	public GameData_Item Item => _item;

	public List<GameData_Skill> Skill => _skill;

	public CharacterAttribute Attribute
	{
		get
		{
			if (Valid())
			{
				return Singleton<EquipManager>.Get().GetWeaponAttribute(_proto.itemId);
			}
			return null;
		}
	}

	public Character Wear
	{
		get
		{
			if (Valid())
			{
				return Singleton<EquipManager>.Get().GetEquipOwner(_proto.itemId);
			}
			return null;
		}
	}

	public CompWeaponData(ProtoData_Item protoData)
	{
		_proto = protoData;
		if (_proto != null)
		{
			_item = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData.cItemId);
			if (_item != null)
			{
				_weapon = DataMisc.GetEquipDataOfItemCsvId(_item.ID);
				if (_weapon != null)
				{
					_skill = new List<GameData_Skill>();
					if (!_weapon.skillId.IsNullOrEmpty())
					{
						List<int> list = _weapon.skillId.ParseIntFromStr_noCache();
						for (int i = 0; i < list.Count; i++)
						{
							GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(list.get_Item(i));
							if (data != null)
							{
								_skill.Add(data);
							}
						}
					}
					if (_skill.Count == 0)
					{
						_skill = null;
					}
				}
				else
				{
					_skill = null;
				}
			}
			else
			{
				_weapon = null;
				_skill = null;
			}
		}
		else
		{
			_weapon = null;
			_item = null;
			_skill = null;
		}
		sortValue = 0;
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.Weapon;
	}

	public int GetCompareFactor(SortType type)
	{
		int result = 0;
		if (_proto == null || _item == null)
		{
			return result;
		}
		switch (type)
		{
		case SortType.Level:
			result = _proto.level;
			break;
		case SortType.Star:
			result = _item.rare;
			break;
		case SortType.Power:
			result = Attribute.ToPower(0);
			break;
		}
		return result;
	}

	public bool Equals(CompWeaponData other)
	{
		if (Valid() && other.Valid())
		{
			return _proto.itemId == other.Proto.itemId;
		}
		return false;
	}

	public bool Valid()
	{
		if (_weapon != null && _proto != null)
		{
			return _item != null;
		}
		return false;
	}

	public void Dispose()
	{
		_weapon = null;
		_proto = null;
		_item = null;
		_skill = null;
	}
}
