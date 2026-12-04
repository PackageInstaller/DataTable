using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbExchangeFunction : BaseTable
{
	private readonly Dictionary<int, ExchangeFunction> _dataMap;

	private readonly List<ExchangeFunction> _dataList;

	public Dictionary<int, ExchangeFunction> DataMap => _dataMap;

	public List<ExchangeFunction> DataList => _dataList;

	public ExchangeFunction this[int key] => _dataMap[key];

	public TbExchangeFunction(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ExchangeFunction>();
		_dataList = new List<ExchangeFunction>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ExchangeFunction exchangeFunction = ExchangeFunction.DeserializeExchangeFunction(_buf);
			_dataList.Add(exchangeFunction);
			_dataMap.Add(exchangeFunction.ID, exchangeFunction);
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

	public ExchangeFunction GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ExchangeFunction Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ExchangeFunction data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
