using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPopUpPackage : BaseTable
{
	private readonly Dictionary<int, PopUpPackage> _dataMap;

	private readonly List<PopUpPackage> _dataList;

	public Dictionary<int, PopUpPackage> DataMap => _dataMap;

	public List<PopUpPackage> DataList => _dataList;

	public PopUpPackage this[int key] => _dataMap[key];

	public TbPopUpPackage(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PopUpPackage>();
		_dataList = new List<PopUpPackage>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PopUpPackage popUpPackage = PopUpPackage.DeserializePopUpPackage(_buf);
			_dataList.Add(popUpPackage);
			_dataMap.Add(popUpPackage.Id, popUpPackage);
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

	public PopUpPackage GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PopUpPackage Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PopUpPackage data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
