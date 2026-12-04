using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbTestMatchGroup : BaseTable
{
	private readonly Dictionary<int, TestMatchGroup> _dataMap;

	private readonly List<TestMatchGroup> _dataList;

	public Dictionary<int, TestMatchGroup> DataMap => _dataMap;

	public List<TestMatchGroup> DataList => _dataList;

	public TestMatchGroup this[int key] => _dataMap[key];

	public TbTestMatchGroup(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TestMatchGroup>();
		_dataList = new List<TestMatchGroup>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TestMatchGroup testMatchGroup = TestMatchGroup.DeserializeTestMatchGroup(_buf);
			_dataList.Add(testMatchGroup);
			_dataMap.Add(testMatchGroup.Id, testMatchGroup);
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

	public TestMatchGroup GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TestMatchGroup Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TestMatchGroup data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
