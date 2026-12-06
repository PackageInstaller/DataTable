using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.MessageModule;

public struct CompStampData : IDynamicData
{
	private ProtoData_Item _proto;

	private GameData_Item _item;

	private GameData_AbyssStamp _stamp;

	public static CompStampData Default => new CompStampData(null);

	public ProtoData_Item Proto => _proto;

	public GameData_Item Item => _item;

	public GameData_AbyssStamp Stamp => _stamp;

	public CompStampData(ProtoData_Item proto)
	{
		if (proto != null)
		{
			_proto = proto;
			_item = Singleton<DataHub>.Get().GetData<GameData_Item>(proto.cItemId);
			_stamp = DataMisc.GetAbyssStampByCItemId(proto.cItemId);
		}
		else
		{
			_proto = null;
			_item = null;
			_stamp = null;
		}
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.Stamp;
	}

	public int GetCompareFactor(SortType type)
	{
		int result = 0;
		if (_proto == null || _stamp == null)
		{
			return result;
		}
		return _stamp.tag;
	}

	public bool Valid()
	{
		if (_proto != null && _item != null)
		{
			return _stamp != null;
		}
		return false;
	}

	public void Dispose()
	{
		_proto = null;
		_item = null;
		_stamp = null;
	}
}
