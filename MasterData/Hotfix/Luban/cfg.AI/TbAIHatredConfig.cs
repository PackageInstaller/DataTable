using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.AI;

public class TbAIHatredConfig : BaseTable
{
	private readonly Dictionary<int, AIHatredConfig> _dataMap;

	private readonly List<AIHatredConfig> _dataList;

	public Dictionary<int, AIHatredConfig> DataMap => _dataMap;

	public List<AIHatredConfig> DataList => _dataList;

	public AIHatredConfig this[int key] => _dataMap[key];

	public TbAIHatredConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AIHatredConfig>();
		_dataList = new List<AIHatredConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AIHatredConfig aIHatredConfig = AIHatredConfig.DeserializeAIHatredConfig(_buf);
			_dataList.Add(aIHatredConfig);
			_dataMap.Add(aIHatredConfig.Id, aIHatredConfig);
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

	public AIHatredConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AIHatredConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AIHatredConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
