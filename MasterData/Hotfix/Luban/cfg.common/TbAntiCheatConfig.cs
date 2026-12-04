using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAntiCheatConfig : BaseTable
{
	private readonly Dictionary<int, AntiCheatConfig> _dataMap;

	private readonly List<AntiCheatConfig> _dataList;

	public Dictionary<int, AntiCheatConfig> DataMap => _dataMap;

	public List<AntiCheatConfig> DataList => _dataList;

	public AntiCheatConfig this[int key] => _dataMap[key];

	public TbAntiCheatConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AntiCheatConfig>();
		_dataList = new List<AntiCheatConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AntiCheatConfig antiCheatConfig = AntiCheatConfig.DeserializeAntiCheatConfig(_buf);
			_dataList.Add(antiCheatConfig);
			_dataMap.Add(antiCheatConfig.Id, antiCheatConfig);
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

	public AntiCheatConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AntiCheatConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AntiCheatConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
