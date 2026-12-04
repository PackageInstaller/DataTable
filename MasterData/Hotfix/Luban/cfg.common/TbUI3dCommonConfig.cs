using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbUI3dCommonConfig : BaseTable
{
	private readonly Dictionary<int, UI3dCommonConfig> _dataMap;

	private readonly List<UI3dCommonConfig> _dataList;

	public Dictionary<int, UI3dCommonConfig> DataMap => _dataMap;

	public List<UI3dCommonConfig> DataList => _dataList;

	public UI3dCommonConfig this[int key] => _dataMap[key];

	public TbUI3dCommonConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, UI3dCommonConfig>();
		_dataList = new List<UI3dCommonConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			UI3dCommonConfig uI3dCommonConfig = UI3dCommonConfig.DeserializeUI3dCommonConfig(_buf);
			_dataList.Add(uI3dCommonConfig);
			_dataMap.Add(uI3dCommonConfig.ID, uI3dCommonConfig);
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

	public UI3dCommonConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public UI3dCommonConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (UI3dCommonConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
