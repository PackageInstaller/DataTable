using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.MessageModule;

public struct CompItemData : IDynamicData
{
	public int RawItemNum;

	public int Select;

	private ProtoData_Item _proto;

	private GameData_Item _item;

	private bool _canSell;

	public ProtoData_Item Proto => _proto;

	public GameData_Item Item => _item;

	public bool CanSell => _canSell;

	public Character Owner { get; set; }

	public CompItemData(ProtoData_Item proto)
	{
		if (proto != null)
		{
			_proto = proto;
			RawItemNum = proto.itemNum;
			_item = Singleton<DataHub>.Get().GetData<GameData_Item>(proto.cItemId);
			Owner = Singleton<EquipManager>.Get().GetEquipOwner(proto.itemId);
		}
		else
		{
			_proto = null;
			_item = null;
			RawItemNum = 0;
			Owner = null;
		}
		Select = 0;
		_canSell = false;
	}

	public CompItemData(ProtoData_Item proto, bool callSell)
	{
		if (proto != null)
		{
			_proto = proto;
			RawItemNum = proto.itemNum;
			_item = Singleton<DataHub>.Get().GetData<GameData_Item>(proto.cItemId);
			Owner = Singleton<EquipManager>.Get().GetEquipOwner(proto.itemId);
		}
		else
		{
			_proto = null;
			_item = null;
			RawItemNum = 0;
			Owner = null;
		}
		Select = 0;
		_canSell = callSell;
	}

	public CompItemData(ProtoData_Item proto, GameData_Item item, bool callSell)
	{
		if (proto != null && item != null)
		{
			_proto = proto;
			RawItemNum = proto.itemNum;
			_item = item;
			Owner = Singleton<EquipManager>.Get().GetEquipOwner(proto.itemId);
		}
		else
		{
			_proto = null;
			_item = null;
			RawItemNum = 0;
			Owner = null;
		}
		Select = 0;
		_canSell = callSell;
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.Item;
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
		}
		return result;
	}

	public bool Valid()
	{
		if (_proto != null)
		{
			return _item != null;
		}
		return false;
	}

	public void Dispose()
	{
		_proto = null;
		_item = null;
		Owner = null;
	}
}
