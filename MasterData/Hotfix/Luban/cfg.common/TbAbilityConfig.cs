using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAbilityConfig : BaseTable
{
	private readonly List<AbilityConfig> _dataList;

	private Dictionary<(int, int), AbilityConfig> _dataMapUnion;

	public List<AbilityConfig> DataList => _dataList;

	public TbAbilityConfig(ByteBuf _buf)
	{
		_dataList = new List<AbilityConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AbilityConfig item = AbilityConfig.DeserializeAbilityConfig(_buf);
			_dataList.Add(item);
		}
		_dataMapUnion = new Dictionary<(int, int), AbilityConfig>();
		foreach (AbilityConfig data in _dataList)
		{
			_dataMapUnion.Add((data.Id, data.Level), data);
		}
	}

	public AbilityConfig Get(int id, int level)
	{
		if (!_dataMapUnion.TryGetValue((id, level), out var value))
		{
			return null;
		}
		return value;
	}

	public void Release()
	{
		if (_dataList != null)
		{
			_dataList.Clear();
		}
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AbilityConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
