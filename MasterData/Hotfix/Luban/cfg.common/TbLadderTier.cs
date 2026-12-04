using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLadderTier : BaseTable
{
	private readonly Dictionary<int, LadderTier> _dataMap;

	private readonly List<LadderTier> _dataList;

	public Dictionary<int, LadderTier> DataMap => _dataMap;

	public List<LadderTier> DataList => _dataList;

	public LadderTier this[int key] => _dataMap[key];

	public TbLadderTier(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LadderTier>();
		_dataList = new List<LadderTier>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LadderTier ladderTier = LadderTier.DeserializeLadderTier(_buf);
			_dataList.Add(ladderTier);
			_dataMap.Add(ladderTier.ID, ladderTier);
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

	public LadderTier GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LadderTier Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LadderTier data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
