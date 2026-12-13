using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

[Serializable]
[RequireComponent(typeof(HorizontalLayoutGroup))]
public class FrequentChangeText : MonoBehaviour
{
	public enum NumberFormatType
	{
		None,
		Seperated,
		WithExt
	}

	[Flags]
	public enum TimeFormat
	{
		None = 0,
		Date = 1,
		Time = 2,
		DateAndTime = Date | Time,
		ShortDate = 5,
		ShortDateTime = 7,
		TimeSpan = 8,
		MinuteSecond = 0xC
	}

	public enum PreMark
	{
		None = 0,
		LessThan = -1,
		MoreThan = 1,
		Plus = 2
	}

	public Font m_font;

	public FontStyle m_fontStyle;

	public int m_fontSize = 20;

	public TextAnchor m_alignment = TextAnchor.MiddleLeft;

	public Color m_color = Color.white;

	public NumberFormatType m_formatType;

	public TimeFormat m_dateTimeFormat;

	public int m_decPlace = 4;

	public double m_numberValue;

	public bool m_use64Bit = true;

	public string m_unitName;

	public PreMark m_premark;

	private HorizontalLayoutGroup m_horGroup;

	private readonly List<Text> m_charList = new List<Text>();

	private static readonly string[] m_number = new string[24]
	{
		"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
		".", "-", ",", "k", "M", "G", "T", ":", "/", " ",
		"d", "<", ">", "+"
	};

	private static readonly DateTime m_zeroDate = DateTime.Parse("1970-01-01");

	private double m_lowestDeviation = 0.0001;

	private bool m_isDivNumber;

	private int m_upNumber;

	private int m_downNumber;

	private int m_extPlaceCount;

	public double NumberValue
	{
		get
		{
			return m_numberValue;
		}
		set
		{
			if (Math.Abs(value - m_numberValue) >= Math.Pow(10.0, -DecPlace))
			{
				OnChanged(value);
			}
			m_numberValue = value;
		}
	}

	public long IntValue
	{
		get
		{
			return (long)m_numberValue;
		}
		set
		{
			DecPlace = 0;
			if (value != (long)m_numberValue)
			{
				OnChanged(value);
			}
			m_numberValue = value;
		}
	}

	public Font Font
	{
		get
		{
			return m_font;
		}
		set
		{
			bool flag = value != m_font;
			m_font = value;
			if (flag)
			{
				SetFont();
			}
		}
	}

	public FontStyle FontStyle
	{
		get
		{
			return m_fontStyle;
		}
		set
		{
			bool flag = value != m_fontStyle;
			m_fontStyle = value;
			if (flag)
			{
				SetFont();
			}
		}
	}

	public int FontSize
	{
		get
		{
			return m_fontSize;
		}
		set
		{
			bool flag = value != m_fontSize;
			m_fontSize = value;
			if (flag)
			{
				SetFont();
			}
		}
	}

	public TextAnchor Alignment
	{
		get
		{
			return m_alignment;
		}
		set
		{
			bool flag = value != m_alignment;
			m_alignment = value;
			if (flag)
			{
				GetHorizontalGroup().childAlignment = Alignment;
			}
		}
	}

	public NumberFormatType FormatType
	{
		get
		{
			return m_formatType;
		}
		set
		{
			bool flag = value != m_formatType;
			m_formatType = value;
			if (flag)
			{
				OnChanged(NumberValue);
			}
		}
	}

	public int DecPlace
	{
		get
		{
			return m_decPlace;
		}
		set
		{
			bool flag = value != m_decPlace;
			m_decPlace = value;
			if (flag)
			{
				m_lowestDeviation = Math.Pow(10.0, -DecPlace) * 0.5;
				OnChanged(NumberValue);
			}
		}
	}

	public Color Color
	{
		get
		{
			return m_color;
		}
		set
		{
			bool flag = value != m_color;
			m_color = value;
			if (flag)
			{
				SetFont();
			}
		}
	}

