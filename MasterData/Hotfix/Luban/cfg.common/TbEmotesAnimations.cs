using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbEmotesAnimations : BaseTable
{
	private readonly Dictionary<int, EmotesAnimations> _dataMap;

	private readonly List<EmotesAnimations> _dataList;

	public Dictionary<int, EmotesAnimations> DataMap => _dataMap;

	public List<EmotesAnimations> DataList => _dataList;

	public EmotesAnimations this[int key] => _dataMap[key];

	public TbEmotesAnimations(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, EmotesAnimations>();
		_dataList = new List<EmotesAnimations>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			EmotesAnimations emotesAnimations = EmotesAnimations.DeserializeEmotesAnimations(_buf);
			_dataList.Add(emotesAnimations);
			_dataMap.Add(emotesAnimations.Id, emotesAnimations);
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

	public EmotesAnimations GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public EmotesAnimations Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (EmotesAnimations data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
