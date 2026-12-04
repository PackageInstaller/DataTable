using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLightEffectConfig : BaseTable
{
	private readonly Dictionary<int, LightEffectConfig> _dataMap;

	private readonly List<LightEffectConfig> _dataList;

	public Dictionary<int, LightEffectConfig> DataMap => _dataMap;

	public List<LightEffectConfig> DataList => _dataList;

	public LightEffectConfig this[int key] => _dataMap[key];

	public TbLightEffectConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LightEffectConfig>();
		_dataList = new List<LightEffectConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LightEffectConfig lightEffectConfig = LightEffectConfig.DeserializeLightEffectConfig(_buf);
			_dataList.Add(lightEffectConfig);
			_dataMap.Add(lightEffectConfig.Id, lightEffectConfig);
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

	public LightEffectConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LightEffectConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LightEffectConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
