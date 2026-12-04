using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbTurret : BaseTable
{
	private readonly Dictionary<int, Turret> _dataMap;

	private readonly List<Turret> _dataList;

	public Dictionary<int, Turret> DataMap => _dataMap;

	public List<Turret> DataList => _dataList;

	public Turret this[int key] => _dataMap[key];

	public TbTurret(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, Turret>();
		_dataList = new List<Turret>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Turret turret = Turret.DeserializeTurret(_buf);
			_dataList.Add(turret);
			_dataMap.Add(turret.Id, turret);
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

	public Turret GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public Turret Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (Turret data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
