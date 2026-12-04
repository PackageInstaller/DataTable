using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbLanguage : BaseTable
{
	private readonly Dictionary<int, Language> _dataMap;

	private readonly List<Language> _dataList;

	public Dictionary<int, Language> DataMap => _dataMap;

	public List<Language> DataList => _dataList;

	public Language this[int key] => _dataMap[key];

	public TbLanguage(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, Language>();
		_dataList = new List<Language>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			Language language = Language.DeserializeLanguage(_buf);
			_dataList.Add(language);
			_dataMap.Add(language.Id, language);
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

	public Language GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public Language Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (Language data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
