using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbTestMatchUser : BaseTable
{
	private readonly Dictionary<int, TestMatchUser> _dataMap;

	private readonly List<TestMatchUser> _dataList;

	public Dictionary<int, TestMatchUser> DataMap => _dataMap;

	public List<TestMatchUser> DataList => _dataList;

	public TestMatchUser this[int key] => _dataMap[key];

	public TbTestMatchUser(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, TestMatchUser>();
		_dataList = new List<TestMatchUser>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			TestMatchUser testMatchUser = TestMatchUser.DeserializeTestMatchUser(_buf);
			_dataList.Add(testMatchUser);
			_dataMap.Add(testMatchUser.Id, testMatchUser);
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

	public TestMatchUser GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public TestMatchUser Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (TestMatchUser data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
