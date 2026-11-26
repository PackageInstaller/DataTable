using System.Collections.Generic;
using Azur.Core.Generic;

namespace Azur.Gameplay.Core.Table;

public class ParamReader
{
	private enum Symbol
	{
		None,
		Positive,
		Nagetive
	}

	private SubString m_Str;

	private int m_Pos;

	private int m_Count = -1;

	private char[] m_SplitChars;

	private char[] DEFAULT_SPLIT = new char[5] { ',', ';', '|', ':', '#' };

	private char[] CUSTOM_SPLIT = new char[1] { ',' };

	private Dictionary<string, string> m_TempDict = new Dictionary<string, string>();

	public int remainCount
	{
		get
		{
			if (SubString.IsNullOrEmpty(m_Str))
			{
				return 0;
			}
			int num = 1;
			for (int i = m_Pos; i < m_Str.Length; i++)
			{
				char c = m_Str[i];
				if (IsSplitChar(c))
				{
					num++;
				}
			}
			return num;
		}
	}

	public string TryGetValue(string key)
	{
		m_TempDict.TryGetValue(key, out var value);
		return value;
	}

	public ParamReader SetStrForDict(string str)
	{
		m_TempDict.Clear();
		SetStr(str);
		int num = Count() / 2;
		for (int i = 0; i < num; i++)
		{
			m_TempDict.set_Item(ReadString(), ReadString());
		}
		return this;
	}

	public void SetStr(SubString str, char splitChar = '\0')
	{
		m_Str = str;
		m_Pos = 0;
		m_Count = -1;
		if (splitChar != '\0')
		{
			m_SplitChars = CUSTOM_SPLIT;
			CUSTOM_SPLIT[0] = splitChar;
		}
		else
		{
			m_SplitChars = DEFAULT_SPLIT;
		}
	}

	public void SetStr(SubString str, char[] splitChars)
	{
		m_Str = str;
		m_Pos = 0;
		m_Count = -1;
		if (splitChars == null)
		{
			m_SplitChars = DEFAULT_SPLIT;
		}
		else
		{
			m_SplitChars = splitChars;
		}
	}

	public int ReadInt()
	{
		if (m_Str == null || m_Pos >= m_Str.Length)
		{
			return 0;
		}
		int nextSpliterPos = GetNextSpliterPos(m_Pos);
		int result = GetInt(m_Str, m_Pos, nextSpliterPos);
		m_Pos = nextSpliterPos + 1;
		return result;
	}

	public float ReadFloat()
	{
		if (m_Str == null || m_Pos >= m_Str.Length)
		{
			return 0f;
		}
		int nextSpliterPos = GetNextSpliterPos(m_Pos);
		float result = GetFloat(m_Str, m_Pos, nextSpliterPos);
		m_Pos = nextSpliterPos + 1;
		return result;
	}

	public long ReadInt64()
	{
		if (m_Str == null || m_Pos >= m_Str.Length)
		{
			return 0L;
		}
		int nextSpliterPos = GetNextSpliterPos(m_Pos);
		long @int = GetInt64(m_Str, m_Pos, nextSpliterPos);
		m_Pos = nextSpliterPos + 1;
		return @int;
	}

	public string ReadString()
	{
		return ReadSubString().ToString();
	}

	public SubString ReadSubString()
	{
		if (m_Str == null || m_Pos >= m_Str.Length)
		{
			return SubString.Empty;
		}
		int nextSpliterPos = GetNextSpliterPos(m_Pos);
		SubString str = GetStr(m_Str, m_Pos, nextSpliterPos);
		m_Pos = nextSpliterPos + 1;
		return str;
	}

	public bool HasData()
	{
		if (SubString.IsNullOrEmpty(m_Str))
		{
			return false;
		}
		if (m_Pos >= m_Str.Length)
		{
			return false;
		}
		return true;
	}

	public int Count()
	{
		if (m_Count >= 0)
		{
			return m_Count;
		}
		if (SubString.IsNullOrEmpty(m_Str))
		{
			m_Count = 0;
			return 0;
		}
		int num = 1;
		for (int i = 0; i < m_Str.Length; i++)
		{
			char c = m_Str[i];
			if (IsSplitChar(c))
			{
				num++;
			}
		}
		m_Count = num;
		return num;
	}

