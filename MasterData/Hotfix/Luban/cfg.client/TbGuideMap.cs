using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbGuideMap : BaseTable
{
	private readonly Dictionary<int, GuideMap> _dataMap;

	private readonly List<GuideMap> _dataList;

	public Dictionary<int, GuideMap> DataMap => _dataMap;

	public List<GuideMap> DataList => _dataList;

	public GuideMap this[int key] => _dataMap[key];

	public TbGuideMap(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GuideMap>();
		_dataList = new List<GuideMap>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GuideMap guideMap = GuideMap.DeserializeGuideMap(_buf);
			_dataList.Add(guideMap);
			_dataMap.Add(guideMap.MapId, guideMap);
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

	public GuideMap GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GuideMap Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GuideMap data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
