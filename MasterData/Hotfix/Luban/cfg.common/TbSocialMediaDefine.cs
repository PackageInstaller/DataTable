using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSocialMediaDefine : BaseTable
{
	private readonly Dictionary<int, SocialMediaDefine> _dataMap;

	private readonly List<SocialMediaDefine> _dataList;

	public Dictionary<int, SocialMediaDefine> DataMap => _dataMap;

	public List<SocialMediaDefine> DataList => _dataList;

	public SocialMediaDefine this[int key] => _dataMap[key];

	public TbSocialMediaDefine(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SocialMediaDefine>();
		_dataList = new List<SocialMediaDefine>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SocialMediaDefine socialMediaDefine = SocialMediaDefine.DeserializeSocialMediaDefine(_buf);
			_dataList.Add(socialMediaDefine);
			_dataMap.Add(socialMediaDefine.Id, socialMediaDefine);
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

	public SocialMediaDefine GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SocialMediaDefine Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SocialMediaDefine data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
