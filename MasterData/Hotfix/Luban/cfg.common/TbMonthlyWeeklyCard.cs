using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbMonthlyWeeklyCard : BaseTable
{
	private readonly Dictionary<int, MonthlyWeeklyCard> _dataMap;

	private readonly List<MonthlyWeeklyCard> _dataList;

	public Dictionary<int, MonthlyWeeklyCard> DataMap => _dataMap;

	public List<MonthlyWeeklyCard> DataList => _dataList;

	public MonthlyWeeklyCard this[int key] => _dataMap[key];

	public TbMonthlyWeeklyCard(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, MonthlyWeeklyCard>();
		_dataList = new List<MonthlyWeeklyCard>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			MonthlyWeeklyCard monthlyWeeklyCard = MonthlyWeeklyCard.DeserializeMonthlyWeeklyCard(_buf);
			_dataList.Add(monthlyWeeklyCard);
			_dataMap.Add(monthlyWeeklyCard.Id, monthlyWeeklyCard);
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

	public MonthlyWeeklyCard GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public MonthlyWeeklyCard Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (MonthlyWeeklyCard data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
