using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

public class StringFilter
{
	private class WordGroup
	{
		private List<string> _groupList;

		public int Count => _groupList.Count;

		public string this[int index] => _groupList.get_Item(index);

		public WordGroup()
		{
			_groupList = new List<string>();
		}

		public void Add(string word)
		{
			if (word != null)
			{
				_groupList.Add(word);
			}
		}
	}

	private static List<string> filter_pattern = new List<string> { "\\p{Cs}", "\\p{Co}", "\\p{Cn}", "[\\u2702-\\u27B0]" };

	private WordGroup[] MEMORYLEXICON = new WordGroup[65535];

	public void SetBlackWords(string[] words)
	{
		List<string> list = new List<string>();
		Array.Clear(MEMORYLEXICON, 0, MEMORYLEXICON.Length);
		foreach (string text in words)
		{
			if (!string.IsNullOrEmpty(text))
			{
				string item = ToDBC(text).Trim();
				list.Add(item);
			}
		}
		list.Sort((string key1, string key2) => string.Compare(key1, key2, StringComparison.Ordinal));
		for (int num = list.Count - 1; num > 0; num--)
		{
			if (list.get_Item(num) == list.get_Item(num - 1))
			{
				list.RemoveAt(num);
			}
		}
		foreach (string item2 in list)
		{
			if (item2.Length > 0)
			{
				WordGroup wordGroup = MEMORYLEXICON[(uint)item2.get_Chars(0)];
				if (wordGroup == null)
				{
					wordGroup = new WordGroup();
					MEMORYLEXICON[(uint)item2.get_Chars(0)] = wordGroup;
				}
				wordGroup.Add(item2.Substring(1));
			}
		}
	}

	public string Filter(string source, char replaceChar, string ignoreRegex)
	{
		if (!string.IsNullOrEmpty(source))
		{
			for (int i = 0; i < filter_pattern.Count; i++)
			{
				source = Regex.Replace(source, filter_pattern.get_Item(i), "");
			}
			MatchCollection matchCollection = Regex.Matches(source, ignoreRegex);
			StringBuilder stringBuilder = new StringBuilder(source);
			for (int j = 0; j < stringBuilder.Length; j++)
			{
				if (stringBuilder.get_Chars(j) == '\u3000')
				{
					stringBuilder.set_Chars(j, ' ');
				}
			}
			for (int k = 0; k < matchCollection.Count; k++)
			{
				int num = matchCollection.get_Item(k).Index + matchCollection.get_Item(k).Length;
				for (int l = matchCollection.get_Item(k).Index; l < num; l++)
				{
					stringBuilder.set_Chars(l, '\u3000');
				}
			}
			string text = ToDBC(stringBuilder.ToString());
			for (int m = 0; m < stringBuilder.Length; m++)
			{
				WordGroup wordGroup = MEMORYLEXICON[(uint)text.get_Chars(m)];
				if (wordGroup == null)
				{
					continue;
				}
				if (m == 0)
				{
					bool flag = false;
					for (int n = 0; n < wordGroup.Count; n++)
					{
						string text2 = wordGroup[n];
						flag = source.Equals(text.get_Chars(m) + text2);
						if (text2.Length == 0 || flag)
						{
							int num2 = (flag ? text2.Length : 0);
							for (int num3 = 0; num3 < num2 + 1; num3++)
							{
								stringBuilder.set_Chars(num3 + m, replaceChar);
							}
							m += num2;
							break;
						}
					}
					if (flag)
					{
						continue;
					}
				}
				for (int num4 = 0; num4 < wordGroup.Count; num4++)
				{
					string text3 = wordGroup[num4];
					int num5 = 0;
					if (text3.Length == 0 || (num5 = Check(stringBuilder, text3, m)) != 0)
					{
						for (int num6 = 0; num6 < num5 + 1; num6++)
						{
							stringBuilder.set_Chars(num6 + m, replaceChar);
						}
						m += num5;
					}
				}
			}
			for (int num7 = 0; num7 < matchCollection.Count; num7++)
			{
				int num8 = matchCollection.get_Item(num7).Index + matchCollection.get_Item(num7).Length;
				for (int num9 = matchCollection.get_Item(num7).Index; num9 < num8; num9++)
				{
					stringBuilder.set_Chars(num9, source.get_Chars(num9));
				}
			}
			return stringBuilder.ToString();
		}
		return string.Empty;
	}

	private bool IsCHS(char character)
	{
		if (character >= '一')
		{
			return character <= '龥';
		}
		return false;
	}

	private bool IsNum(char character)
	{
		if (character >= '0')
		{
			return character <= '9';
		}
		return false;
	}

	private bool IsAlphabet(char character)
	{
		if (character < 'a' || character > 'z')
		{
			if (character >= 'A')
			{
				return character <= 'Z';
			}
			return false;
		}
		return true;
	}

	private string ToDBC(string input)
	{
		char[] array = input.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == '\u3000')
			{
				array[i] = ' ';
			}
			else if (array[i] > '\uff00' && array[i] < '｟')
			{
				array[i] = (char)(array[i] - 65248);
			}
		}
		return new string(array).ToLower();
	}

	private int Check(StringBuilder source, string blackWord, int cursor)
	{
		int num = 0;
		bool flag = false;
		int num2 = 0;
		int num3 = cursor + 1;
		while (num2 < blackWord.Length)
		{
			if (num3 >= source.Length)
			{
				return 0;
			}
			while (num3 < source.Length)
			{
				if (IsCHS(source.get_Chars(num3)) || IsAlphabet(source.get_Chars(num3)) || IsNum(source.get_Chars(num3)))
				{
					if (blackWord.get_Chars(num2) == source.get_Chars(num3))
					{
						flag = true;
						num++;
						break;
					}
					return 0;
				}
				num3++;
				num++;
			}
			num2++;
			num3++;
		}
		if (!flag)
		{
			return 0;
		}
		return num;
	}

	public bool HasSensitive(string source)
	{
		if (string.IsNullOrEmpty(source))
		{
			return false;
		}
		string text = ToDBC(source);
		StringBuilder stringBuilder = new StringBuilder(text);
		for (int i = 0; i < stringBuilder.Length; i++)
		{
			WordGroup wordGroup = MEMORYLEXICON[(uint)text.get_Chars(i)];
			if (wordGroup == null)
			{
				continue;
			}
			if (i == 0)
			{
				for (int j = 0; j < wordGroup.Count; j++)
				{
					string text2 = wordGroup[j];
					if (text2.Length == 0 || source.Equals(text.get_Chars(i) + text2))
					{
						return true;
					}
				}
			}
			for (int k = 0; k < wordGroup.Count; k++)
			{
				string text3 = wordGroup[k];
				if (text3.Length == 0 || Check(stringBuilder, text3, i) != 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool CheckBlankChar(string content)
	{
		for (int num = 0; num < content.Length; num++)
		{
			int num2 = content.get_Chars(num);
			switch (num2)
			{
			case 32:
				return true;
			case 133:
				return true;
			case 160:
				return true;
			case 5760:
				return true;
			case 8239:
				return true;
			case 8287:
				return true;
			case 12288:
				return true;
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
				return true;
			}
			if (num2 >= 8192 && num2 <= 8202)
			{
				return true;
			}
			if (num2 >= 8232 && num2 <= 8233)
			{
				return true;
			}
		}
		return false;
	}
}
