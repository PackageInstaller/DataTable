using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbDecisionMakingBehavior : BaseTable
{
	private readonly Dictionary<int, DecisionMakingBehavior> _dataMap;

	private readonly List<DecisionMakingBehavior> _dataList;

	public Dictionary<int, DecisionMakingBehavior> DataMap => _dataMap;

	public List<DecisionMakingBehavior> DataList => _dataList;

	public DecisionMakingBehavior this[int key] => _dataMap[key];

	public TbDecisionMakingBehavior(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, DecisionMakingBehavior>();
		_dataList = new List<DecisionMakingBehavior>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			DecisionMakingBehavior decisionMakingBehavior = DecisionMakingBehavior.DeserializeDecisionMakingBehavior(_buf);
			_dataList.Add(decisionMakingBehavior);
			_dataMap.Add(decisionMakingBehavior.Id, decisionMakingBehavior);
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

	public DecisionMakingBehavior GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public DecisionMakingBehavior Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (DecisionMakingBehavior data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
