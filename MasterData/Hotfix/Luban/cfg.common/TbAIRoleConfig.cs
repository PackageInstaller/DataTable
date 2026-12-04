using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAIRoleConfig : BaseTable
{
	private readonly Dictionary<int, AIRoleConfig> _dataMap;

	private readonly List<AIRoleConfig> _dataList;

	public Dictionary<int, AIRoleConfig> DataMap => _dataMap;

	public List<AIRoleConfig> DataList => _dataList;

	public AIRoleConfig this[int key] => _dataMap[key];

	public TbAIRoleConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AIRoleConfig>();
		_dataList = new List<AIRoleConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AIRoleConfig aIRoleConfig = AIRoleConfig.DeserializeAIRoleConfig(_buf);
			_dataList.Add(aIRoleConfig);
			_dataMap.Add(aIRoleConfig.Id, aIRoleConfig);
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

	public AIRoleConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AIRoleConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AIRoleConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
