using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbFormationCamera : BaseTable
{
	private readonly Dictionary<int, FormationCamera> _dataMap;

	private readonly List<FormationCamera> _dataList;

	public Dictionary<int, FormationCamera> DataMap => _dataMap;

	public List<FormationCamera> DataList => _dataList;

	public FormationCamera this[int key] => _dataMap[key];

	public TbFormationCamera(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, FormationCamera>();
		_dataList = new List<FormationCamera>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			FormationCamera formationCamera = FormationCamera.DeserializeFormationCamera(_buf);
			_dataList.Add(formationCamera);
			_dataMap.Add(formationCamera.Id, formationCamera);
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

	public FormationCamera GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public FormationCamera Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (FormationCamera data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
