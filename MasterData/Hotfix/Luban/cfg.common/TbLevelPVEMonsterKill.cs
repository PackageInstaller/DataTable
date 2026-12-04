using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLevelPVEMonsterKill : BaseTable
{
	private readonly Dictionary<int, LevelPVEMonsterKill> _dataMap;

	private readonly List<LevelPVEMonsterKill> _dataList;

	public Dictionary<int, LevelPVEMonsterKill> DataMap => _dataMap;

	public List<LevelPVEMonsterKill> DataList => _dataList;

	public LevelPVEMonsterKill this[int key] => _dataMap[key];

	public TbLevelPVEMonsterKill(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, LevelPVEMonsterKill>();
		_dataList = new List<LevelPVEMonsterKill>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LevelPVEMonsterKill levelPVEMonsterKill = LevelPVEMonsterKill.DeserializeLevelPVEMonsterKill(_buf);
			_dataList.Add(levelPVEMonsterKill);
			_dataMap.Add(levelPVEMonsterKill.MapId, levelPVEMonsterKill);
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

	public LevelPVEMonsterKill GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LevelPVEMonsterKill Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (LevelPVEMonsterKill data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
