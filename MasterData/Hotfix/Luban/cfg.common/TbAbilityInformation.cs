using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAbilityInformation : BaseTable
{
	private readonly List<AbilityInformation> _dataList;

	private Dictionary<(int, int), AbilityInformation> _dataMapUnion;

	public List<AbilityInformation> DataList => _dataList;

	public TbAbilityInformation(ByteBuf _buf)
	{
		_dataList = new List<AbilityInformation>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AbilityInformation item = AbilityInformation.DeserializeAbilityInformation(_buf);
			_dataList.Add(item);
		}
		_dataMapUnion = new Dictionary<(int, int), AbilityInformation>();
		foreach (AbilityInformation data in _dataList)
		{
			_dataMapUnion.Add((data.Id, data.Level), data);
		}
	}

	public AbilityInformation Get(int id, int level)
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
		foreach (AbilityInformation data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
