using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Lens.Framework.Managers;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI;

public class ShortcutRichTextParser
{
	public class KeySlot
	{
		public SingleShortcutParams param;

		public float width;

		public int charIndex = -1;

		public float holdDuration;
	}

	private const string SENTINEL_MARKUP = "<mspace=0.01px><color=#00000000>l</color></mspace>";

	private static readonly Regex TagRegex = new Regex("<(actionkey|actionkeyhold|actionkeydouble)(?:=([\\d.]+))?>(.*?)</\\1>", RegexOptions.Compiled);

	private readonly List<KeySlot> m_slots = new List<KeySlot>();

	private readonly List<string> m_pieces = new List<string>();

	private readonly StringBuilder m_sb = new StringBuilder();

	public Action<InputAction, HashSet<string>> collectHiddenKeys;

	private readonly HashSet<string> m_hiddenKeys = new HashSet<string>();

	public IReadOnlyList<KeySlot> slots => m_slots;

	public bool isEmpty => m_pieces.Count == 0;

	public void Parse(string source)
	{
		m_slots.Clear();
		m_pieces.Clear();
		if (string.IsNullOrEmpty(source))
		{
			return;
		}
		int num = 0;
		foreach (Match item in TagRegex.Matches(source))
		{
			if (item.Index > num)
			{
				m_pieces.Add(source.Substring(num, item.Index - num));
			}
			AppendKeys(item.Groups.get_Item(1).Value, item.Groups.get_Item(2).Value, item.Groups.get_Item(3).Value);
			num = item.Index + item.Length;
		}
		if (num < source.Length)
		{
			m_pieces.Add(source.Substring(num));
		}
	}

	public string Compose()
	{
		if (m_pieces.Count == 0)
		{
			return string.Empty;
		}
		m_sb.Clear();
		int num = 0;
		int num2 = 0;
		foreach (string piece in m_pieces)
		{
			if (piece != null)
			{
				m_sb.Append(piece);
				num += CountVisibleChars(piece);
			}
			else if (num2 < m_slots.Count)
			{
				KeySlot keySlot = m_slots.get_Item(num2++);
				AppendPlaceholder(keySlot);
				keySlot.charIndex = num;
				num++;
			}
		}
		return m_sb.ToString();
	}

	private void AppendPlaceholder(KeySlot slot)
	{
		m_sb.Append("<space=").Append(slot.width.ToString("F2", CultureInfo.InvariantCulture)).Append("px>")
			.Append("<mspace=0.01px><color=#00000000>l</color></mspace>");
	}

	public void Clear()
	{
		m_slots.Clear();
		m_pieces.Clear();
	}

	private void AppendKeys(string tag, string durationText, string content)
	{
		EShortcutGuideType eShortcutGuideType;
		if (tag == "actionkeyhold")
		{
			eShortcutGuideType = EShortcutGuideType.keyLong;
		}
		else
		{
			eShortcutGuideType = ((!(tag == "actionkeydouble")) ? EShortcutGuideType.keyBg : EShortcutGuideType.keyDouble);
		}
		EShortcutGuideType guideViewType = eShortcutGuideType;
		float result = 0f;
		if (!string.IsNullOrEmpty(durationText))
		{
			float.TryParse(durationText, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
		}
		string[] array = content.Split('/');
		if (array.Length == 0)
		{
			return;
		}
		string text = array[^1];
		if (InputManager.IsEnableGamePad && InputManager.IsSpecialGamepadKey(content))
		{
			AddSlot(new SingleShortcutParams
			{
				guideViewType = guideViewType,
				keyDesc = content,
				keyCode = text
			}, result);
			return;
		}
		if (InputManager.PlayerInput == null)
		{
			AddSlot(new SingleShortcutParams
			{
				guideViewType = guideViewType,
				keyDesc = text,
				keyCode = text
			}, result);
			return;
		}
		InputAction action = InputManager.GetAction(text);
		if (action == null)
		{
			return;
		}
		string actionName = InputManager.GetActionName(action);
		if (string.IsNullOrEmpty(actionName))
		{
			return;
		}
		string[] array2 = actionName.Split('|');
		m_hiddenKeys.Clear();
		collectHiddenKeys?.Invoke(action, m_hiddenKeys);
		bool flag = false;
		for (int i = 0; i < array2.Length; i++)
		{
			if (!m_hiddenKeys.Contains(array2[i]))
			{
				if (flag)
				{
					m_pieces.Add(InputManager.IsEnableGamePad ? "+" : "/");
				}
				AddSlot(new SingleShortcutParams
				{
					guideViewType = guideViewType,
					keyDesc = array2[i],
					keyCode = text
				}, result);
				flag = true;
			}
		}
	}

	private void AddSlot(SingleShortcutParams param, float holdDuration)
	{
		m_slots.Add(new KeySlot
		{
			param = param,
			holdDuration = holdDuration
		});
		m_pieces.Add(null);
	}

	private static int CountVisibleChars(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < text.Length; i++)
		{
			if (text.get_Chars(i) != '<')
			{
				num++;
				continue;
			}
			int num2 = FindTagEnd(text, i);
			if (num2 < 0)
			{
				num++;
				continue;
			}
			num += CharsProducedByTag(text, i + 1, num2);
			i = num2;
		}
		return num;
	}

	private static int FindTagEnd(string text, int open)
	{
		for (int i = open + 1; i < text.Length; i++)
		{
			if (text.get_Chars(i) == '>')
			{
				return i;
			}
			if (text.get_Chars(i) == '<')
			{
				return -1;
			}
		}
		return -1;
	}

	private static int CharsProducedByTag(string text, int nameStart, int close)
	{
		int i;
		for (i = nameStart; i < close && text.get_Chars(i) != '=' && text.get_Chars(i) != ' '; i++)
		{
		}
		int num = i - nameStart;
		if (num <= 0)
		{
			return 0;
		}
		switch (text.Substring(nameStart, num).ToLowerInvariant())
		{
		case "br":
		case "nbsp":
		case "zwsp":
		case "sprite":
			return 1;
		default:
			return 0;
		}
	}
}
