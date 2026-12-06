using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.MessageModule;

public struct CompSuitData : IDynamicData
{
	private ProtoData_Item _proto;

	private GameData_Item _item;

	private GameData_EquipSuit _suit;

	private GameData_EquipSuitGroup _group;

	public static CompSuitData Default => new CompSuitData(null);

	public int Rarity
	{
		get
		{
			if (_item == null)
			{
				return 1;
			}
			return _item.rare;
		}
	}

	public ProtoData_Item Proto => _proto;

	public GameData_Item Item => _item;

	public GameData_EquipSuit Suit => _suit;

	public GameData_EquipSuitGroup Group => _group;

	public GameData_EquipSuitLevel Level
	{
		get
		{
			if (_proto != null && _suit != null)
			{
				return DataMisc.GetEquipSuitLevelData(_item.rare, _proto.level);
			}
			return null;
		}
	}

	public Character Owner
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

	public List<VecInt2> Attribute
	{
		get
		{
			if (Valid())
			{
				return Singleton<EquipManager>.Get().GetSuitAllAttribute(_proto);
			}
			return null;
		}
	}

	public CompSuitData(ProtoData_Item proto)
	{
		if (proto != null)
		{
			_proto = proto;
			_item = Singleton<DataHub>.Get().GetData<GameData_Item>(proto.cItemId);
			_suit = DataMisc.GetEquipSuit(proto.cItemId);
			if (_suit != null)
			{
				_group = DataMisc.GetEquipSuitGroupData(_suit.groupId);
			}
			else
			{
				_group = null;
			}
		}
		else
		{
			_proto = null;
			_item = null;
			_suit = null;
			_group = null;
		}
	}

	public CompSuitData(ProtoData_Item proto, GameData_Item item, GameData_EquipSuit suit, GameData_EquipSuitGroup group, GameData_EquipSuitLevel level)
	{
		if (proto != null && item != null && suit != null)
		{
			_proto = proto;
			_item = item;
			_suit = suit;
			_group = group;
		}
		else
		{
			_proto = null;
			_item = null;
			_suit = null;
			_group = null;
		}
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.Suit;
	}

	public void Refresh(ProtoData_Item proto)
	{
		if (proto == null)
		{
			Dispose();
		}
		else if (_proto != proto)
		{
			_proto = proto;
			_item = Singleton<DataHub>.Get().GetData<GameData_Item>(proto.cItemId);
			_suit = DataMisc.GetEquipSuit(proto.cItemId);
			if (_suit != null)
			{
				_group = DataMisc.GetEquipSuitGroupData(_suit.groupId);
			}
		}
	}

	public int GetCompareFactor(SortType type)
	{
		int result = 0;
		if (_proto == null || _suit == null)
		{
			return result;
		}
		switch (type)
		{
		case SortType.Seat:
			result = _suit.seat;
			break;
		case SortType.Level:
			result = _proto.level;
			break;
		case SortType.Star:
			result = Rarity;
			break;
		case SortType.Power:
			result = Singleton<EquipManager>.Get().GetWeaponAttribute(_proto.itemId).ToPower(0);
			break;
		}
		return result;
	}

	public bool Valid()
	{
		if (_proto != null && _item != null && _suit != null)
		{
			return _group != null;
		}
		return false;
	}

	public void Dispose()
	{
		_proto = null;
		_item = null;
		_suit = null;
		_group = null;
	}
}
