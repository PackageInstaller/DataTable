using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbRoleCameraEffectConfig : BaseTable
{
	private readonly Dictionary<int, RoleCameraEffectConfig> _dataMap;

	private readonly List<RoleCameraEffectConfig> _dataList;

	public Dictionary<int, RoleCameraEffectConfig> DataMap => _dataMap;

	public List<RoleCameraEffectConfig> DataList => _dataList;

	public RoleCameraEffectConfig this[int key] => _dataMap[key];

	public TbRoleCameraEffectConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, RoleCameraEffectConfig>();
		_dataList = new List<RoleCameraEffectConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			RoleCameraEffectConfig roleCameraEffectConfig = RoleCameraEffectConfig.DeserializeRoleCameraEffectConfig(_buf);
			_dataList.Add(roleCameraEffectConfig);
			_dataMap.Add(roleCameraEffectConfig.Id, roleCameraEffectConfig);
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

	public RoleCameraEffectConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public RoleCameraEffectConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (RoleCameraEffectConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
