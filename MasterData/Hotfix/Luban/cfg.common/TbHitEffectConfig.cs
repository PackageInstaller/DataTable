using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbHitEffectConfig : BaseTable
{
	private readonly Dictionary<int, HitEffectConfig> _dataMap;

	private readonly List<HitEffectConfig> _dataList;

	public Dictionary<int, HitEffectConfig> DataMap => _dataMap;

	public List<HitEffectConfig> DataList => _dataList;

	public HitEffectConfig this[int key] => _dataMap[key];

	public TbHitEffectConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, HitEffectConfig>();
		_dataList = new List<HitEffectConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			HitEffectConfig hitEffectConfig = HitEffectConfig.DeserializeHitEffectConfig(_buf);
			_dataList.Add(hitEffectConfig);
			_dataMap.Add(hitEffectConfig.Id, hitEffectConfig);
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

	public HitEffectConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public HitEffectConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (HitEffectConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
