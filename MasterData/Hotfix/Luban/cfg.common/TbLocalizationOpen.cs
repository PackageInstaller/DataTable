using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbLocalizationOpen : BaseTable
{
	private readonly List<LocalizationOpen> _dataList;

	private Dictionary<int, LocalizationOpen> _dataMap_languageId;

	private Dictionary<string, LocalizationOpen> _dataMap_languageName;

	public List<LocalizationOpen> DataList => _dataList;

	public TbLocalizationOpen(ByteBuf _buf)
	{
		_dataList = new List<LocalizationOpen>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			LocalizationOpen item = LocalizationOpen.DeserializeLocalizationOpen(_buf);
			_dataList.Add(item);
		}
		_dataMap_languageId = new Dictionary<int, LocalizationOpen>();
		_dataMap_languageName = new Dictionary<string, LocalizationOpen>();
		foreach (LocalizationOpen data in _dataList)
		{
			_dataMap_languageId.Add(data.LanguageId, data);
			_dataMap_languageName.Add(data.LanguageName, data);
		}
	}

	public LocalizationOpen GetByLanguageId(int key)
	{
		if (!_dataMap_languageId.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public LocalizationOpen GetByLanguageName(string key)
	{
		if (!_dataMap_languageName.TryGetValue(key, out var value))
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
		foreach (LocalizationOpen data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
