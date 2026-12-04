using System;
using UnityEngine;

public class DateTimeGeneralController : MonoBehaviour
{
	public DateTimeScrollPicker yearScroll;

	public DateTimeScrollPicker monthScroll;

	public DateTimeScrollPicker dayScroll;

	public DateTimeScrollPicker hourScroll;

	public DateTimeScrollPicker minuteScroll;

	public int startYear = 1949;

	public int endYear = -1;

	private int _selectedYear = DateTime.Now.Year;

	internal int SelectedYear
	{
		get
		{
			if (!(yearScroll != null))
			{
				return _selectedYear;
			}
			return startYear + yearScroll.currentItem;
		}
	}

	public bool rollingConfirmed
	{
		get
		{
			if ((yearScroll == null || yearScroll.rollingConfirmed) && (monthScroll == null || monthScroll.rollingConfirmed) && (dayScroll == null || dayScroll.rollingConfirmed) && (hourScroll == null || hourScroll.rollingConfirmed))
			{
				if (!(minuteScroll == null))
				{
					return minuteScroll.rollingConfirmed;
				}
				return true;
			}
			return false;
		}
	}

	public void SetTime(int year, int month, int day, int hour, int minute)
	{
		if (yearScroll != null)
		{
			int max = ((endYear == -1) ? DateTime.Now.Year : endYear);
			year = Math.Clamp(year, startYear, max);
			yearScroll.SetInitialTargetedItem(year - startYear);
		}
		_selectedYear = year;
		if (monthScroll != null)
		{
			month = Math.Clamp(month, 1, 12);
			monthScroll.SetInitialTargetedItem(month - 1);
		}
		if (dayScroll != null)
		{
			day = Math.Clamp(day, 1, DateTime.DaysInMonth(year, month));
			dayScroll.UpdateDayList(month - 1, year);
			dayScroll.SetInitialTargetedItem(day - 1);
		}
		if (hourScroll != null)
		{
			hour = Math.Clamp(hour, 0, 23);
			hourScroll.SetInitialTargetedItem(hour);
		}
		if (minuteScroll != null)
		{
			minute = Math.Clamp(minute, 0, 59);
			minuteScroll.SetInitialTargetedItem(minute);
		}
	}

	public DateTime GetDateTime()
	{
		DateTime now = DateTime.Now;
		return GetDateTime(now.Year, now.Month, now.Day, 0, 0);
	}

	public DateTime GetDateTime(int fixedYear)
	{
		DateTime now = DateTime.Now;
		return GetDateTime(fixedYear, now.Month, now.Day, 0, 0);
	}

	public DateTime GetDateTime(int defaultYear, int defaultMonth, int defaultDay, int defaultHour, int defaultMinute)
	{
		int year = defaultYear;
		int month = defaultMonth;
		int value = defaultDay;
		int hour = defaultHour;
		int minute = defaultMinute;
		if (yearScroll != null)
		{
			year = yearScroll.currentItem + startYear;
		}
		if (monthScroll != null)
		{
			month = monthScroll.currentItem + 1;
		}
		if (dayScroll != null)
		{
			value = dayScroll.currentItem + 1;
		}
		if (hourScroll != null)
		{
			hour = hourScroll.currentItem;
		}
		if (minuteScroll != null)
		{
			minute = minuteScroll.currentItem;
		}
		value = Math.Clamp(value, 1, DateTime.DaysInMonth(year, month));
		return new DateTime(year, month, value, hour, minute, 0);
	}
}
