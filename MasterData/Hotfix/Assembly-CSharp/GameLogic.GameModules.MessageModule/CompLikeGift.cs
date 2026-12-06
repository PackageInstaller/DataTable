using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using HttpProto;

namespace GameLogic.GameModules.MessageModule;

public struct CompLikeGift : IDynamicData
{
	private ProtoData_Item _proto;

	private GameData_CharacterGift _gift;

	private GameData_Item _item;

	public ProtoData_Item Proto => _proto;

	public GameData_CharacterGift Gift => _gift;

	public GameData_Item Item => _item;

	public CompLikeGift(ProtoData_Item proto)
	{
		_proto = proto;
		_gift = Singleton<DataHub>.Get().GetData<GameData_CharacterGift>(_proto.cItemId);
		_item = Singleton<DataHub>.Get().GetData<GameData_Item>(_proto.cItemId);
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.Gift;
	}

	public bool Valid()
	{
		if (_proto != null && _gift != null)
		{
			return _item != null;
		}
		return false;
	}

	public void Dispose()
	{
		_proto = null;
		_gift = null;
		_item = null;
	}
}
