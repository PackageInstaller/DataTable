using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbVariantTextureLibrary : BaseTable
{
	private readonly Dictionary<int, VariantTextureLibrary> _dataMap;

	private readonly List<VariantTextureLibrary> _dataList;

	public Dictionary<int, VariantTextureLibrary> DataMap => _dataMap;

	public List<VariantTextureLibrary> DataList => _dataList;

	public VariantTextureLibrary this[int key] => _dataMap[key];

	public TbVariantTextureLibrary(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, VariantTextureLibrary>();
		_dataList = new List<VariantTextureLibrary>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			VariantTextureLibrary variantTextureLibrary = VariantTextureLibrary.DeserializeVariantTextureLibrary(_buf);
			_dataList.Add(variantTextureLibrary);
			_dataMap.Add(variantTextureLibrary.Id, variantTextureLibrary);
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

	public VariantTextureLibrary GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public VariantTextureLibrary Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (VariantTextureLibrary data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
