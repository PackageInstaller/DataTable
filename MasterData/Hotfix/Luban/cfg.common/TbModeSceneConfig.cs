using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbModeSceneConfig : BaseTable
{
	private readonly Dictionary<int, ModeSceneConfig> _dataMap;

	private readonly List<ModeSceneConfig> _dataList;

	public Dictionary<int, ModeSceneConfig> DataMap => _dataMap;

	public List<ModeSceneConfig> DataList => _dataList;

	public ModeSceneConfig this[int key] => _dataMap[key];

	public TbModeSceneConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ModeSceneConfig>();
		_dataList = new List<ModeSceneConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ModeSceneConfig modeSceneConfig = ModeSceneConfig.DeserializeModeSceneConfig(_buf);
			_dataList.Add(modeSceneConfig);
			_dataMap.Add(modeSceneConfig.Id, modeSceneConfig);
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

	public ModeSceneConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ModeSceneConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ModeSceneConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
