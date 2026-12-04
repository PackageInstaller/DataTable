using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMonsterEffect : BaseTable
{
	private readonly List<MonsterEffect> _dataList;

	private Dictionary<(int, int), MonsterEffect> _dataMapUnion;

	public List<MonsterEffect> DataList => _dataList;

	public TbMonsterEffect(ByteBuf _buf)
	{
		_dataList = new List<MonsterEffect>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MonsterEffect item = MonsterEffect.DeserializeMonsterEffect(_buf);
			_dataList.Add(item);
		}
		_dataMapUnion = new Dictionary<(int, int), MonsterEffect>();
		foreach (MonsterEffect data in _dataList)
		{
			_dataMapUnion.Add((data.Id, data.State), data);
		}
	}

	public MonsterEffect Get(int id, int state)
	{
		if (!_dataMapUnion.TryGetValue((id, state), out var value))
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
		foreach (MonsterEffect data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