	public bool SkipTo(int index)
	{
		if (m_Str == null || index < 0)
		{
			return false;
		}
		m_Pos = 0;
		for (int i = 0; i < index; i++)
		{
			int nextSpliterPos = GetNextSpliterPos(m_Pos);
			if (nextSpliterPos != m_Pos && nextSpliterPos < m_Str.Length)
			{
				m_Pos = GetNextSpliterPos(m_Pos) + 1;
				continue;
			}
			return false;
		}
		return true;
	}

	public int GetCurPos()
	{
		return m_Pos;
	}

	private int GetNextSpliterPos(int startPos)
	{
		if (m_Str == null || startPos < 0)
		{
			return 0;
		}
		for (int i = startPos; i < m_Str.Length; i++)
		{
			char c = m_Str[i];
			if (IsSplitChar(c))
			{
				return i;
			}
		}
		return m_Str.Length;
	}

	private int GetInt(SubString str, int startPos, int endPos)
	{
		int num = 0;
		if (str == null || startPos < 0)
		{
			return num;
		}
		startPos = MoveToNoSpacePos(str, startPos);
		if (startPos < 0)
		{
			return num;
		}
		Symbol symbol = GetSymbol(str, startPos);
		if (symbol != Symbol.None)
		{
			startPos++;
		}
		for (int i = startPos; i < endPos && i < str.Length && str[i] != ' '; i++)
		{
			num = num * 10 + (str[i] - 48);
		}
		if (symbol == Symbol.Nagetive)
		{
			num = -num;
		}
		return num;
	}

	private float GetFloat(SubString str, int startPos, int endPos)
	{
		float num = 0f;
		bool flag = false;
		float num2 = 1f;
		if (str == null || startPos < 0)
		{
			return num;
		}
		startPos = MoveToNoSpacePos(str, startPos);
		if (startPos < 0)
		{
			return num;
		}
		Symbol symbol = GetSymbol(str, startPos);
		if (symbol != Symbol.None)
		{
			startPos++;
		}
		for (int i = startPos; i < endPos && i < str.Length && str[i] != ' '; i++)
		{
			if (str[i] == '.')
			{
				flag = true;
				continue;
			}
			if (!flag)
			{
				num = num * 10f + (float)(str[i] - 48);
				continue;
			}
			num2 *= 0.1f;
			num += (float)(str[i] - 48) * num2;
		}
		if (symbol == Symbol.Nagetive)
		{
			num = 0f - num;
		}
		return num;
	}

	private long GetInt64(SubString str, int startPos, int endPos)
	{
		long num = 0L;
		if (str == null || startPos < 0)
		{
			return num;
		}
		startPos = MoveToNoSpacePos(str, startPos);
		if (startPos < 0)
		{
			return num;
		}
		Symbol symbol = GetSymbol(str, startPos);
		if (symbol != Symbol.None)
		{
			startPos++;
		}
		for (int i = startPos; i < endPos && i < str.Length && str[i] != ' '; i++)
		{
			num = num * 10 + (str[i] - 48);
		}
		if (symbol == Symbol.Nagetive)
		{
			num = -num;
		}
		return num;
	}

	private static SubString GetStr(SubString str, int startPos, int endPos)
	{
		SubString empty = SubString.Empty;
		if (str == null || startPos < 0)
		{
			return empty;
		}
		if (startPos >= str.Length)
		{
			return empty;
		}
		if (endPos >= str.Length)
		{
			return str.Substring(startPos);
		}
		return str.Substring(startPos, endPos - startPos);
	}

	private int MoveToNoSpacePos(SubString str, int pos)
	{
		for (int i = pos; i < str.Length; i++)
		{
			if (str[i] != ' ')
			{
				return i;
			}
		}
		return -1;
	}

	private Symbol GetSymbol(SubString str, int pos)
	{
		if (str != null && pos < str.Length)
		{
			return GetSymbol(str[pos]);
		}
		return Symbol.None;
	}

	private Symbol GetSymbol(char c)
	{
		return c switch
		{
			'+' => Symbol.Positive, 
			'-' => Symbol.Nagetive, 
			_ => Symbol.None, 
		};
	}

	private bool IsSplitChar(char c)
	{
		if (m_SplitChars == null)
		{
			return false;
		}
		for (int i = 0; i < m_SplitChars.Length; i++)
		{
			if (c == m_SplitChars[i])
			{
				return true;
			}
		}
		return false;
	}
}
