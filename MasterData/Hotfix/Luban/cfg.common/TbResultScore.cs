using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbResultScore : BaseTable
{
	private readonly Dictionary<int, ResultScore> _dataMap;

	private readonly List<ResultScore> _dataList;

	public Dictionary<int, ResultScore> DataMap => _dataMap;

	public List<ResultScore> DataList => _dataList;

	public ResultScore this[int key] => _dataMap[key];

	public TbResultScore(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ResultScore>();
		_dataList = new List<ResultScore>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ResultScore resultScore = ResultScore.DeserializeResultScore(_buf);
			_dataList.Add(resultScore);
			_dataMap.Add(resultScore.Id, resultScore);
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

	public ResultScore GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ResultScore Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ResultScore data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
