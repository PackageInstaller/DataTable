using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbGuide : BaseTable
{
	private readonly List<Guide> _dataList;

	private Dictionary<(int, int), Guide> _dataMapUnion;

	public List<Guide> DataList => _dataList;

	public TbGuide(ByteBuf _buf)
	{
		_dataList = new List<Guide>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Guide item = Guide.DeserializeGuide(_buf);
			_dataList.Add(item);
		}
		_dataMapUnion = new Dictionary<(int, int), Guide>();
		foreach (Guide data in _dataList)
		{
			_dataMapUnion.Add((data.GroupId, data.TypeId), data);
		}
	}

	public Guide Get(int groupId, int typeId)
	{
		if (!_dataMapUnion.TryGetValue((groupId, typeId), out var value))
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
		foreach (Guide data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
