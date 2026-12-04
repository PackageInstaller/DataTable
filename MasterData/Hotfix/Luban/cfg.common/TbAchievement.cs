using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAchievement : BaseTable
{
	private readonly Dictionary<int, Achievement> _dataMap;

	private readonly List<Achievement> _dataList;

	public Dictionary<int, Achievement> DataMap => _dataMap;

	public List<Achievement> DataList => _dataList;

	public Achievement this[int key] => _dataMap[key];

	public TbAchievement(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, Achievement>();
		_dataList = new List<Achievement>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Achievement achievement = Achievement.DeserializeAchievement(_buf);
			_dataList.Add(achievement);
			_dataMap.Add(achievement.Id, achievement);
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

	public Achievement GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public Achievement Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (Achievement data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
