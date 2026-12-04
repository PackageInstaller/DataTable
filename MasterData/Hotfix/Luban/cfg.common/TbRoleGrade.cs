using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbRoleGrade : BaseTable
{
	private readonly List<RoleGrade> _dataList;

	private Dictionary<(int, int), RoleGrade> _dataMapUnion;

	public List<RoleGrade> DataList => _dataList;

	public TbRoleGrade(ByteBuf _buf)
	{
		_dataList = new List<RoleGrade>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			RoleGrade item = RoleGrade.DeserializeRoleGrade(_buf);
			_dataList.Add(item);
		}
		_dataMapUnion = new Dictionary<(int, int), RoleGrade>();
		foreach (RoleGrade data in _dataList)
		{
			_dataMapUnion.Add((data.RoleId, data.Grade), data);
		}
	}

	public RoleGrade Get(int RoleId, int Grade)
	{
		if (!_dataMapUnion.TryGetValue((RoleId, Grade), out var value))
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
		foreach (RoleGrade data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
