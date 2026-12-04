using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbBodyPartConfig : BaseTable
{
	private readonly Dictionary<int, BodyPartConfig> _dataMap;

	private readonly List<BodyPartConfig> _dataList;

	public Dictionary<int, BodyPartConfig> DataMap => _dataMap;

	public List<BodyPartConfig> DataList => _dataList;

	public BodyPartConfig this[int key] => _dataMap[key];

	public TbBodyPartConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, BodyPartConfig>();
		_dataList = new List<BodyPartConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			BodyPartConfig bodyPartConfig = BodyPartConfig.DeserializeBodyPartConfig(_buf);
			_dataList.Add(bodyPartConfig);
			_dataMap.Add(bodyPartConfig.Id, bodyPartConfig);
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

	public BodyPartConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public BodyPartConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (BodyPartConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
