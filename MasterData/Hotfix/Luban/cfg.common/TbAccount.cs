using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAccount : BaseTable
{
	private readonly Dictionary<int, AccountConfig> _dataMap;

	private readonly List<AccountConfig> _dataList;

	public Dictionary<int, AccountConfig> DataMap => _dataMap;

	public List<AccountConfig> DataList => _dataList;

	public AccountConfig this[int key] => _dataMap[key];

	public TbAccount(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AccountConfig>();
		_dataList = new List<AccountConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AccountConfig accountConfig = AccountConfig.DeserializeAccountConfig(_buf);
			_dataList.Add(accountConfig);
			_dataMap.Add(accountConfig.Id, accountConfig);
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

	public AccountConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AccountConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AccountConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