	public bool Use64Bit
	{
		get
		{
			return m_use64Bit;
		}
		set
		{
			bool flag = value != m_use64Bit;
			m_use64Bit = value;
			if (flag)
			{
				OnChanged(NumberValue);
			}
		}
	}

	public string UnitName
	{
		get
		{
			return m_unitName;
		}
		set
		{
			bool flag = value != m_unitName;
			m_unitName = value;
			if (flag)
			{
				OnChanged(NumberValue);
			}
		}
	}

	public TimeFormat DateTimeFormat
	{
		get
		{
			return m_dateTimeFormat;
		}
		set
		{
			m_dateTimeFormat = value;
			if (m_dateTimeFormat != TimeFormat.None)
			{
				FormatType = NumberFormatType.None;
				DecPlace = 0;
				Use64Bit = true;
				UnitName = null;
				OnChanged(NumberValue);
			}
		}
	}

	public PreMark Premark
	{
		get
		{
			return m_premark;
		}
		set
		{
			bool flag = value != m_premark;
			m_premark = value;
			if (flag)
			{
				OnChanged(NumberValue);
			}
		}
	}

	private HorizontalLayoutGroup GetHorizontalGroup()
	{
		if (null == m_horGroup)
		{
			m_horGroup = GetComponent<HorizontalLayoutGroup>();
			m_horGroup.childAlignment = Alignment;
			m_horGroup.childControlWidth = true;
			m_horGroup.childControlHeight = true;
			m_horGroup.childForceExpandWidth = false;
			m_horGroup.childForceExpandHeight = false;
		}
		return m_horGroup;
	}

	private void OnChanged(double _1)
	{
		if (DateTimeFormat != TimeFormat.None)
		{
			OnChangedTime((long)_1);
			return;
		}
		int _2 = 0;
		switch (Premark)
		{
		case PreMark.LessThan:
			SetCharAt(21, _2++);
			break;
		case PreMark.MoreThan:
			SetCharAt(22, _2++);
			break;
		case PreMark.Plus:
			SetCharAt(23, _2++);
			break;
		}
		CalculateChars(_1, ref _2);
		if (!string.IsNullOrEmpty(UnitName))
		{
			SetUnitName(UnitName, _2++);
		}
		m_isDivNumber = false;
		RecycleUnused(_2);
	}

	private void OnSetDivNumber(int _1, int _1)
	{
		m_decPlace = 0;
		int _2 = 0;
		CalculateChars(_1, ref _2);
		SetCharAt(18, _2++);
		CalculateChars(_1, ref _2);
		m_isDivNumber = true;
		m_upNumber = _1;
		m_downNumber = _1;
		RecycleUnused(_2);
	}

