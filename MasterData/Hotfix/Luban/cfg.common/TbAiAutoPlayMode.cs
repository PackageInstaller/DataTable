using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAiAutoPlayMode : BaseTable
{
	private readonly Dictionary<int, AiAutoPlayMode> _dataMap;

	private readonly List<AiAutoPlayMode> _dataList;

	public Dictionary<int, AiAutoPlayMode> DataMap => _dataMap;

	public List<AiAutoPlayMode> DataList => _dataList;

	public AiAutoPlayMode this[int key] => _dataMap[key];

	public TbAiAutoPlayMode(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AiAutoPlayMode>();
		_dataList = new List<AiAutoPlayMode>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AiAutoPlayMode aiAutoPlayMode = AiAutoPlayMode.DeserializeAiAutoPlayMode(_buf);
			_dataList.Add(aiAutoPlayMode);
			_dataMap.Add(aiAutoPlayMode.Id, aiAutoPlayMode);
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

	public AiAutoPlayMode GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AiAutoPlayMode Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AiAutoPlayMode data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
