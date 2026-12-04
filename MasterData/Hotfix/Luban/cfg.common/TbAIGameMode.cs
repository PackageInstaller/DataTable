using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAIGameMode : BaseTable
{
	private readonly Dictionary<int, AIGameMode> _dataMap;

	private readonly List<AIGameMode> _dataList;

	public Dictionary<int, AIGameMode> DataMap => _dataMap;

	public List<AIGameMode> DataList => _dataList;

	public AIGameMode this[int key] => _dataMap[key];

	public TbAIGameMode(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AIGameMode>();
		_dataList = new List<AIGameMode>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AIGameMode aIGameMode = AIGameMode.DeserializeAIGameMode(_buf);
			_dataList.Add(aIGameMode);
			_dataMap.Add(aIGameMode.Id, aIGameMode);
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

	public AIGameMode GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AIGameMode Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AIGameMode data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
