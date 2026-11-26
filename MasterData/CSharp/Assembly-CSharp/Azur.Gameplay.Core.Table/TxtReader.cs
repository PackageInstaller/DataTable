using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Core.Table;

internal class TxtReader
{
	private struct LineData
	{
		public string[] col;
	}

	private string m_FileData = "";

	private int m_ColCount;

	private string[] m_ColName;

	private List<LineData> _lines = new List<LineData>();

	private List<string> lineList = new List<string>(512);

	public bool ParseData(string fileData, int start_line = 3, int colNameLine = 0)
	{
		m_FileData = fileData;
		if (m_FileData == null)
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		LineData item2 = default;
		for (int i = 0; i < m_FileData.Length; i++)
		{
			switch (m_FileData.get_Chars(i))
			{
			case '\t':
			{
				string item = m_FileData.Substring(num2, i - num2);
				lineList.Add(item);
				num2 = i + 1;
				break;
			}
			case '\n':
				num++;
				if (start_line <= 0 || num >= start_line)
				{
					int length = ((m_FileData.get_Chars(i - 1) != '\r') ? (i - num2) : (i - num2 - 1));
					string item = m_FileData.Substring(num2, length);
					lineList.Add(item);
					item2.col = lineList.ToArray();
					_lines.Add(item2);
					num2 = i + 1;
					if (m_ColCount == 0)
					{
						m_ColCount = lineList.Count;
					}
					if (num - 1 == colNameLine)
					{
						m_ColName = item2.col;
					}
					lineList.Clear();
				}
				break;
			}
		}
		m_FileData = null;
		lineList.Clear();
		return true;
	}

	public string[] GetColName()
	{
		return m_ColName;
	}

	public string GetField(int row, int col)
	{
		if (row < 0 || row >= _lines.Count)
		{
			return null;
		}
		string[] col2 = _lines.get_Item(row).col;
		if (col2 == null)
		{
			return null;
		}
		if (col < 0 || col >= col2.Length)
		{
			return null;
		}
		return col2[col];
	}

	public string[] GetARow(int row)
	{
		return _lines.get_Item(row).col;
	}

	public int GetCols()
	{
		return m_ColCount;
	}

	public int GetRows()
	{
		return _lines.Count;
	}

	public int ReadInt(int row, string colName)
	{
		string data = GetData(row, colName);
		if (data == null)
		{
			return 0;
		}
		return TableHelper.ToInt(data);
	}

	public bool ReadBool(int row, string colName)
	{
		string data = GetData(row, colName);
		if (data == null)
		{
			return false;
		}
		return TableHelper.ToBool(data);
	}

	public long ReadInt64(int row, string colName)
	{
		string data = GetData(row, colName);
		if (data == null)
		{
			return 0L;
		}
		return TableHelper.ToInt64(data);
	}

	public string ReadString(int row, string colName)
	{
		string data = GetData(row, colName);
		if (data == null)
		{
			return "";
		}
		return data;
	}

	public float ReadFloat(int row, string colName)
	{
		string data = GetData(row, colName);
		if (data == null)
		{
			return 0f;
		}
		return TableHelper.ToFloat(data);
	}

	public int[] ReadIntArray(int row, string colName, char split)
	{
		string data = GetData(row, colName);
		if (!TableHelper.IsConfigStringValid(data))
		{
			return Array.Empty<int>();
		}
		string[] array = data.Split(new char[1] { split });
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = TableHelper.ToInt(array[i]);
		}
		return array2;
	}

	public long[] ReadInt64Array(int row, string colName, char split)
	{
		string data = GetData(row, colName);
		if (!TableHelper.IsConfigStringValid(data))
		{
			return Array.Empty<long>();
		}
		string[] array = data.Split(new char[1] { split });
		long[] array2 = new long[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = TableHelper.ToInt64(array[i]);
		}
		return array2;
	}

	public string[] ReadStringArray(int row, string colName, char split)
	{
		string data = GetData(row, colName);
		if (!TableHelper.IsConfigStringValid(data))
		{
			return Array.Empty<string>();
		}
		return data.Split(new char[1] { split });
	}

	private string GetData(int row, string colName)
	{
		int colIndex = GetColIndex(colName);
		return GetField(row, colIndex);
	}

	private int GetColIndex(string colName)
	{
		if (colName == null)
		{
			return -1;
		}
		for (int i = 0; i < m_ColName.Length; i++)
		{
			if (m_ColName[i] == colName)
			{
				return i;
			}
		}
		return -1;
	}
}
