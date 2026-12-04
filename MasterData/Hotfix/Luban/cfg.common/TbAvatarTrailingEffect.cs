using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAvatarTrailingEffect : BaseTable
{
	private readonly Dictionary<int, AvatarTrailingEffect> _dataMap;

	private readonly List<AvatarTrailingEffect> _dataList;

	public Dictionary<int, AvatarTrailingEffect> DataMap => _dataMap;

	public List<AvatarTrailingEffect> DataList => _dataList;

	public AvatarTrailingEffect this[int key] => _dataMap[key];

	public TbAvatarTrailingEffect(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AvatarTrailingEffect>();
		_dataList = new List<AvatarTrailingEffect>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AvatarTrailingEffect avatarTrailingEffect = AvatarTrailingEffect.DeserializeAvatarTrailingEffect(_buf);
			_dataList.Add(avatarTrailingEffect);
			_dataMap.Add(avatarTrailingEffect.Id, avatarTrailingEffect);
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

	public AvatarTrailingEffect GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AvatarTrailingEffect Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AvatarTrailingEffect data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
