using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSocialFission : BaseTable
{
	private readonly Dictionary<int, SocialFission> _dataMap;

	private readonly List<SocialFission> _dataList;

	public Dictionary<int, SocialFission> DataMap => _dataMap;

	public List<SocialFission> DataList => _dataList;

	public SocialFission this[int key] => _dataMap[key];

	public TbSocialFission(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SocialFission>();
		_dataList = new List<SocialFission>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SocialFission socialFission = SocialFission.DeserializeSocialFission(_buf);
			_dataList.Add(socialFission);
			_dataMap.Add(socialFission.Id, socialFission);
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

	public SocialFission GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SocialFission Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SocialFission data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
