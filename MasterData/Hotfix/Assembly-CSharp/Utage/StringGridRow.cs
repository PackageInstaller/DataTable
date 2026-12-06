using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utage;

[Serializable]
public class StringGridRow
{
	[NonSerialized]
	private StringGrid grid;

	[SerializeField]
	private int rowIndex;

	[NonSerialized]
	private int debugIndex = -1;

	[SerializeField]
	private string[] strings;

	[SerializeField]
	private bool isEmpty;

	[SerializeField]
	private bool isCommentOut;

	[NonSerialized]
	private string debugInfo;

	public StringGrid Grid => grid;

	public int RowIndex => rowIndex;

	public int DebugIndex
	{
		get
		{
			return debugIndex;
		}
		set
		{
			debugIndex = value;
		}
	}

	public string[] Strings => strings;

	public int Length => strings.Length;

	public bool IsEmpty => isEmpty;

	public bool IsCommentOut => isCommentOut;

	public bool IsEmptyOrCommantOut
	{
		get
		{
			if (!IsEmpty)
			{
				return IsCommentOut;
			}
			return true;
		}
	}

	internal string DebugInfo
	{
		get
		{
			return debugInfo;
		}
		set
		{
			debugInfo = value;
		}
	}

	public UnityEngine.Object SourceAssetInEditor
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public StringGridRow(StringGrid gird, int rowIndex)
	{
		this.rowIndex = (DebugIndex = rowIndex);
		InitLink(gird);
	}

	public void InitLink(StringGrid grid)
	{
		this.grid = grid;
	}

	public void InitFromCsvText(CsvType type, string text)
	{
		strings = text.Split((type == CsvType.Tsv) ? '\t' : ',');
		isEmpty = CheckEmpty();
		isCommentOut = CheckCommentOut();
	}

	public void InitFromStringList(List<string> stringList)
	{
		InitFromStringArray(stringList.ToArray());
	}

	public void InitFromStringArray(string[] strings)
	{
		this.strings = strings;
		isEmpty = CheckEmpty();
		isCommentOut = CheckCommentOut();
	}

