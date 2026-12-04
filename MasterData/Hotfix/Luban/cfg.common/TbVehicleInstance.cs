using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbVehicleInstance : BaseTable
{
	private readonly Dictionary<int, VehicleInstace> _dataMap;

	private readonly List<VehicleInstace> _dataList;

	public Dictionary<int, VehicleInstace> DataMap => _dataMap;

	public List<VehicleInstace> DataList => _dataList;

	public VehicleInstace this[int key] => _dataMap[key];

	public TbVehicleInstance(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, VehicleInstace>();
		_dataList = new List<VehicleInstace>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			VehicleInstace vehicleInstace = VehicleInstace.DeserializeVehicleInstace(_buf);
			_dataList.Add(vehicleInstace);
			_dataMap.Add(vehicleInstace.Id, vehicleInstace);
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

	public VehicleInstace GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public VehicleInstace Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (VehicleInstace data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
