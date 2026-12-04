using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbSkinQualityLabel : BaseTable
{
	private readonly Dictionary<int, SkinQualityLabel> _dataMap;

	private readonly List<SkinQualityLabel> _dataList;

	public Dictionary<int, SkinQualityLabel> DataMap => _dataMap;

	public List<SkinQualityLabel> DataList => _dataList;

	public SkinQualityLabel this[int key] => _dataMap[key];

	public TbSkinQualityLabel(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SkinQualityLabel>();
		_dataList = new List<SkinQualityLabel>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SkinQualityLabel skinQualityLabel = SkinQualityLabel.DeserializeSkinQualityLabel(_buf);
			_dataList.Add(skinQualityLabel);
			_dataMap.Add(skinQualityLabel.Id, skinQualityLabel);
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

	public SkinQualityLabel GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SkinQualityLabel Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SkinQualityLabel data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
