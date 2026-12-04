using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbImageLocalization : BaseTable
{
	private readonly Dictionary<int, ImageLocalization> _dataMap;

	private readonly List<ImageLocalization> _dataList;

	public Dictionary<int, ImageLocalization> DataMap => _dataMap;

	public List<ImageLocalization> DataList => _dataList;

	public ImageLocalization this[int key] => _dataMap[key];

	public TbImageLocalization(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ImageLocalization>();
		_dataList = new List<ImageLocalization>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ImageLocalization imageLocalization = ImageLocalization.DeserializeImageLocalization(_buf);
			_dataList.Add(imageLocalization);
			_dataMap.Add(imageLocalization.Id, imageLocalization);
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

	public ImageLocalization GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ImageLocalization Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ImageLocalization data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
