using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbClientInteractInstance : BaseTable
{
	private readonly Dictionary<int, ClientInteractInstance> _dataMap;

	private readonly List<ClientInteractInstance> _dataList;

	public Dictionary<int, ClientInteractInstance> DataMap => _dataMap;

	public List<ClientInteractInstance> DataList => _dataList;

	public ClientInteractInstance this[int key] => _dataMap[key];

	public TbClientInteractInstance(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ClientInteractInstance>();
		_dataList = new List<ClientInteractInstance>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ClientInteractInstance clientInteractInstance = ClientInteractInstance.DeserializeClientInteractInstance(_buf);
			_dataList.Add(clientInteractInstance);
			_dataMap.Add(clientInteractInstance.Id, clientInteractInstance);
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

	public ClientInteractInstance GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ClientInteractInstance Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ClientInteractInstance data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
