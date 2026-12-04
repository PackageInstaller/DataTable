using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.XGameplay;

public class TBPhysicMaterialConfig : BaseTable
{
	private readonly Dictionary<int, PhysicMaterialConfig> _dataMap;

	private readonly List<PhysicMaterialConfig> _dataList;

	public Dictionary<int, PhysicMaterialConfig> DataMap => _dataMap;

	public List<PhysicMaterialConfig> DataList => _dataList;

	public PhysicMaterialConfig this[int key] => _dataMap[key];

	public TBPhysicMaterialConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PhysicMaterialConfig>();
		_dataList = new List<PhysicMaterialConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PhysicMaterialConfig physicMaterialConfig = PhysicMaterialConfig.DeserializePhysicMaterialConfig(_buf);
			_dataList.Add(physicMaterialConfig);
			_dataMap.Add(physicMaterialConfig.Id, physicMaterialConfig);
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

	public PhysicMaterialConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PhysicMaterialConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PhysicMaterialConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
