using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbBanPickConfig : BaseTable
{
	private readonly Dictionary<int, BanPickConfig> _dataMap;

	private readonly List<BanPickConfig> _dataList;

	public Dictionary<int, BanPickConfig> DataMap => _dataMap;

	public List<BanPickConfig> DataList => _dataList;

	public BanPickConfig this[int key] => _dataMap[key];

	public TbBanPickConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, BanPickConfig>();
		_dataList = new List<BanPickConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			BanPickConfig banPickConfig = BanPickConfig.DeserializeBanPickConfig(_buf);
			_dataList.Add(banPickConfig);
			_dataMap.Add(banPickConfig.Id, banPickConfig);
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

	public BanPickConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public BanPickConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (BanPickConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
