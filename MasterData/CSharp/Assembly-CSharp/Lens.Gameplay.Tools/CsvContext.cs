using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Tools;

public class CsvContext
{
	private sealed class CsvRowSource
	{
		public string path;

		public string versionKey;

		public string headerKey;

		public string rowKey;

		public List<string> cells;

		public Dictionary<int, string> values;
	}

	public static Type TYPE_ATTRIBUTECSVTABLE = typeof(CsvTableAttribute);

	public static Type TYPE_IDATAROW = typeof(CsvDataRow);

	public static Func<CsvVersionContext> GetVersionContext;

	private static readonly ConditionalWeakTable<object, CsvRowSource> s_RowSources = new ConditionalWeakTable<object, CsvRowSource>();

	public static Action<List<string>, int, int, int> TrySetVersionColumnsValue;

	public static bool ChechIsOpen<T>(string fileName = null) where T : class, new()
	{
		return CheckIsOpen(typeof(T), fileName);
	}

	public static bool CheckIsOpen(Type objType, string fileName = null)
	{
		CsvTableAttribute csvTableAttribute = (CsvTableAttribute)Attribute.GetCustomAttribute(objType, TYPE_ATTRIBUTECSVTABLE);
		return CheckIsOpenPath(csvTableAttribute.GetPath((fileName == null) ? csvTableAttribute.name : fileName));
	}

	public static bool CheckIsOpen(string fileName)
	{
		return CheckIsOpenPath(CsvTableAttribute.GetCsvPath(fileName));
	}

	public static bool CheckIsOpenPath(string filePath)
	{
		if (!File.Exists(filePath))
		{
			return false;
		}
		bool result = false;
		try
		{
			FileInfo fileInfo = new FileInfo(filePath);
			FileAttributes attributes = fileInfo.Attributes;
			attributes &= ~FileAttributes.ReadOnly;
			fileInfo.Attributes = attributes;
			using (File.Open(filePath, FileMode.Open))
			{
				result = false;
			}
		}
		catch (IOException)
		{
			result = true;
		}
		return result;
	}

	private static CsvTableAttribute GetDescription<T>()
	{
		return ((CsvTableAttribute)Attribute.GetCustomAttribute(typeof(T), TYPE_ATTRIBUTECSVTABLE)) ?? throw new InvalidOperationException(typeof(T).Name + " 缺少 CsvTableAttribute。");
	}

	private static CsvVersionContext CaptureVersion()
	{
		return GetVersionContext?.Invoke() ?? CsvVersionContext.Unavailable;
	}

	public static string GetReadContextKey<T>()
	{
		return CaptureVersion().Key + "|" + GetDescription<T>().FilterRowsByVersion;
	}

	public static bool FiltersRowsByVersion<T>()
	{
		return GetDescription<T>().FilterRowsByVersion;
	}

	public static IEnumerable<T> ReadData<T>(string fileName = null) where T : class, new()
	{
		CsvTableAttribute description = GetDescription<T>();
		string fullPath = Path.GetFullPath(description.GetPath(fileName ?? description.name));
		List<T> list = new List<T>();
		if (!File.Exists(fullPath) || description.csvType != CsvType.Designer)
		{
			return list;
		}
		CsvVersionContext version = CaptureVersion();
		if (!TryPrepareDocument(fullPath, description, version, false, out CsvDocument document, out FieldMapper<T> mapper))
		{
			return list;
		}
		for (int i = 0; i < document.Rows.Count; i++)
		{
			List<string> row = document.Rows.get_Item(i);
			if (document.IsVisible(row, description, version))
			{
				T val = mapper.ReadObject(document.ToDataRow(row, i));
				Remember(val, fullPath, version, document, row, mapper);
				list.Add(val);
			}
		}
		return list;
	}

