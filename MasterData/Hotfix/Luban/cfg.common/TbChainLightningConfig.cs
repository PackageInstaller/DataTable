using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbChainLightningConfig : BaseTable
{
	private readonly Dictionary<int, ChainLightningConfig> _dataMap;

	private readonly List<ChainLightningConfig> _dataList;

	public Dictionary<int, ChainLightningConfig> DataMap => _dataMap;

	public List<ChainLightningConfig> DataList => _dataList;

	public ChainLightningConfig this[int key] => _dataMap[key];

	public TbChainLightningConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ChainLightningConfig>();
		_dataList = new List<ChainLightningConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ChainLightningConfig chainLightningConfig = ChainLightningConfig.DeserializeChainLightningConfig(_buf);
			_dataList.Add(chainLightningConfig);
			_dataMap.Add(chainLightningConfig.Id, chainLightningConfig);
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

	public ChainLightningConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ChainLightningConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ChainLightningConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
