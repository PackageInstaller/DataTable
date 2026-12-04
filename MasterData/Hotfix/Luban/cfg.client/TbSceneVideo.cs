using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbSceneVideo : BaseTable
{
	private readonly Dictionary<int, SceneVideo> _dataMap;

	private readonly List<SceneVideo> _dataList;

	public Dictionary<int, SceneVideo> DataMap => _dataMap;

	public List<SceneVideo> DataList => _dataList;

	public SceneVideo this[int key] => _dataMap[key];

	public TbSceneVideo(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SceneVideo>();
		_dataList = new List<SceneVideo>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SceneVideo sceneVideo = SceneVideo.DeserializeSceneVideo(_buf);
			_dataList.Add(sceneVideo);
			_dataMap.Add(sceneVideo.Id, sceneVideo);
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

	public SceneVideo GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SceneVideo Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SceneVideo data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
