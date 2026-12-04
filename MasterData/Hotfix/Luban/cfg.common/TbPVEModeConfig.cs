using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbPVEModeConfig : BaseTable
{
	private readonly List<PVEModeConfig> _dataList;

	private Dictionary<(int, int), PVEModeConfig> _dataMapUnion;

	public List<PVEModeConfig> DataList => _dataList;

	public TbPVEModeConfig(ByteBuf _buf)
	{
		_dataList = new List<PVEModeConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			PVEModeConfig item = PVEModeConfig.DeserializePVEModeConfig(_buf);
			_dataList.Add(item);
		}
		_dataMapUnion = new Dictionary<(int, int), PVEModeConfig>();
		foreach (PVEModeConfig data in _dataList)
		{
			_dataMapUnion.Add((data.IdMS, data.GroupID), data);
		}
	}

	public PVEModeConfig Get(int idMS, int groupID)
	{
		if (!_dataMapUnion.TryGetValue((idMS, groupID), out var value))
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
		foreach (PVEModeConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
