using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.GamePlay;

public class TbAIPrefabConfig : BaseTable
{
	private readonly Dictionary<string, AIPrefabConfigData> _dataMap;

	private readonly List<AIPrefabConfigData> _dataList;

	public Dictionary<string, AIPrefabConfigData> DataMap => _dataMap;

	public List<AIPrefabConfigData> DataList => _dataList;

	public AIPrefabConfigData this[string key] => _dataMap[key];

	public TbAIPrefabConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<string, AIPrefabConfigData>();
		_dataList = new List<AIPrefabConfigData>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AIPrefabConfigData aIPrefabConfigData = AIPrefabConfigData.DeserializeAIPrefabConfigData(_buf);
			_dataList.Add(aIPrefabConfigData);
			_dataMap.Add(aIPrefabConfigData.AIConfigName, aIPrefabConfigData);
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

	public AIPrefabConfigData GetOrDefault(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AIPrefabConfigData Get(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AIPrefabConfigData data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
