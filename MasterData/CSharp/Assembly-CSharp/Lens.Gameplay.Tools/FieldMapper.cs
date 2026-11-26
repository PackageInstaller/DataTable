using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Tools;

public class FieldMapper<T> where T : new()
{
	private readonly List<CsvTypeFieldInfo> m_Definitions = new List<CsvTypeFieldInfo>();

	private readonly List<CsvTypeFieldInfo> m_Bindings = new List<CsvTypeFieldInfo>();

	private List<List<string>> m_Headers;

	public FieldMapper(CsvTableAttribute fileDescription)
	{
		FieldInfo[] fields = typeof(T).GetFields(BindingFlags.Instance | BindingFlags.Public);
		foreach (FieldInfo fieldInfo in fields)
		{
			object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(CsvColumnAttribute), inherit: true);
			for (int j = 0; j < customAttributes.Length; j++)
			{
				CsvColumnAttribute csvColumnAttribute = (CsvColumnAttribute)customAttributes[j];
				m_Definitions.Add(new CsvTypeFieldInfo
				{
					fieldInfo = fieldInfo,
					fieldType = fieldInfo.FieldType,
					name = fieldInfo.Name,
					index = csvColumnAttribute.index,
					describe = csvColumnAttribute.describe,
					type = csvColumnAttribute.type,
					scope = csvColumnAttribute.scope,
					version = (csvColumnAttribute.version ?? string.Empty)
				});
			}
		}
	}

	public List<List<string>> GenerateHeader()
	{
		List<List<string>> list = (from _ in Enumerable.Range(0, 5)
			select new List<string>()).ToList();
		foreach (CsvTypeFieldInfo item in m_Definitions.OrderBy((CsvTypeFieldInfo d) => d.index))
		{
			AppendDefinition(list, item);
		}
		return list;
	}

	private static void AppendDefinition(List<List<string>> headers, CsvTypeFieldInfo definition)
	{
		headers.get_Item(0).Add(definition.describe ?? string.Empty);
		headers.get_Item(1).Add(definition.name);
		headers.get_Item(2).Add(definition.type ?? string.Empty);
		headers.get_Item(3).Add(definition.scope ?? string.Empty);
		headers.get_Item(4).Add(definition.version ?? string.Empty);
	}

	public void BindHeaders(List<List<string>> headers, CsvVersionContext version, bool forWriting)
	{
		m_Headers = headers;
		m_Bindings.Clear();
		foreach (IGrouping<string, CsvTypeFieldInfo> item in from d in m_Definitions
			group d by d.name)
		{
			List<CsvTypeFieldInfo> list = item.Where((CsvTypeFieldInfo d) => version.IncludesColumn(d.version)).ToList();
			if (list.Count > 1)
			{
				throw new InvalidDataException("CSV 字段 " + item.Key + " 的 Attribute 版本范围重叠。");
			}
			if (list.Count == 0)
			{
				continue;
			}
			CsvTypeFieldInfo csvTypeFieldInfo = list.get_Item(0);
			List<int> list2 = new List<int>();
			bool flag = false;
			int num = 0;
			for (int num2 = 0; num2 < headers.get_Item(1).Count; num2++)
			{
				if (!(headers.get_Item(1).get_Item(num2) != item.Key))
				{
					flag = true;
					if (version.IncludesColumn(headers.get_Item(4).get_Item(num2), ignorePatch: true))
					{
						num++;
					}
					if (version.IncludesColumn(headers.get_Item(4).get_Item(num2)))
					{
						list2.Add(num2);
					}
				}
			}
			if (num > 1)
			{
				throw new InvalidDataException("CSV 字段 " + item.Key + " 在当前分支存在多个同名有效列，请检查第五行版本范围。");
			}
			if (list2.Count == 0)
			{
				if (!string.IsNullOrEmpty(csvTypeFieldInfo.version))
				{
					throw new InvalidDataException("CSV 缺少当前版本声明的列 " + csvTypeFieldInfo.name + " (" + csvTypeFieldInfo.version + ")，请先迁移表结构。");
				}
				if (!(!flag & forWriting))
				{
					continue;
				}
				list2.Add(headers.get_Item(1).Count);
				AppendDefinition(headers, csvTypeFieldInfo);
			}
			int index = list2.get_Item(0);
			if (!string.IsNullOrEmpty(csvTypeFieldInfo.version) && csvTypeFieldInfo.version.Trim() != headers.get_Item(4).get_Item(index).Trim())
			{
				throw new InvalidDataException("CSV 列 " + csvTypeFieldInfo.name + " 的版本定义与 Attribute 不一致。");
			}
			if (forWriting && (NormalizeType(csvTypeFieldInfo.type) != NormalizeType(headers.get_Item(2).get_Item(index)) || !string.Equals(csvTypeFieldInfo.scope, headers.get_Item(3).get_Item(index).Trim(), StringComparison.OrdinalIgnoreCase)))
			{
				throw new InvalidDataException("CSV 列 " + csvTypeFieldInfo.name + " 的类型或 scope 与代码不兼容，请新增版本列；不会自动覆盖表头。");
			}
			m_Bindings.Add(new CsvTypeFieldInfo
			{
				index = index,
				fieldInfo = csvTypeFieldInfo.fieldInfo,
				fieldType = csvTypeFieldInfo.fieldType,
				name = csvTypeFieldInfo.name,
				type = headers.get_Item(2).get_Item(index),
				scope = headers.get_Item(3).get_Item(index),
				describe = headers.get_Item(0).get_Item(index),
				version = headers.get_Item(4).get_Item(index)
			});
		}
		if (typeof(ICsvDefine<T>).IsAssignableFrom(typeof(T)) && headers.get_Item(4).Any((string v) => !string.IsNullOrEmpty(v)))
		{
			throw new NotSupportedException("ICsvDefine 自定义位置读写不能直接用于版本列，请先迁移到字段映射。");
		}
	}

	private static string NormalizeType(string type)
	{
		string text = (type ?? string.Empty).Trim().ToLowerInvariant();
		if (Regex.IsMatch(text, "^resource\\([^()]*\\)$"))
		{
			return "resource()";
		}
		if (Regex.IsMatch(text, "^list<resource\\([^()]*\\)>$"))
		{
			return "list<resource()>";
		}
		return text;
	}

	public T ReadObject(CsvDataRow row)
	{
		T val = new T();
		if (val is ICsvDefine<T> csvDefine)
		{
			csvDefine.FromCsv(row);
			return val;
		}
		foreach (CsvTypeFieldInfo binding in m_Bindings)
		{
			string text = ((binding.index < row.Count) ? ((List<CsvDataRowItem>)row).get_Item(binding.index).value : string.Empty);
			object value = null;
			string arg = null;
			bool success;
			try
			{
				value = CsvTypeConvertor.ConvertFromString(text, binding.fieldType, out success);
			}
			catch (Exception ex) when (ex is FormatException || ex is OverflowException || ex is ArgumentException)
			{
				success = false;
				arg = ex.Message;
			}
			if (!success)
			{
				int arg2 = ((row.Count > 0) ? ((List<CsvDataRowItem>)row).get_Item(0).lineNbr : 0);
				MJLog.LogError("CSV {0} 第 {1} 行字段 {2} 无法读取值 {3}，目标类型 {4}，保留默认值并继续读取。{5}", typeof(T).Name, arg2, binding.name, text, binding.fieldType.Name, arg);
			}
			else
			{
				binding.fieldInfo.SetValue(val, value);
			}
		}
		return val;
	}

	internal Dictionary<int, string> CaptureValues(T obj)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		if (obj is ICsvDefine<T> csvDefine)
		{
			List<string> list = csvDefine.ToCsv();
			for (int i = 0; i < list.Count; i++)
			{
				dictionary.Add(i, list.get_Item(i));
			}
			return dictionary;
		}
		foreach (CsvTypeFieldInfo binding in m_Bindings)
		{
			dictionary.Add(binding.index, CsvTypeConvertor.ConvertToString(binding.fieldInfo.GetValue(obj)));
		}
		return dictionary;
	}

	internal void ApplyValues(T obj, List<string> row, Dictionary<int, string> originalValues, List<string> originalRow)
	{
		while (row.Count < m_Headers.get_Item(1).Count)
		{
			row.Add(string.Empty);
		}
		foreach (KeyValuePair<int, string> item in CaptureValues(obj))
		{
			if (item.Key >= row.Count)
			{
				throw new InvalidDataException("CSV 自定义数据的列数超出表头。");
			}
			if (originalValues == null || !originalValues.TryGetValue(item.Key, out var value) || !(value == item.Value))
			{
				if (originalRow != null && CsvDocument.Cell(row, item.Key) != CsvDocument.Cell(originalRow, item.Key))
				{
					throw new InvalidDataException($"CSV 第 {item.Key + 1} 列在读取后被修改，请重新加载后再保存。");
				}
				row.set_Item(item.Key, item.Value);
			}
		}
	}

	public static string WrapCommasInQuotes(string input)
	{
		if (!IsCommaOutsideQuotes(input))
		{
			return input;
		}
		return "\"" + input + "\"";
	}

	public static bool IsCommaOutsideQuotes(string input)
	{
		return Regex.IsMatch(input, "(?<![\"][^\"]*)[,]([^\"]*[\"])?");
	}
}
