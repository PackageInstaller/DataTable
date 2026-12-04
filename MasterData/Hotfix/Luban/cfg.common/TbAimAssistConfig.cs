using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAimAssistConfig : BaseTable
{
	private readonly Dictionary<int, AimAssistConfig> _dataMap;

	private readonly List<AimAssistConfig> _dataList;

	public Dictionary<int, AimAssistConfig> DataMap => _dataMap;

	public List<AimAssistConfig> DataList => _dataList;

	public AimAssistConfig this[int key] => _dataMap[key];

	public TbAimAssistConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AimAssistConfig>();
		_dataList = new List<AimAssistConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AimAssistConfig aimAssistConfig = AimAssistConfig.DeserializeAimAssistConfig(_buf);
			_dataList.Add(aimAssistConfig);
			_dataMap.Add(aimAssistConfig.Id, aimAssistConfig);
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

	public AimAssistConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AimAssistConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AimAssistConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
