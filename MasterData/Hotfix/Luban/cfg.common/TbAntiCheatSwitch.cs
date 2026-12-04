using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAntiCheatSwitch : BaseTable
{
	private readonly Dictionary<int, AntiCheatSwitch> _dataMap;

	private readonly List<AntiCheatSwitch> _dataList;

	public Dictionary<int, AntiCheatSwitch> DataMap => _dataMap;

	public List<AntiCheatSwitch> DataList => _dataList;

	public AntiCheatSwitch this[int key] => _dataMap[key];

	public TbAntiCheatSwitch(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AntiCheatSwitch>();
		_dataList = new List<AntiCheatSwitch>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AntiCheatSwitch antiCheatSwitch = AntiCheatSwitch.DeserializeAntiCheatSwitch(_buf);
			_dataList.Add(antiCheatSwitch);
			_dataMap.Add(antiCheatSwitch.Id, antiCheatSwitch);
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

	public AntiCheatSwitch GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AntiCheatSwitch Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AntiCheatSwitch data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
