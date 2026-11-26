using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Lens.Gameplay.Tools;

public class CsvStream
{
	private TextReader m_instream;

	private TextWriter m_outStream;

	private char m_separatorChar;

	private char[] m_specialChars;

	private bool m_ignoreTrailingSeparatorChar;

	private int m_lineNbr;

	private Dictionary<int, string> m_records;

	private bool EOS;

	private bool EOL;

	private bool previousWasCr;

	private char[] buffer = new char[4096];

	private int pos;

	private int length;

	public bool PreserveLeadingSpaces { get; set; }

	public CsvStream(TextReader inStream, TextWriter outStream, char separatorChar, bool ignoreTrailingSeparatorChar = false)
	{
		m_instream = inStream;
		m_outStream = outStream;
		m_separatorChar = separatorChar;
		m_ignoreTrailingSeparatorChar = ignoreTrailingSeparatorChar;
		m_specialChars = ("\"\n\r" + m_separatorChar).ToCharArray();
		m_lineNbr = 1;
		m_records = new Dictionary<int, string>();
	}

	public void WriteNameDictionary(int index, string name)
	{
		if (!m_records.ContainsKey(index))
		{
			m_records.set_Item(index, name);
		}
	}

	public void ReadNameDictionary(int index, string name)
	{
		if (!m_records.ContainsKey(index))
		{
			m_records.set_Item(index, name);
		}
	}

	public void WriteRow(List<string> row)
	{
		bool flag = true;
		foreach (string item in row)
		{
			if (!flag)
			{
				m_outStream.Write(m_separatorChar);
			}
			if (item != null)
			{
				m_outStream.Write(item);
			}
			flag = false;
		}
		m_outStream.WriteLine("");
	}

	public bool ReadRow(CsvDataRow row)
	{
		row.Clear();
		int num = 0;
		while (true)
		{
			int lineNbr = m_lineNbr;
			string itemString = null;
			if (!GetNextItem(ref itemString))
			{
				break;
			}
			if (m_records.ContainsKey(num))
			{
				string keyName = m_records.get_Item(num);
				row.Add(new CsvDataRowItem(itemString, keyName, lineNbr));
			}
			else
			{
				row.Add(new CsvDataRowItem(itemString, string.Empty, lineNbr));
			}
			num++;
		}
		return row.Count > 0;
	}

	private bool GetNextItem(ref string itemString)
	{
		itemString = null;
		if (EOL)
		{
			EOL = false;
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = true;
		bool flag4 = false;
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		char nextChar;
		while (true)
		{
			nextChar = GetNextChar(eat: true);
			num++;
			if (EOS)
			{
				if (flag)
				{
					itemString = stringBuilder.ToString();
				}
				return flag;
			}
			if (!previousWasCr && nextChar == '\n')
			{
				m_lineNbr++;
			}
			if (nextChar == '\r')
			{
				m_lineNbr++;
				previousWasCr = true;
			}
			else
			{
				previousWasCr = false;
			}
			if ((flag4 || !flag2) && nextChar == m_separatorChar)
			{
				if (m_ignoreTrailingSeparatorChar)
				{
					char nextChar2 = GetNextChar(eat: false);
					if (nextChar2 == '\n' || nextChar2 == '\r')
					{
						continue;
					}
				}
				if (flag)
				{
					itemString = stringBuilder.ToString();
				}
				return true;
			}
			if (((flag3 | flag4) || !flag2) && (nextChar == '\n' || nextChar == '\r'))
			{
				break;
			}
			if (flag3 && nextChar == ' ' && !PreserveLeadingSpaces)
			{
				continue;
			}
			if (flag3 && nextChar == '"')
			{
				flag2 = true;
				flag3 = false;
				flag = true;
			}
			else if (flag3)
			{
				flag3 = false;
				stringBuilder.Append(nextChar);
				flag = true;
			}
			else if ((nextChar == '"') & flag2)
			{
				if (GetNextChar(eat: false) == '"')
				{
					stringBuilder.Append(GetNextChar(eat: true));
				}
				else
				{
					flag4 = true;
				}
			}
			else
			{
				stringBuilder.Append(nextChar);
			}
		}
		EOL = true;
		if (nextChar == '\r' && GetNextChar(eat: false) == '\n')
		{
			GetNextChar(eat: true);
		}
		if (flag)
		{
			itemString = stringBuilder.ToString();
		}
		return true;
	}

	private char GetNextChar(bool eat)
	{
		if (pos >= length)
		{
			length = m_instream.ReadBlock(buffer, 0, buffer.Length);
			if (length == 0)
			{
				EOS = true;
				return '\0';
			}
			pos = 0;
		}
		if (eat)
		{
			return buffer[pos++];
		}
		return buffer[pos];
	}
}