	private void OnChangedTime(long _1)
	{
		if ((DateTimeFormat & TimeFormat.TimeSpan) == TimeFormat.TimeSpan)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(_1);
			OnChangedTime(timeSpan);
		}
		else
		{
			DateTime dateTime = (m_zeroDate + TimeSpan.FromSeconds(_1)).ToLocalTime();
			OnChangedTime(dateTime);
		}
	}

	private void OnChangedTime(DateTime _1)
	{
		int num = 0;
		bool flag = (DateTimeFormat & (TimeFormat)4) == (TimeFormat)4;
		bool flag2 = (DateTimeFormat & TimeFormat.Date) == TimeFormat.Date;
		bool flag3 = (DateTimeFormat & TimeFormat.Time) == TimeFormat.Time;
		if (flag2)
		{
			if (!flag)
			{
				int year = _1.Year;
				int num2 = (int)Math.Floor((float)year * 0.001f);
				SetCharAt(num2, num++);
				year -= num2 * 1000;
				num2 = (int)Math.Floor((float)year * 0.01f);
				SetCharAt(num2, num++);
				year -= num2 * 100;
				num2 = (int)Math.Floor((float)year * 0.1f);
				SetCharAt(num2, num++);
				year -= num2 * 10;
				SetCharAt(year, num++);
				SetCharAt(11, num++);
				int month = _1.Month;
				SetCharAt((int)Math.Floor((float)month * 0.1f), num++);
				SetCharAt(month % 10, num++);
				SetCharAt(11, num++);
				int day = _1.Day;
				SetCharAt((int)Math.Floor((float)day * 0.1f), num++);
				SetCharAt(day % 10, num++);
			}
			else
			{
				int day2 = _1.Day;
				if (day2 >= 10)
				{
					SetCharAt((int)Math.Floor((float)day2 * 0.1f), num++);
				}
				SetCharAt(day2 % 10, num++);
				SetCharAt(18, num++);
				int month2 = _1.Month;
				if (month2 >= 10)
				{
					SetCharAt((int)Math.Floor((float)month2 * 0.1f), num++);
				}
				SetCharAt(month2 % 10, num++);
			}
		}
		if (flag3)
		{
			if (flag2)
			{
				SetCharAt(19, num++);
			}
			int hour = _1.Hour;
			SetCharAt((int)Math.Floor((float)hour * 0.1f), num++);
			SetCharAt(hour % 10, num++);
			SetCharAt(17, num++);
			int minute = _1.Minute;
			SetCharAt((int)Math.Floor((float)minute * 0.1f), num++);
			SetCharAt(minute % 10, num++);
			SetCharAt(17, num++);
			int second = _1.Second;
			SetCharAt((int)Math.Floor((float)second * 0.1f), num++);
			SetCharAt(second % 10, num++);
		}
		m_isDivNumber = false;
		RecycleUnused(num);
	}

	private void OnChangedTime(TimeSpan _1)
	{
		int num = 0;
		if (DateTimeFormat != TimeFormat.MinuteSecond)
		{
			int days = _1.Days;
			if (days > 0)
			{
				if (days >= 10)
				{
					SetCharAt((int)Math.Floor((float)days * 0.1f), num++);
				}
				SetCharAt(days % 10, num++);
				SetCharAt(20, num++);
				SetCharAt(19, num++);
			}
			int hours = _1.Hours;
			SetCharAt((int)Math.Floor((float)hours * 0.1f), num++);
			SetCharAt(hours % 10, num++);
			SetCharAt(17, num++);
		}
		int minutes = _1.Minutes;
		SetCharAt((int)Math.Floor((float)minutes * 0.1f), num++);
		SetCharAt(minutes % 10, num++);
		SetCharAt(17, num++);
		int seconds = _1.Seconds;
		SetCharAt((int)Math.Floor((float)seconds * 0.1f), num++);
		SetCharAt(seconds % 10, num++);
		m_isDivNumber = false;
		RecycleUnused(num);
	}

	private bool OperatIntegetValueAndDisplay(long _1, int _1, ref int _1)
	{
		if (_1 > 0)
		{
			int num = (int)(_1 % 10);
			if (OperatIntegetValueAndDisplay((long)((double)_1 * 0.1), _1 + 1, ref _1))
			{
				SetCharAt(num, _1++);
				if (FormatType == NumberFormatType.WithExt && _1 > 0 && _1 % 3 == 0 && _1 <= 12)
				{
					m_extPlaceCount = _1;
					return false;
				}
				if (FormatType == NumberFormatType.Seperated && _1 > 0 && _1 % 3 == 0)
				{
					SetCharAt(12, _1++);
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private void CalculateChars(double _1, ref int _1)
	{
		bool flag = _1 < 0.0;
		double num = (flag ? (0.0 - _1) : _1);
		if (num < m_lowestDeviation)
		{
			SetCharAt(0, _1++);
			return;
		}
		if (flag)
		{
			SetCharAt(11, _1++);
		}
		long num2 = ((DecPlace == 0) ? ((long)Math.Round(num)) : ((long)Math.Floor(num)));
		double num3 = 0.0;
		if (DecPlace > 0)
		{
			num3 = num - (double)num2;
		}
		if (FormatType == NumberFormatType.WithExt)
		{
			m_extPlaceCount = 0;
		}
		OperatIntegetValueAndDisplay(num2, 0, ref _1);
		if (FormatType == NumberFormatType.WithExt && m_extPlaceCount > 0)
		{
			long num4 = (long)Mathf.Pow(10f, m_extPlaceCount);
			num3 = num % (double)num4 / (double)num4;
		}
		double num5 = m_lowestDeviation;
		int num6 = DecPlace;
		while (num6 > 0 && num3 >= num5)
		{
			if (num6 == DecPlace)
			{
				if (num2 == 0L)
				{
					SetCharAt(0, _1++);
				}
				SetCharAt(10, _1++);
			}
			num3 *= 10.0;
			num5 *= 10.0;
			num6--;
			int num7 = (int)Math.Ceiling(num3);
			if ((double)num7 - num3 < num5)
			{
				SetCharAt(num7, _1++);
				break;
			}
			num7 = (int)Math.Floor(num3);
			SetCharAt(num7, _1++);
			num3 -= (double)num7;
		}
		if (FormatType == NumberFormatType.WithExt && m_extPlaceCount > 0)
		{
			SetCharAt(12 + m_extPlaceCount / 3, _1++);
		}
	}

	private void RecycleUnused(int _1)
	{
		while (m_charList.Count > _1)
		{
			Text text = m_charList.get_Item(m_charList.Count - 1);
			if (Application.isPlaying)
			{
				CharTextPoolManager.Recycle(text);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(text.gameObject);
			}
			m_charList.RemoveAt(m_charList.Count - 1);
		}
	}

	private void CalculateChars(float _1, ref int _1)
	{
		bool flag = _1 < 0f;
		float num = (flag ? (0f - _1) : _1);
		if ((double)num < m_lowestDeviation)
		{
			SetCharAt(0, _1++);
			return;
		}
		if (flag)
		{
			SetCharAt(11, _1++);
		}
		int num2 = ((DecPlace == 0) ? ((int)Math.Round(num)) : ((int)Math.Floor(num)));
		float num3 = 0f;
		if (DecPlace > 0)
		{
			num3 = num - (float)num2;
		}
		OperatIntegerValueAndDisplay(num2, 0, ref _1);
		float num4 = (float)m_lowestDeviation;
		int num5 = DecPlace;
		while (num5 > 0 && num3 >= num4)
		{
			if (num5 == DecPlace)
			{
				if (num2 == 0)
				{
					SetCharAt(0, _1++);
				}
				SetCharAt(10, _1++);
			}
			num3 *= 10f;
			num4 *= 10f;
			num5--;
			int num6 = (int)Math.Ceiling(num3);
			if ((float)num6 - num3 < num4)
			{
				SetCharAt(num6, _1++);
				break;
			}
			num6 = (int)Math.Floor(num3);
			SetCharAt(num6, _1++);
			num3 -= (float)num6;
		}
	}

	private bool OperatIntegerValueAndDisplay(int _1, int _1, ref int _1)
	{
		if (_1 > 0)
		{
			int num = _1 % 10;
			if (OperatIntegerValueAndDisplay((int)((double)_1 * 0.1), _1 + 1, ref _1))
			{
				SetCharAt(num, _1++);
				if (FormatType == NumberFormatType.WithExt && _1 > 0 && _1 % 3 == 0 && _1 <= 12)
				{
					SetCharAt(12 + _1 / 3, _1++);
					return false;
				}
				if (FormatType == NumberFormatType.Seperated && _1 > 0 && _1 % 3 == 0)
				{
					SetCharAt(12, _1++);
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private void SetCharAt(int _1, int _1)
	{
		while (m_charList.Count < _1 + 1)
		{
			Text text = ((!Application.isPlaying) ? new GameObject("char").AddComponent<Text>() : CharTextPoolManager.Request());
			text.raycastTarget = false;
			text.transform.SetParent(GetHorizontalGroup().transform, worldPositionStays: true);
			text.rectTransform.anchoredPosition3D = Vector3.zero;
			text.transform.localScale = Vector3.one;
			text.transform.SetAsLastSibling();
			SetFont(text);
			m_charList.Add(text);
		}
		m_charList.get_Item(_1).text = m_number[_1];
	}

	private void SetUnitName(string _1, int _1)
	{
		while (m_charList.Count < _1 + 1)
		{
			Text text = ((!Application.isPlaying) ? new GameObject("char").AddComponent<Text>() : CharTextPoolManager.Request());
			text.raycastTarget = false;
			text.transform.SetParent(GetHorizontalGroup().transform, worldPositionStays: true);
			text.rectTransform.anchoredPosition3D = Vector3.zero;
			text.transform.localScale = Vector3.one;
			text.transform.SetAsLastSibling();
			SetFont(text);
			m_charList.Add(text);
		}
		m_charList.get_Item(_1).text = _1;
	}

	private void SetFont(Text _1)
	{
		if (_1.font != Font)
		{
			_1.font = Font;
		}
		if (_1.fontStyle != FontStyle)
		{
			_1.fontStyle = FontStyle;
		}
		if (_1.fontSize != FontSize)
		{
			_1.fontSize = FontSize;
		}
		if (_1.color != Color)
		{
			_1.color = Color;
		}
		if (_1.horizontalOverflow != HorizontalWrapMode.Overflow)
		{
			_1.horizontalOverflow = HorizontalWrapMode.Overflow;
		}
		if (_1.verticalOverflow != VerticalWrapMode.Overflow)
		{
			_1.verticalOverflow = VerticalWrapMode.Overflow;
		}
	}

	private void SetFont()
	{
		foreach (Text @char in m_charList)
		{
			SetFont(@char);
		}
	}

	[UsedImplicitly]
	private void OnEnable()
	{
		Clean();
		if (m_isDivNumber)
		{
			SetDivNum(m_upNumber, m_downNumber);
		}
		else
		{
			OnChanged(NumberValue);
		}
	}

	public void OnEditorEnable()
	{
		Clean();
		if (m_isDivNumber)
		{
			SetDivNum(m_upNumber, m_downNumber);
		}
		else
		{
			OnChanged(NumberValue);
		}
	}

	private void Clean()
	{
		m_charList.Clear();
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Text component = transform.GetChild(i).GetComponent<Text>();
			component.alignment = TextAnchor.MiddleCenter;
			m_charList.Add(component);
		}
	}

	public void SetNumber(long _1, string _1 = null, PreMark _1 = PreMark.None)
	{
		m_use64Bit = true;
		m_unitName = _1;
		m_numberValue = _1;
		if (FormatType != NumberFormatType.WithExt)
		{
			m_decPlace = 0;
		}
		m_premark = _1;
		OnChanged(m_numberValue);
	}

	public void SetNumber(double _1, string _1 = null, int _1 = 2, PreMark _1 = PreMark.None)
	{
		m_use64Bit = true;
		m_unitName = _1;
		m_numberValue = _1;
		m_decPlace = _1;
		m_premark = _1;
		OnChanged(m_numberValue);
	}

	public void SetDateTime(DateTime _1, TimeFormat _1 = TimeFormat.DateAndTime)
	{
		m_dateTimeFormat = _1;
		OnChangedTime(_1);
	}

	public void SetDateTime(TimeSpan _1, TimeFormat _1 = TimeFormat.TimeSpan)
	{
		m_dateTimeFormat = _1;
		OnChangedTime(_1);
	}

	public void SetDivNum(int _1, int _1)
	{
		OnSetDivNumber(_1, _1);
	}
}
