using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbSubPackageTags : BaseTable
{
	private readonly Dictionary<int, SubPackageTags> _dataMap;

	private readonly List<SubPackageTags> _dataList;

	public Dictionary<int, SubPackageTags> DataMap => _dataMap;

	public List<SubPackageTags> DataList => _dataList;

	public SubPackageTags this[int key] => _dataMap[key];

	public TbSubPackageTags(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SubPackageTags>();
		_dataList = new List<SubPackageTags>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SubPackageTags subPackageTags = SubPackageTags.DeserializeSubPackageTags(_buf);
			_dataList.Add(subPackageTags);
			_dataMap.Add(subPackageTags.Id, subPackageTags);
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

	public SubPackageTags GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SubPackageTags Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SubPackageTags data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