	private static bool TryPrepareDocument<T>(string path, CsvTableAttribute table, CsvVersionContext version, bool forWriting, out CsvDocument document, out FieldMapper<T> mapper) where T : class, new()
	{
		document = null;
		mapper = new FieldMapper<T>(table);
		try
		{
			document = CsvDocument.Load(path, table, mapper.GenerateHeader());
			if (table.FilterRowsByVersion)
			{
				version.RequireVersion();
			}
			document.Column("id", table.FilterRowsByVersion);
			document.Column("start", table.FilterRowsByVersion);
			document.Column("end", table.FilterRowsByVersion);
			document.Column("region");
			mapper.BindHeaders(document.Headers, version, forWriting);
			return true;
		}
		catch (Exception ex) when (ex is InvalidDataException || ex is FormatException || ex is NotSupportedException)
		{
			MJLog.LogError("CSV {0}已跳过：{1}\n原因：{2}{3}", forWriting ? "写入" : "读取", path, ex.Message, forWriting ? "\n原文件未修改。" : string.Empty);
			document = null;
			mapper = null;
			return false;
		}
	}

	private static void Remember<T>(T obj, string path, CsvVersionContext version, CsvDocument document, List<string> row, FieldMapper<T> mapper) where T : class, new()
	{
		s_RowSources.Remove(obj);
		s_RowSources.Add(obj, new CsvRowSource
		{
			path = path,
			versionKey = version.Key,
			headerKey = CsvDocument.Key(document.Headers.Select(CsvDocument.Key)),
			rowKey = document.RowKey(row),
			cells = new List<string>(row),
			values = mapper.CaptureValues(obj)
		});
	}

