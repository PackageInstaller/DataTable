using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAITeamConfig : BaseTable
{
	private readonly Dictionary<int, AITeamConfig> _dataMap;

	private readonly List<AITeamConfig> _dataList;

	public Dictionary<int, AITeamConfig> DataMap => _dataMap;

	public List<AITeamConfig> DataList => _dataList;

	public AITeamConfig this[int key] => _dataMap[key];

	public TbAITeamConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AITeamConfig>();
		_dataList = new List<AITeamConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AITeamConfig aITeamConfig = AITeamConfig.DeserializeAITeamConfig(_buf);
			_dataList.Add(aITeamConfig);
			_dataMap.Add(aITeamConfig.Id, aITeamConfig);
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

	public AITeamConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AITeamConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AITeamConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
