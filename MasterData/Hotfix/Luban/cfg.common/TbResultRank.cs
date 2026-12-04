using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbResultRank : BaseTable
{
	private readonly List<ResultRank> _dataList;

	private Dictionary<(int, int), ResultRank> _dataMapUnion;

	public List<ResultRank> DataList => _dataList;

	public TbResultRank(ByteBuf _buf)
	{
		_dataList = new List<ResultRank>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ResultRank item = ResultRank.DeserializeResultRank(_buf);
			_dataList.Add(item);
		}
		_dataMapUnion = new Dictionary<(int, int), ResultRank>();
		foreach (ResultRank data in _dataList)
		{
			_dataMapUnion.Add((data.MatchSCID, data.Ranking), data);
		}
	}

	public ResultRank Get(int MatchSCID, int Ranking)
	{
		if (!_dataMapUnion.TryGetValue((MatchSCID, Ranking), out var value))
		{
			return null;
		}
		return value;
	}

	public void Release()
	{
		if (_dataList != null)
		{
			_dataList.Clear();
		}
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ResultRank data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
