using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSceneMoveCurveCfg : BaseTable
{
	private readonly Dictionary<int, SceneMoveCurveCfg> _dataMap;

	private readonly List<SceneMoveCurveCfg> _dataList;

	public Dictionary<int, SceneMoveCurveCfg> DataMap => _dataMap;

	public List<SceneMoveCurveCfg> DataList => _dataList;

	public SceneMoveCurveCfg this[int key] => _dataMap[key];

	public TbSceneMoveCurveCfg(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SceneMoveCurveCfg>();
		_dataList = new List<SceneMoveCurveCfg>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SceneMoveCurveCfg sceneMoveCurveCfg = SceneMoveCurveCfg.DeserializeSceneMoveCurveCfg(_buf);
			_dataList.Add(sceneMoveCurveCfg);
			_dataMap.Add(sceneMoveCurveCfg.Id, sceneMoveCurveCfg);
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

	public SceneMoveCurveCfg GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SceneMoveCurveCfg Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SceneMoveCurveCfg data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
