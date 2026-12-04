using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbGameModesConfig : BaseTable
{
	private readonly Dictionary<int, SceneGameModeConfig> _dataMap;

	private readonly List<SceneGameModeConfig> _dataList;

	public Dictionary<int, SceneGameModeConfig> DataMap => _dataMap;

	public List<SceneGameModeConfig> DataList => _dataList;

	public SceneGameModeConfig this[int key] => _dataMap[key];

	public TbGameModesConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SceneGameModeConfig>();
		_dataList = new List<SceneGameModeConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SceneGameModeConfig sceneGameModeConfig = SceneGameModeConfig.DeserializeSceneGameModeConfig(_buf);
			_dataList.Add(sceneGameModeConfig);
			_dataMap.Add(sceneGameModeConfig.IdMS, sceneGameModeConfig);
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

	public SceneGameModeConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SceneGameModeConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SceneGameModeConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
