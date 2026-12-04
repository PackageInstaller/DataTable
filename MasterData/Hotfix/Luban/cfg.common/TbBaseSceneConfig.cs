using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbBaseSceneConfig : BaseTable
{
	private readonly Dictionary<int, BaseSceneConfig> _dataMap;

	private readonly List<BaseSceneConfig> _dataList;

	public Dictionary<int, BaseSceneConfig> DataMap => _dataMap;

	public List<BaseSceneConfig> DataList => _dataList;

	public BaseSceneConfig this[int key] => _dataMap[key];

	public TbBaseSceneConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, BaseSceneConfig>();
		_dataList = new List<BaseSceneConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			BaseSceneConfig baseSceneConfig = BaseSceneConfig.DeserializeBaseSceneConfig(_buf);
			_dataList.Add(baseSceneConfig);
			_dataMap.Add(baseSceneConfig.Id, baseSceneConfig);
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

	public BaseSceneConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public BaseSceneConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (BaseSceneConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
