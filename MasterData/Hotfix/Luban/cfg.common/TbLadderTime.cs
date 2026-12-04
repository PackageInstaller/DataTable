using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLadderTime : BaseTable
{
	private readonly Dictionary<int, LadderTime> _dataMap;

	private readonly List<LadderTime> _dataList;

	public Dictionary<int, LadderTime> DataMap => _dataMap;

	public List<LadderTime> DataList => _dataList;

	public LadderTime this[int key] => _dataMap[key];

	public TbLadderTime(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LadderTime>();
		_dataList = new List<LadderTime>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LadderTime ladderTime = LadderTime.DeserializeLadderTime(_buf);
			_dataList.Add(ladderTime);
			_dataMap.Add(ladderTime.ID, ladderTime);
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

	public LadderTime GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LadderTime Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LadderTime data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
