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

	private void OnChanged(double p1)
	{
		if (DateTimeFormat != TimeFormat.None)
		{
			OnChangedTime((long)p1);
			return;
		}
		int p2 = 0;
		switch (Premark)
		{
		case PreMark.LessThan:
			SetCharAt(21, p2++);
			break;
		case PreMark.MoreThan:
			SetCharAt(22, p2++);
			break;
		case PreMark.Plus:
			SetCharAt(23, p2++);
			break;
		}
		CalculateChars(p1, ref p2);
		if (!string.IsNullOrEmpty(UnitName))
		{
			SetUnitName(UnitName, p2++);
		}
		m_isDivNumber = false;
		RecycleUnused(p2);
	}

	private void OnSetDivNumber(int p1, int p2)
	{
		m_decPlace = 0;
		int p3 = 0;
		CalculateChars(p1, ref p3);
		SetCharAt(18, p3++);
		CalculateChars(p2, ref p3);
		m_isDivNumber = true;
		m_upNumber = p1;
		m_downNumber = p2;
		RecycleUnused(p3);
	}

	private void OnChangedTime(long p1)
	{
		if ((DateTimeFormat & TimeFormat.TimeSpan) == TimeFormat.TimeSpan)
		{
			TimeSpan p2 = TimeSpan.FromSeconds(p1);
			OnChangedTime(p2);
		}
		else
		{
			DateTime p3 = (m_zeroDate + TimeSpan.FromSeconds(p1)).ToLocalTime();
			OnChangedTime(p3);
		}
	}

	private void OnChangedTime(DateTime p1)
	{
		int p2 = 0;
		bool flag = (DateTimeFormat & (TimeFormat)4) == (TimeFormat)4;
		bool flag2 = (DateTimeFormat & TimeFormat.Date) == TimeFormat.Date;
		bool flag3 = (DateTimeFormat & TimeFormat.Time) == TimeFormat.Time;
		if (flag2)
		{
			if (!flag)
			{
				int year = p1.Year;
				int num = (int)Math.Floor((float)year * 0.001f);
				SetCharAt(num, p2++);
				year -= num * 1000;
				num = (int)Math.Floor((float)year * 0.01f);
				SetCharAt(num, p2++);
				year -= num * 100;
				num = (int)Math.Floor((float)year * 0.1f);
				SetCharAt(num, p2++);
				year -= num * 10;
				SetCharAt(year, p2++);
				SetCharAt(11, p2++);
				int month = p1.Month;
				SetCharAt((int)Math.Floor((float)month * 0.1f), p2++);
				SetCharAt(month % 10, p2++);
				SetCharAt(11, p2++);
				int day = p1.Day;
				SetCharAt((int)Math.Floor((float)day * 0.1f), p2++);
				SetCharAt(day % 10, p2++);
			}
			else
			{
				int day2 = p1.Day;
				if (day2 >= 10)
				{
					SetCharAt((int)Math.Floor((float)day2 * 0.1f), p2++);
				}
				SetCharAt(day2 % 10, p2++);
				SetCharAt(18, p2++);
				int month2 = p1.Month;
				if (month2 >= 10)
				{
					SetCharAt((int)Math.Floor((float)month2 * 0.1f), p2++);
				}
				SetCharAt(month2 % 10, p2++);
			}
		}
		if (flag3)
		{
			if (flag2)
			{
				SetCharAt(19, p2++);
			}
			int hour = p1.Hour;
			SetCharAt((int)Math.Floor((float)hour * 0.1f), p2++);
			SetCharAt(hour % 10, p2++);
			SetCharAt(17, p2++);
			int minute = p1.Minute;
			SetCharAt((int)Math.Floor((float)minute * 0.1f), p2++);
			SetCharAt(minute % 10, p2++);
			SetCharAt(17, p2++);
			int second = p1.Second;
			SetCharAt((int)Math.Floor((float)second * 0.1f), p2++);
			SetCharAt(second % 10, p2++);
		}
		m_isDivNumber = false;
		RecycleUnused(p2);
	}

	private void OnChangedTime(TimeSpan p1)
	{
		int p2 = 0;
		if (DateTimeFormat != TimeFormat.MinuteSecond)
		{
			int days = p1.Days;
			if (days > 0)
			{
				if (days >= 10)
				{
					SetCharAt((int)Math.Floor((float)days * 0.1f), p2++);
				}
				SetCharAt(days % 10, p2++);
				SetCharAt(20, p2++);
				SetCharAt(19, p2++);
			}
			int hours = p1.Hours;
			SetCharAt((int)Math.Floor((float)hours * 0.1f), p2++);
			SetCharAt(hours % 10, p2++);
			SetCharAt(17, p2++);
		}
		int minutes = p1.Minutes;
		SetCharAt((int)Math.Floor((float)minutes * 0.1f), p2++);
		SetCharAt(minutes % 10, p2++);
		SetCharAt(17, p2++);
		int seconds = p1.Seconds;
		SetCharAt((int)Math.Floor((float)seconds * 0.1f), p2++);
		SetCharAt(seconds % 10, p2++);
		m_isDivNumber = false;
		RecycleUnused(p2);
	}

	private bool OperatIntegetValueAndDisplay(long p1, int p2, ref int p3)
	{
		if (p1 > 0)
		{
			int p4 = (int)(p1 % 10);
			if (OperatIntegetValueAndDisplay((long)((double)p1 * 0.1), p2 + 1, ref p3))
			{
				SetCharAt(p4, p3++);
				if (FormatType == NumberFormatType.WithExt && p2 > 0 && p2 % 3 == 0 && p2 <= 12)
				{
					m_extPlaceCount = p2;
					return false;
				}
				if (FormatType == NumberFormatType.Seperated && p2 > 0 && p2 % 3 == 0)
				{
					SetCharAt(12, p3++);
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private void CalculateChars(double p1, ref int p2)
	{
		bool flag = p1 < 0.0;
		double num = (flag ? (0.0 - p1) : p1);
		if (num < m_lowestDeviation)
		{
			SetCharAt(0, p2++);
			return;
		}
		if (flag)
		{
			SetCharAt(11, p2++);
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
		OperatIntegetValueAndDisplay(num2, 0, ref p2);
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
					SetCharAt(0, p2++);
				}
				SetCharAt(10, p2++);
			}
			num3 *= 10.0;
			num5 *= 10.0;
			num6--;
			int num7 = (int)Math.Ceiling(num3);
			if ((double)num7 - num3 < num5)
			{
				SetCharAt(num7, p2++);
				break;
			}
			num7 = (int)Math.Floor(num3);
			SetCharAt(num7, p2++);
			num3 -= (double)num7;
		}
		if (FormatType == NumberFormatType.WithExt && m_extPlaceCount > 0)
		{
			SetCharAt(12 + m_extPlaceCount / 3, p2++);
		}
	}

	private void RecycleUnused(int p1)
	{
		while (m_charList.Count > p1)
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

	private void CalculateChars(float p1, ref int p2)
	{
		bool flag = p1 < 0f;
		float num = (flag ? (0f - p1) : p1);
		if ((double)num < m_lowestDeviation)
		{
			SetCharAt(0, p2++);
			return;
		}
		if (flag)
		{
			SetCharAt(11, p2++);
		}
		int num2 = ((DecPlace == 0) ? ((int)Math.Round(num)) : ((int)Math.Floor(num)));
		float num3 = 0f;
		if (DecPlace > 0)
		{
			num3 = num - (float)num2;
		}
		OperatIntegerValueAndDisplay(num2, 0, ref p2);
		float num4 = (float)m_lowestDeviation;
		int num5 = DecPlace;
		while (num5 > 0 && num3 >= num4)
		{
			if (num5 == DecPlace)
			{
				if (num2 == 0)
				{
					SetCharAt(0, p2++);
				}
				SetCharAt(10, p2++);
			}
			num3 *= 10f;
			num4 *= 10f;
			num5--;
			int num6 = (int)Math.Ceiling(num3);
			if ((float)num6 - num3 < num4)
			{
				SetCharAt(num6, p2++);
				break;
			}
			num6 = (int)Math.Floor(num3);
			SetCharAt(num6, p2++);
			num3 -= (float)num6;
		}
	}

	private bool OperatIntegerValueAndDisplay(int p1, int p2, ref int p3)
	{
		if (p1 > 0)
		{
			int p4 = p1 % 10;
			if (OperatIntegerValueAndDisplay((int)((double)p1 * 0.1), p2 + 1, ref p3))
			{
				SetCharAt(p4, p3++);
				if (FormatType == NumberFormatType.WithExt && p2 > 0 && p2 % 3 == 0 && p2 <= 12)
				{
					SetCharAt(12 + p2 / 3, p3++);
					return false;
				}
				if (FormatType == NumberFormatType.Seperated && p2 > 0 && p2 % 3 == 0)
				{
					SetCharAt(12, p3++);
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private void SetCharAt(int p1, int p2)
	{
		while (m_charList.Count < p2 + 1)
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
		m_charList.get_Item(p2).text = m_number[p1];
	}

	private void SetUnitName(string p1, int p2)
	{
		while (m_charList.Count < p2 + 1)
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
		m_charList.get_Item(p2).text = p1;
	}

	private void SetFont(Text p1)
	{
		if (p1.font != Font)
		{
			p1.font = Font;
		}
		if (p1.fontStyle != FontStyle)
		{
			p1.fontStyle = FontStyle;
		}
		if (p1.fontSize != FontSize)
		{
			p1.fontSize = FontSize;
		}
		if (p1.color != Color)
		{
			p1.color = Color;
		}
		if (p1.horizontalOverflow != HorizontalWrapMode.Overflow)
		{
			p1.horizontalOverflow = HorizontalWrapMode.Overflow;
		}
		if (p1.verticalOverflow != VerticalWrapMode.Overflow)
		{
			p1.verticalOverflow = VerticalWrapMode.Overflow;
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

	public void SetNumber(long p1, string p2 = null, PreMark p3 = PreMark.None)
	{
		m_use64Bit = true;
		m_unitName = p2;
		m_numberValue = p1;
		if (FormatType != NumberFormatType.WithExt)
		{
			m_decPlace = 0;
		}
		m_premark = p3;
		OnChanged(m_numberValue);
	}

	public void SetNumber(double p1, string p2 = null, int p3 = 2, PreMark p4 = PreMark.None)
	{
		m_use64Bit = true;
		m_unitName = p2;
		m_numberValue = p1;
		m_decPlace = p3;
		m_premark = p4;
		OnChanged(m_numberValue);
	}

	public void SetDateTime(DateTime p1, TimeFormat p2 = TimeFormat.DateAndTime)
	{
		m_dateTimeFormat = p2;
		OnChangedTime(p1);
	}

	public void SetDateTime(TimeSpan p1, TimeFormat p2 = TimeFormat.TimeSpan)
	{
		m_dateTimeFormat = p2;
		OnChangedTime(p1);
	}

	public void SetDivNum(int p1, int p2)
	{
		OnSetDivNumber(p1, p2);
	}
}
