using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAvatarDecoration : BaseTable
{
	private readonly Dictionary<int, AvatarDecoration> _dataMap;

	private readonly List<AvatarDecoration> _dataList;

	public Dictionary<int, AvatarDecoration> DataMap => _dataMap;

	public List<AvatarDecoration> DataList => _dataList;

	public AvatarDecoration this[int key] => _dataMap[key];

	public TbAvatarDecoration(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AvatarDecoration>();
		_dataList = new List<AvatarDecoration>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AvatarDecoration avatarDecoration = AvatarDecoration.DeserializeAvatarDecoration(_buf);
			_dataList.Add(avatarDecoration);
			_dataMap.Add(avatarDecoration.Id, avatarDecoration);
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

	public AvatarDecoration GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AvatarDecoration Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AvatarDecoration data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
