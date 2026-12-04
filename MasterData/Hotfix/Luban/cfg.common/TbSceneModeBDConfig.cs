using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSceneModeBDConfig : BaseTable
{
	private readonly Dictionary<int, SceneModeBDConfig> _dataMap;

	private readonly List<SceneModeBDConfig> _dataList;

	public Dictionary<int, SceneModeBDConfig> DataMap => _dataMap;

	public List<SceneModeBDConfig> DataList => _dataList;

	public SceneModeBDConfig this[int key] => _dataMap[key];

	public TbSceneModeBDConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SceneModeBDConfig>();
		_dataList = new List<SceneModeBDConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SceneModeBDConfig sceneModeBDConfig = SceneModeBDConfig.DeserializeSceneModeBDConfig(_buf);
			_dataList.Add(sceneModeBDConfig);
			_dataMap.Add(sceneModeBDConfig.Id, sceneModeBDConfig);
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

	public SceneModeBDConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SceneModeBDConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SceneModeBDConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
