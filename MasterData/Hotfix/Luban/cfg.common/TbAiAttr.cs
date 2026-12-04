using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbAiAttr : BaseTable
{
	private readonly Dictionary<int, AiAttr> _dataMap;

	private readonly List<AiAttr> _dataList;

	public Dictionary<int, AiAttr> DataMap => _dataMap;

	public List<AiAttr> DataList => _dataList;

	public AiAttr this[int key] => _dataMap[key];

	public TbAiAttr(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, AiAttr>();
		_dataList = new List<AiAttr>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			AiAttr aiAttr = AiAttr.DeserializeAiAttr(_buf);
			_dataList.Add(aiAttr);
			_dataMap.Add(aiAttr.Id, aiAttr);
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

	public AiAttr GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public AiAttr Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (AiAttr data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
