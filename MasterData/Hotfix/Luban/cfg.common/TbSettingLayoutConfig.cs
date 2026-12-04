using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSettingLayoutConfig : BaseTable
{
	private readonly List<SettingLayoutConfig> _dataList;

	private Dictionary<(string, int), SettingLayoutConfig> _dataMapUnion;

	public List<SettingLayoutConfig> DataList => _dataList;

	public TbSettingLayoutConfig(ByteBuf _buf)
	{
		_dataList = new List<SettingLayoutConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SettingLayoutConfig item = SettingLayoutConfig.DeserializeSettingLayoutConfig(_buf);
			_dataList.Add(item);
		}
		_dataMapUnion = new Dictionary<(string, int), SettingLayoutConfig>();
		foreach (SettingLayoutConfig data in _dataList)
		{
			_dataMapUnion.Add((data.UIControlType, data.GroupId), data);
		}
	}

	public SettingLayoutConfig Get(string UIControlType, int GroupId)
	{
		if (!_dataMapUnion.TryGetValue((UIControlType, GroupId), out var value))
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
		foreach (SettingLayoutConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
