using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbVariantTexture : BaseTable
{
	private readonly Dictionary<string, VariantTexture> _dataMap;

	private readonly List<VariantTexture> _dataList;

	public Dictionary<string, VariantTexture> DataMap => _dataMap;

	public List<VariantTexture> DataList => _dataList;

	public VariantTexture this[string key] => _dataMap[key];

	public TbVariantTexture(ByteBuf _buf)
	{
		_dataMap = new Dictionary<string, VariantTexture>();
		_dataList = new List<VariantTexture>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			VariantTexture variantTexture = VariantTexture.DeserializeVariantTexture(_buf);
			_dataList.Add(variantTexture);
			_dataMap.Add(variantTexture.SubareaId, variantTexture);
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

	public VariantTexture GetOrDefault(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public VariantTexture Get(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (VariantTexture data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
