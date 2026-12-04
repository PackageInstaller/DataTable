using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbdialogueConfig : BaseTable
{
	private readonly List<dialogueConfig> _dataList;

	private Dictionary<(int, int), dialogueConfig> _dataMapUnion;

	public List<dialogueConfig> DataList => _dataList;

	public TbdialogueConfig(ByteBuf _buf)
	{
		_dataList = new List<dialogueConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			dialogueConfig item = dialogueConfig.DeserializedialogueConfig(_buf);
			_dataList.Add(item);
		}
		_dataMapUnion = new Dictionary<(int, int), dialogueConfig>();
		foreach (dialogueConfig data in _dataList)
		{
			_dataMapUnion.Add((data.Id, data.Group), data);
		}
	}

	public dialogueConfig Get(int id, int group)
	{
		if (!_dataMapUnion.TryGetValue((id, group), out var value))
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
		foreach (dialogueConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
