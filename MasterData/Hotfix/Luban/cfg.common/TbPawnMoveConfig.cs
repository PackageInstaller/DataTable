using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPawnMoveConfig : BaseTable
{
	private readonly Dictionary<int, PawnMoveConfig> _dataMap;

	private readonly List<PawnMoveConfig> _dataList;

	public Dictionary<int, PawnMoveConfig> DataMap => _dataMap;

	public List<PawnMoveConfig> DataList => _dataList;

	public PawnMoveConfig this[int key] => _dataMap[key];

	public TbPawnMoveConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PawnMoveConfig>();
		_dataList = new List<PawnMoveConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PawnMoveConfig pawnMoveConfig = PawnMoveConfig.DeserializePawnMoveConfig(_buf);
			_dataList.Add(pawnMoveConfig);
			_dataMap.Add(pawnMoveConfig.ID, pawnMoveConfig);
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

	public PawnMoveConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PawnMoveConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PawnMoveConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
