using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TBModeLevelExp : BaseTable
{
	private readonly Dictionary<int, ModeLevelExp> _dataMap;

	private readonly List<ModeLevelExp> _dataList;

	public Dictionary<int, ModeLevelExp> DataMap => _dataMap;

	public List<ModeLevelExp> DataList => _dataList;

	public ModeLevelExp this[int key] => _dataMap[key];

	public TBModeLevelExp(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ModeLevelExp>();
		_dataList = new List<ModeLevelExp>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ModeLevelExp modeLevelExp = ModeLevelExp.DeserializeModeLevelExp(_buf);
			_dataList.Add(modeLevelExp);
			_dataMap.Add(modeLevelExp.Id, modeLevelExp);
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

	public ModeLevelExp GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ModeLevelExp Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ModeLevelExp data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
