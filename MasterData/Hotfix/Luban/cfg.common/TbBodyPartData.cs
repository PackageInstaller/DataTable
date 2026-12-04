using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbBodyPartData : BaseTable
{
	private readonly Dictionary<int, BodyPartData> _dataMap;

	private readonly List<BodyPartData> _dataList;

	public Dictionary<int, BodyPartData> DataMap => _dataMap;

	public List<BodyPartData> DataList => _dataList;

	public BodyPartData this[int key] => _dataMap[key];

	public TbBodyPartData(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, BodyPartData>();
		_dataList = new List<BodyPartData>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			BodyPartData bodyPartData = BodyPartData.DeserializeBodyPartData(_buf);
			_dataList.Add(bodyPartData);
			_dataMap.Add(bodyPartData.Id, bodyPartData);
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

	public BodyPartData GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public BodyPartData Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (BodyPartData data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
