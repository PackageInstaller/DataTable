using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMail : BaseTable
{
	private readonly Dictionary<int, Mail> _dataMap;

	private readonly List<Mail> _dataList;

	public Dictionary<int, Mail> DataMap => _dataMap;

	public List<Mail> DataList => _dataList;

	public Mail this[int key] => _dataMap[key];

	public TbMail(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, Mail>();
		_dataList = new List<Mail>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Mail mail = Mail.DeserializeMail(_buf);
			_dataList.Add(mail);
			_dataMap.Add(mail.Id, mail);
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

	public Mail GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public Mail Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (Mail data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
