using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPhysicsMaterialEffectConfig : BaseTable
{
	private readonly Dictionary<int, PhysicsMaterialEffect> _dataMap;

	private readonly List<PhysicsMaterialEffect> _dataList;

	public Dictionary<int, PhysicsMaterialEffect> DataMap => _dataMap;

	public List<PhysicsMaterialEffect> DataList => _dataList;

	public PhysicsMaterialEffect this[int key] => _dataMap[key];

	public TbPhysicsMaterialEffectConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, PhysicsMaterialEffect>();
		_dataList = new List<PhysicsMaterialEffect>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PhysicsMaterialEffect physicsMaterialEffect = PhysicsMaterialEffect.DeserializePhysicsMaterialEffect(_buf);
			_dataList.Add(physicsMaterialEffect);
			_dataMap.Add(physicsMaterialEffect.Id, physicsMaterialEffect);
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

	public PhysicsMaterialEffect GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public PhysicsMaterialEffect Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (PhysicsMaterialEffect data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
