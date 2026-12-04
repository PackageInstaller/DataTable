using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMoveConfigs : BaseTable
{
	private readonly Dictionary<int, MoveConfigs> _dataMap;

	private readonly List<MoveConfigs> _dataList;

	public Dictionary<int, MoveConfigs> DataMap => _dataMap;

	public List<MoveConfigs> DataList => _dataList;

	public MoveConfigs this[int key] => _dataMap[key];

	public TbMoveConfigs(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MoveConfigs>();
		_dataList = new List<MoveConfigs>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MoveConfigs moveConfigs = MoveConfigs.DeserializeMoveConfigs(_buf);
			_dataList.Add(moveConfigs);
			_dataMap.Add(moveConfigs.ID, moveConfigs);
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

	public MoveConfigs GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MoveConfigs Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MoveConfigs data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