	private bool CheckEmpty()
	{
		string[] array = strings;
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckCommentOut()
	{
		if (Strings.Length == 0)
		{
			return false;
		}
		return Strings[0].StartsWith("//");
	}

	public bool IsEmptyCell(string columnName)
	{
		if (Grid.TryGetColumnIndex(columnName, out var index))
		{
			return IsEmptyCell(index);
		}
		return true;
	}

	internal bool IsAllEmptyCellNamedColumn()
	{
		foreach (KeyValuePair<string, int> item in Grid.ColumnIndexTbl)
		{
			if (!IsEmptyCell(item.Value) && !Grid.IsCommentOutCoulmn(item.Value))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsEmptyCell(int index)
	{
		if (index < Length)
		{
			return string.IsNullOrEmpty(strings[index]);
		}
		return true;
	}

	public T ParseCell<T>(string columnName)
	{
		if (!TryParseCell<T>(columnName, out var val))
		{
			Debug.LogError(ToErrorStringWithPraseColumnName(columnName));
		}
		return val;
	}

	public T ParseCell<T>(int index)
	{
		if (!TryParseCell<T>(index, out var val))
		{
			Debug.LogError(ToErrorStringWithPraseColumnIndex(index));
		}
		return val;
	}

	public T ParseCellOptional<T>(string columnName, T defaultVal)
	{
		if (!TryParseCell<T>(columnName, out var val))
		{
			return defaultVal;
		}
		return val;
	}

	public T ParseCellOptional<T>(int index, T defaultVal)
	{
		if (!TryParseCell<T>(index, out var val))
		{
			return defaultVal;
		}
		return val;
	}

	public bool TryParseCell<T>(string columnName, out T val)
	{
		if (Grid.TryGetColumnIndex(columnName, out var index))
		{
			return TryParseCell<T>(index, out val);
		}
		val = default;
		return false;
	}

	public bool TryParseCell<T>(int index, out T val)
	{
		if (!IsEmptyCell(index))
		{
			if (TryParse<T>(strings[index], out val))
			{
				return true;
			}
			Debug.LogError(ToErrorStringWithPrase(strings[index], index));
			return false;
		}
		val = default;
		return false;
	}

	public bool TryParseCellTypeOptional<T>(int index, T defaultVal, out T val)
	{
		if (!IsEmptyCell(index))
		{
			if (TryParse<T>(strings[index], out val))
			{
				return true;
			}
			val = defaultVal;
			return false;
		}
		val = defaultVal;
		return false;
	}

	public static bool TryParse<T>(string str, out T val)
	{
		int try0000_dispatch = -1;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				checked
				{
					switch (try0000_dispatch)
					{
					default:
						/*Error: Unknown opcode: 0xE9*/;
					case 310:
						if (/*Error near IL_0138: Stack underflow*/ > /*Error near IL_0138: Stack underflow*/)
						{
							_ = (short)/*Error near IL_0139: Stack underflow*/;
							/*Error near IL_0139: Invalid metadata token*/;
						}
						break;
					}
				}
			}
			catch (object obj)
			{
				if ((nint)obj >= 8)
				{
					if ((int)/*Error near IL_016e: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0170: Stack underflow*/ >= /*Error near IL_0170: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0170: Invalid metadata token*/;
				}
				try0000_dispatch = 310;
				continue;
			}
			break;
		}
		/*Error near IL_0176: Read out of bounds.*/;
	}

	public void EraseAllCommentOutStrings()
	{
		if (IsCommentOut)
		{
			for (int i = 0; i < strings.Length; i++)
			{
				strings[i] = "";
			}
		}
	}

	public void EraseCommentOutColumn(int column)
	{
		if (strings.Length > column && !string.IsNullOrEmpty(strings[column]))
		{
			strings[column] = "";
		}
	}

	public T[] ParseCellArray<T>(string columnName)
	{
		if (!TryParseCellArray<T>(columnName, out var val))
		{
			Debug.LogError(ToErrorStringWithPraseColumnName(columnName));
		}
		return val;
	}

	public T[] ParseCellArray<T>(int index)
	{
		if (!TryParseCellArray<T>(index, out var val))
		{
			Debug.LogError(ToErrorStringWithPraseColumnIndex(index));
		}
		return val;
	}

	public T[] ParseCellOptionalArray<T>(string columnName, T[] defaultVal)
	{
		if (!TryParseCellArray<T>(columnName, out var val))
		{
			return defaultVal;
		}
		return val;
	}

	public T[] ParseCellOptionalArray<T>(int index, T[] defaultVal)
	{
		if (!TryParseCellArray<T>(index, out var val))
		{
			return defaultVal;
		}
		return val;
	}

	public bool TryParseCellArray<T>(string columnName, out T[] val)
	{
		if (Grid.TryGetColumnIndex(columnName, out var index))
		{
			return TryParseCellArray<T>(index, out val);
		}
		val = null;
		return false;
	}

	public bool TryParseCellArray<T>(int index, out T[] val)
	{
		if (!IsEmptyCell(index))
		{
			if (TryParseArray<T>(strings[index], out val))
			{
				return true;
			}
			Debug.LogError(ToErrorStringWithPrase(strings[index], index));
			return false;
		}
		val = null;
		return false;
	}

	private bool TryParseArray<T>(string str, out T[] val)
	{
		string[] array = str.Split(',');
		int num = array.Length;
		val = new T[num];
		for (int i = 0; i < num; i++)
		{
			if (!TryParse<T>(array[i].Trim(), out var val2))
			{
				return false;
			}
			val[i] = val2;
		}
		return true;
	}

	internal string ToDebugString()
	{
		char csvSeparator = Grid.CsvSeparator;
		string text = "";
		string[] array = strings;
		foreach (string text2 in array)
		{
			text = text + " " + text2 + csvSeparator;
		}
		return text;
	}

	public string ToErrorString(string msg)
	{
		if (!msg.EndsWith("\n"))
		{
			msg += "\n";
		}
		int num = DebugIndex + 1;
		if (string.IsNullOrEmpty(DebugInfo))
		{
			string sheetName = Grid.SheetName;
			msg = msg + sheetName + ":" + num + " ";
		}
		else
		{
			msg += DebugInfo;
		}
		return msg + ColorUtil.AddColorTag(ToDebugString(), Color.red) + "\n<b>" + Grid.Name + "</b>  : " + num;
	}

	public string ToStringOfFileSheetLine()
	{
		int num = rowIndex + 1;
		return "<b>" + Grid.Name + "</b>  : " + num;
	}

	private string ToErrorStringWithPraseColumnName(string columnName)
	{
		return ToErrorString(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.StringGridRowPraseColumnName, columnName));
	}

	private string ToErrorStringWithPraseColumnIndex(int index)
	{
		return ToErrorString(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.StringGridRowPraseColumnIndex, index));
	}

	private string ToErrorStringWithPrase(string column, int index)
	{
		return ToErrorString(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.StringGridRowPrase, index, column));
	}
}
