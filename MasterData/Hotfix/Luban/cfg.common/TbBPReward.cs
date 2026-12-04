using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbBPReward : BaseTable
{
	private readonly List<BPReward> _dataList;

	private Dictionary<(int, int), BPReward> _dataMapUnion;

	public List<BPReward> DataList => _dataList;

	public TbBPReward(ByteBuf _buf)
	{
		_dataList = new List<BPReward>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			BPReward item = BPReward.DeserializeBPReward(_buf);
			_dataList.Add(item);
		}
		_dataMapUnion = new Dictionary<(int, int), BPReward>();
		foreach (BPReward data in _dataList)
		{
			_dataMapUnion.Add((data.BPId, data.Level), data);
		}
	}

	public BPReward Get(int BPId, int Level)
	{
		if (!_dataMapUnion.TryGetValue((BPId, Level), out var value))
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
		foreach (BPReward data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
