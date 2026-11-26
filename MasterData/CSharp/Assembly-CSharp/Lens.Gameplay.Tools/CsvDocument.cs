using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Lens.Gameplay.Tools;

internal sealed class CsvDocument
{
	public readonly List<List<string>> Headers;

	public List<List<string>> Rows;

	public readonly string OriginalHeaderKey;

	private readonly byte[] m_OriginalBytes;

	private readonly string m_OriginalCells;

	public int IdColumn
	{
		get
		{
			int num = Column("id");
			if (num < 0)
			{
				return 0;
			}
			return num;
		}
	}

	private CsvDocument(List<List<string>> headers, List<List<string>> rows, byte[] bytes)
	{
		Headers = headers;
		Rows = rows;
		m_OriginalBytes = bytes;
		OriginalHeaderKey = Key(headers.Select(Key));
		m_OriginalCells = Key(headers.Concat(rows).Select(Key));
	}

	public static CsvDocument Load(string path, CsvTableAttribute table, List<List<string>> newHeaders)
	{
		if (!File.Exists(path))
		{
			return new CsvDocument(newHeaders, new List<List<string>>(), null);
		}
		byte[] array = File.ReadAllBytes(path);
		List<List<string>> list = new List<List<string>>();
		using (StreamReader inStream = new StreamReader(new MemoryStream(array), Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
		{
			CsvStream csvStream = new CsvStream(inStream, null, table.separatorChar, table.ignoreTrailingSeparatorChar)
			{
				PreserveLeadingSpaces = true
			};
			CsvDataRow csvDataRow = new CsvDataRow();
			while (csvStream.ReadRow(csvDataRow))
			{
				list.Add(csvDataRow.Select((CsvDataRowItem c) => c.value ?? string.Empty).ToList());
			}
		}
		if (list.Count < 5)
		{
			throw new InvalidDataException("CSV 缺少五行表头：" + path);
		}
		List<List<string>> list2 = list.Take(5).ToList();
		int width = list2.get_Item(1).Count;
		if (width == 0 || list2.get_Item(1).All(string.IsNullOrWhiteSpace))
		{
			throw new InvalidDataException("CSV 表头没有字段：" + path);
		}
		foreach (List<string> item in list2)
		{
			if (item.Count > width)
			{
				throw new InvalidDataException("CSV 表头列数不一致：" + path);
			}
			while (item.Count < width)
			{
				item.Add(string.Empty);
			}
		}
		List<List<string>> list3 = list.Skip(5).ToList();
		if (list3.Any((List<string> r) => r.Count > width))
		{
			throw new InvalidDataException("CSV 数据列数超出表头：" + path);
		}
		return new CsvDocument(list2, list3, array);
	}

	public static string Cell(IList<string> row, int index)
	{
		if (index < 0 || index >= row.Count)
		{
			return string.Empty;
		}
		return row.get_Item(index) ?? string.Empty;
	}

	public static bool IsBlank(List<string> row)
	{
		return row.All(string.IsNullOrWhiteSpace);
	}

	internal static string Key(IEnumerable<string> cells)
	{
		return string.Concat(cells.Select((string c) => (c ?? string.Empty).Length + ":" + (c ?? string.Empty)));
	}

	public int Column(string name, bool required = false)
	{
		int num = -1;
		for (int i = 0; i < Headers.get_Item(1).Count; i++)
		{
			if (!(Headers.get_Item(1).get_Item(i) != name))
			{
				if (num != -1)
				{
					throw new InvalidDataException("CSV 标识列 " + name + " 重复。");
				}
				num = i;
			}
		}
		if (required && num == -1)
		{
			throw new InvalidDataException("CSV 缺少必要列 " + name + "。");
		}
		return num;
	}

	public string RowKey(List<string> row)
	{
		return Key(new string[4]
		{
			Cell(row, IdColumn),
			Cell(row, Column("start")),
			Cell(row, Column("end")),
			Cell(row, Column("region"))
		});
	}

	public bool IsVisible(List<string> row, CsvTableAttribute table, CsvVersionContext version)
	{
		if (IsBlank(row))
		{
			return false;
		}
		if (table.FilterRowsByVersion)
		{
			return version.IncludesRange(Cell(row, Column("start", required: true)), Cell(row, Column("end", required: true)));
		}
		return true;
	}

	public CsvDataRow ToDataRow(List<string> row, int index)
	{
		CsvDataRow csvDataRow = new CsvDataRow();
		for (int i = 0; i < row.Count; i++)
		{
			csvDataRow.Add(new CsvDataRowItem(row.get_Item(i), Cell(Headers.get_Item(1), i), index + 6));
		}
		return csvDataRow;
	}

	public List<string> EmptyRow()
	{
		return Enumerable.Repeat(string.Empty, Headers.get_Item(1).Count).ToList();
	}

	public void Save(string path, CsvTableAttribute table)
	{
		if (m_OriginalBytes != null && m_OriginalCells == Key(Headers.Concat(Rows).Select(Key)))
		{
			return;
		}
		string text = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			using (StreamWriter outStream = new StreamWriter(text, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)))
			{
				CsvStream csvStream = new CsvStream(null, outStream, table.separatorChar, table.ignoreTrailingSeparatorChar);
				foreach (List<string> item in Headers.Concat(Rows))
				{
					csvStream.WriteRow(item.Select((string c) => CsvTypeConvertor.FixedToCsv(c ?? string.Empty, table.separatorChar)).ToList());
				}
			}
			if (m_OriginalBytes == null)
			{
				if (File.Exists(path))
				{
					throw new IOException("CSV 在保存期间被其他操作创建，请重新加载。");
				}
				File.Move(text, path);
			}
			else
			{
				if (!File.Exists(path) || !Enumerable.SequenceEqual(File.ReadAllBytes(path), m_OriginalBytes))
				{
					throw new IOException("CSV 在保存期间被其他操作修改，请重新加载。");
				}
				File.Replace(text, path, null);
			}
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}
}