	public static void WriteData<T>(IEnumerable<T> values, string fileName = null, IEnumerable<T> deletedValues = null) where T : class, new()
	{
		CsvTableAttribute table = GetDescription<T>();
		if (table.FilterRowsByVersion && values == null)
		{
			throw new ArgumentNullException("values", "版本视图保存不能用 null 表示清空表格。");
		}
		string path = Path.GetFullPath(table.GetPath(fileName ?? table.name));
		CsvVersionContext version = CaptureVersion();
		if (!TryPrepareDocument(path, table, version, true, out CsvDocument document, out FieldMapper<T> mapper))
		{
			return;
		}
		List<T> obj = values?.ToList() ?? new List<T>();
		List<T> list = deletedValues?.ToList() ?? new List<T>();
		List<List<string>> originalRows = document.Rows.Where((List<string> r) => !CsvDocument.IsBlank(r)).ToList();
		Dictionary<string, List<List<string>>> rowsByKey = originalRows.GroupBy(document.RowKey).ToDictionary((IGrouping<string, List<string>> g) => g.Key, (IGrouping<string, List<string>> g) => g.ToList());
		HashSet<List<string>> hashSet = new HashSet<List<string>>();
		Dictionary<List<string>, List<string>> updated = new Dictionary<List<string>, List<string>>();
		List<List<string>> list2 = new List<List<string>>();
		List<List<string>> list3 = new List<List<string>>();
		List<(T, List<string>)> list4 = new List<(T, List<string>)>();
		foreach (T item in obj)
		{
			List<string> list5 = Resolve(item, deleting: false, out var source);
			if (list5 != null && !hashSet.Add(list5))
			{
				throw new InvalidDataException("同一 CSV 记录被多次写入。");
			}
			List<string> list6 = ((list5 == null) ? document.EmptyRow() : new List<string>(list5));
			mapper.ApplyValues(item, list6, source?.values, source?.cells);
			if (list5 == null)
			{
				TrySetVersionColumnsValue?.Invoke(list6, document.Column("start"), document.Column("end"), document.Column("region"));
				if (table.FilterRowsByVersion && !document.IsVisible(list6, table, version))
				{
					throw new InvalidDataException("新增 CSV 行不属于当前版本，请检查 start/end。");
				}
				list2.Add(list6);
			}
			else
			{
				updated.Add(list5, list6);
			}
			list3.Add(list6);
			list4.Add((item, list6));
		}
		HashSet<List<string>> removed = new HashSet<List<string>>();
		foreach (T item2 in list)
		{
			List<string> list7 = Resolve(item2, deleting: true, out var source2);
			if (!hashSet.Add(list7))
			{
				throw new InvalidDataException("同一 CSV 记录不能同时修改和删除，也不能重复删除。");
			}
			if (!list7.SequenceEqual(source2.cells))
			{
				throw new InvalidDataException("待删除的 CSV 行已被其他操作修改，请重新加载。");
			}
			removed.Add(list7);
		}
		if (table.FilterRowsByVersion)
		{
			document.Rows = (from r in document.Rows
				where !removed.Contains(r)
				select (!updated.TryGetValue(r, out var value)) ? r : value).Concat(list2).ToList();
			IGrouping<string, List<string>> grouping = (from r in document.Rows
				where document.IsVisible(r, table, version)
				group r by CsvDocument.Cell(r, document.IdColumn)).FirstOrDefault((IGrouping<string, List<string>> g) => g.Count() > 1);
			if (grouping != null)
			{
				throw new InvalidDataException("CSV ID " + grouping.Key + " 在当前版本有多条有效记录，无法唯一保存。");
			}
		}
		else
		{
			document.Rows = list3;
		}
		if (CaptureVersion().Key != version.Key)
		{
			throw new InvalidOperationException("CSV 保存期间 Editor 版本改变，请重新加载。");
		}
		document.Save(path, table);
		foreach (var item3 in list4)
		{
			Remember(item3.Item1, path, version, document, item3.Item2, mapper);
		}
		List<string> Resolve(T val, bool deleting, out CsvRowSource reference)
		{
			if (val == null)
			{
				throw new ArgumentException("CSV 写入列表包含 null。");
			}
			s_RowSources.TryGetValue(val, out reference);
			if (!table.FilterRowsByVersion && !deleting && reference != null && !string.Equals(reference.path, path, StringComparison.OrdinalIgnoreCase))
			{
				reference = null;
			}
			if (reference != null)
			{
				if (!string.Equals(reference.path, path, StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidOperationException("CSV 对象来自其他文件，复制记录时请创建新对象。");
				}
				if (reference.versionKey != version.Key)
				{
					throw new InvalidOperationException("Editor 版本已改变，请重新加载 CSV 后再保存。");
				}
				if (reference.headerKey != document.OriginalHeaderKey)
				{
					throw new InvalidOperationException("CSV 表头在读取后发生变化，请重新加载。");
				}
				if (!rowsByKey.TryGetValue(reference.rowKey, out var value) || value.Count != 1)
				{
					throw new InvalidDataException("CSV 原始记录已删除、改变版本或存在重复，请重新加载。");
				}
				if (!document.IsVisible(value.get_Item(0), table, version))
				{
					throw new InvalidOperationException("不能修改当前版本视图之外的 CSV 行。");
				}
				return value.get_Item(0);
			}
			if (deleting)
			{
				throw new InvalidOperationException("删除 CSV 行必须传入由 ReadData 读取的原始对象。");
			}
			List<string> probe = document.EmptyRow();
			mapper.ApplyValues(val, probe, null, null);
			string id = CsvDocument.Cell(probe, document.IdColumn);
			bool hasVersion = !string.IsNullOrEmpty(CsvDocument.Cell(probe, document.Column("start")));
			List<List<string>> list8 = originalRows.Where((List<string> r) => document.IsVisible(r, table, version) && ((!hasVersion) ? (CsvDocument.Cell(r, document.IdColumn) == id) : (document.RowKey(r) == document.RowKey(probe)))).ToList();
			if (list8.Count > 1)
			{
				throw new InvalidDataException("CSV ID " + id + " 对应多条记录，必须使用读取所得的对象定位。");
			}
			if (list8.Count != 1)
			{
				return null;
			}
			return list8.get_Item(0);
		}
	}
}
