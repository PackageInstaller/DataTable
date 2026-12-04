using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAvatarDecorationLocation : BaseTable
{
	private readonly Dictionary<int, AvatarDecorationLocation> _dataMap;

	private readonly List<AvatarDecorationLocation> _dataList;

	public Dictionary<int, AvatarDecorationLocation> DataMap => _dataMap;

	public List<AvatarDecorationLocation> DataList => _dataList;

	public AvatarDecorationLocation this[int key] => _dataMap[key];

	public TbAvatarDecorationLocation(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AvatarDecorationLocation>();
		_dataList = new List<AvatarDecorationLocation>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AvatarDecorationLocation avatarDecorationLocation = AvatarDecorationLocation.DeserializeAvatarDecorationLocation(_buf);
			_dataList.Add(avatarDecorationLocation);
			_dataMap.Add(avatarDecorationLocation.Id, avatarDecorationLocation);
		}
	}

	public void Release()
	{
		if (_dataMap != null)
		{
			_dataMap.Clear();
		}
		if (_dataList != null)
		{
			_dataList.Clear();
		}
	}

	public AvatarDecorationLocation GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AvatarDecorationLocation Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AvatarDecorationLocation data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
