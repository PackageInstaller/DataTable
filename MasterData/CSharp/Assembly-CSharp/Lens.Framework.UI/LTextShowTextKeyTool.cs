using System;
using System.Collections.Generic;
using Lens.Framework.Utility;
using TMPro;
using UnityEngine;

namespace Lens.Framework.UI;

public class LTextShowTextKeyTool
{
	private bool m_IsForceOriginFont;

	private bool m_IsOpen;

	private readonly string m_SotreKey = "LTextShowTextKeyToolOpen";

	private Dictionary<LText, TextShowKeyData> m_textShowKeyDataDict = new Dictionary<LText, TextShowKeyData>();

	private Dictionary<LTextMeshProUGUI, TextShowKeyData> m_lTextShowKeyDataDict = new Dictionary<LTextMeshProUGUI, TextShowKeyData>();

	private Dictionary<string, List<string>> m_tmpTextDict = new Dictionary<string, List<string>>();

	private Dictionary<string, int> m_tmpCountDict = new Dictionary<string, int>();

	private Dictionary<string, TextShowKeyData> m_textShowKeyDataDictDict = new Dictionary<string, TextShowKeyData>();

	private List<LText> m_LTextList = new List<LText>();

	private List<LTextMeshProUGUI> m_LTextMeshProUGUIList = new List<LTextMeshProUGUI>();

	private Action<bool> SwitchToOriginFontForEnglish;

	public void Init()
	{
		m_IsOpen = PlayerPrefsUtility.GetBool(m_SotreKey);
	}

	public void Destroy()
	{
		m_textShowKeyDataDict.Clear();
		m_lTextShowKeyDataDict.Clear();
		m_LTextList.Clear();
		m_LTextMeshProUGUIList.Clear();
		m_tmpTextDict.Clear();
		m_tmpCountDict.Clear();
		m_textShowKeyDataDictDict.Clear();
	}

	public bool IsOpen()
	{
		return m_IsOpen;
	}

	public void AddTmpList(string key, string value)
	{
		if (m_IsOpen)
		{
			if (m_tmpTextDict.ContainsKey(key))
			{
				m_tmpTextDict.get_Item(key).Add(value);
				m_tmpCountDict.get_Item(key)++;
			}
			else
			{
				m_tmpTextDict.Add(key, new List<string> { value });
				m_tmpCountDict.Add(key, 1);
			}
		}
	}

	public string TryGetTmpText(string key)
	{
		if (!m_IsOpen)
		{
			return string.Empty;
		}
		string text = string.Empty;
		if (m_tmpTextDict.TryGetValue(key, out var value))
		{
			foreach (string item in value)
			{
				_ = item;
				text = text + value?.ToString() + "\n";
			}
		}
		return text;
	}

	public void ClearTmp(string key)
	{
		if (key != null && m_tmpTextDict.ContainsKey(key))
		{
			m_tmpCountDict.get_Item(key)--;
			if (m_tmpCountDict.get_Item(key) <= 0)
			{
				m_tmpTextDict.Remove(key);
				m_tmpCountDict.Remove(key);
			}
		}
	}

	public void SwitchOpen(bool isIsOpen)
	{
		m_IsOpen = isIsOpen;
		PlayerPrefsUtility.SetBool(m_SotreKey, isIsOpen);
		UpdateAllText(m_IsOpen);
	}

	public void AddTextShowKeyData(LText text, string keys, long key, bool isDynamic)
	{
		if (!m_textShowKeyDataDict.ContainsKey(text))
		{
			TextShowKeyData value = new TextShowKeyData
			{
				TextKey = text,
				OriginalText = text.text
			};
			if (isDynamic)
			{
				string text2 = DynamicKeyToId(key);
				value.Keys = keys + text2;
			}
			else
			{
				value.Keys = keys;
			}
			value.IsDynamic = isDynamic;
			m_textShowKeyDataDict.Add(text, value);
			AddTmpList(text.text, value.Keys);
			if (m_IsOpen)
			{
				ChangeTextShowKeyData(text, m_IsOpen);
			}
		}
	}

