using System;
using System.Collections;
using System.IO;
using System.Text;

namespace Framework.Helper;

public class CSVReader
{
	private Stream _stream;

	private StreamReader _streamReader;

	public CSVReader(string file, Encoding encoding)
	{
		_stream = new FileStream(file, FileMode.Open, FileAccess.Read);
		_streamReader = new StreamReader(_stream, encoding);
	}

	~CSVReader()
	{
		_streamReader.Close();
		_stream.Close();
	}

	public string GetRawLine()
	{
		return _streamReader.ReadLine();
	}

	public string[] GetCSVLine()
	{
		string text = _streamReader.ReadLine();
		if (text == null)
		{
			return null;
		}
		if (text.Length == 0)
		{
			return new string[0];
		}
		ArrayList arrayList = new ArrayList();
		ParseCSVData(arrayList, text);
		return (string[])arrayList.ToArray(typeof(string));
	}

	private void ParseCSVData(ArrayList result, string data)
	{
		int StartSeperatorPos = -1;
		while (StartSeperatorPos < data.Length)
		{
			result.Add(ParseCSVField(ref data, ref StartSeperatorPos));
		}
	}

	private string ParseCSVField(ref string data, ref int StartSeperatorPos)
	{
		if (StartSeperatorPos == data.Length - 1)
		{
			StartSeperatorPos++;
			return "";
		}
		int num = StartSeperatorPos + 1;
		if (data.get_Chars(num) == '"')
		{
			int singleQuote = GetSingleQuote(data, num + 1);
			int num2 = 1;
			while (singleQuote == -1)
			{
				data = data + "\n" + _streamReader.ReadLine();
				singleQuote = GetSingleQuote(data, num + 1);
				num2++;
				if (num2 > 20)
				{
					throw new Exception("lines overflow: " + data);
				}
			}
			StartSeperatorPos = singleQuote + 1;
			return data.Substring(num + 1, singleQuote - num - 1).Replace("'", "\"").Replace("\"\"", "\"");
		}
		int num3 = data.IndexOf(',', num);
		if (num3 == -1)
		{
			StartSeperatorPos = data.Length;
			return data.Substring(num);
		}
		StartSeperatorPos = num3;
		return data.Substring(num, num3 - num);
	}

	private int GetSingleQuote(string data, int SFrom)
	{
		int num = SFrom - 1;
		while (++num < data.Length)
		{
			if (data.get_Chars(num) == '"')
			{
				if (num >= data.Length - 1 || data.get_Chars(num + 1) != '"')
				{
					return num;
				}
				num++;
			}
		}
		return -1;
	}
}