	public void AddTextShowKeyData(LTextMeshProUGUI text, string keys, long key, bool isDynamic)
	{
		if (!m_lTextShowKeyDataDict.ContainsKey(text))
		{
			TextShowKeyData value = new TextShowKeyData
			{
				TextMeshKey = text,
				OriginalText = text.text
			};
			if (isDynamic)
			{
				string text2 = DynamicKeyToId(key);
				value.Keys = keys + text2;
			}
			else
			{
				value.Keys = keys;
			}
			value.IsDynamic = isDynamic;
			m_lTextShowKeyDataDict.Add(text, value);
			AddTmpList(text.text, value.Keys);
			if (m_IsOpen)
			{
				ChangeTextShowKeyData(text, m_IsOpen);
			}
		}
	}

	public void AddDictTextShowKeyData(string key, string data)
	{
		if (m_IsOpen)
		{
			m_textShowKeyDataDictDict.ContainsKey(key);
		}
	}

	public bool TryGetTextShowKeyData(LText text, out TextShowKeyData data)
	{
		return m_textShowKeyDataDict.TryGetValue(text, out data);
	}

	public bool TryGetTextShowKeyData(LTextMeshProUGUI text, out TextShowKeyData data)
	{
		return m_lTextShowKeyDataDict.TryGetValue(text, out data);
	}

	public void AddChangeCallback(LText obj)
	{
		if (!m_LTextList.Contains(obj))
		{
			m_LTextList.Add(obj);
		}
	}

	public void AddChangeCallback(LTextMeshProUGUI obj)
	{
		if (!m_LTextMeshProUGUIList.Contains(obj))
		{
			m_LTextMeshProUGUIList.Add(obj);
		}
	}

	public void RemoveChangeCallback(LText obj)
	{
		if (m_LTextList.Contains(obj))
		{
			m_LTextList.Remove(obj);
			m_textShowKeyDataDict.Remove(obj);
			ClearTmp(obj.text);
		}
	}

	public void RemoveChangeCallback(LTextMeshProUGUI obj)
	{
		if (m_LTextMeshProUGUIList.Contains(obj))
		{
			m_LTextMeshProUGUIList.Remove(obj);
			m_lTextShowKeyDataDict.Remove(obj);
			ClearTmp(obj.text);
		}
	}

	public void ChangeTextShowKeyData(LText text, bool isDynamic)
	{
		TryGetTextShowKeyData(text, out var data);
		if (isDynamic)
		{
			if (data.Keys != null)
			{
				text.text = data.Keys;
			}
		}
		else if (data.OriginalText != null)
		{
			text.text = data.OriginalText;
		}
		text.horizontalOverflow = HorizontalWrapMode.Overflow;
		text.verticalOverflow = VerticalWrapMode.Overflow;
	}

	public void ChangeTextShowKeyData(LTextMeshProUGUI text, bool isDynamic)
	{
		TryGetTextShowKeyData(text, out var data);
		if (isDynamic)
		{
			if (data.Keys != null)
			{
				text.text = data.Keys;
			}
		}
		else if (data.OriginalText != null)
		{
			text.text = data.OriginalText;
		}
		text.overflowMode = TextOverflowModes.Overflow;
	}

	public bool IsOriginFontOpen()
	{
		return m_IsForceOriginFont;
	}

	public void SwitchOriginFontOpen(bool isIsOpen)
	{
	}

	public string DynamicKeyToId(long key)
	{
		return ((key >> 32) & 0xFFFFFFFFu).ToString();
	}

	private void UpdateAllText(bool isDynamic)
	{
		foreach (LText lText in m_LTextList)
		{
			ChangeTextShowKeyData(lText, isDynamic);
		}
		foreach (LTextMeshProUGUI lTextMeshProUGUI in m_LTextMeshProUGUIList)
		{
			ChangeTextShowKeyData(lTextMeshProUGUI, isDynamic);
		}
	}
}
