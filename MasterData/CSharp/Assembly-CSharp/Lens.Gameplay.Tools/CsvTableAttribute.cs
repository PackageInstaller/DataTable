using System;
using Azur.Gameplay.Core.Table;

namespace Lens.Gameplay.Tools;

[AttributeUsage(AttributeTargets.Class)]
public class CsvTableAttribute : Attribute
{
	public string name;

	public char separatorChar = ',';

	public CsvType csvType = CsvType.Designer;

	public bool ignoreTrailingSeparatorChar;

	public bool FilterRowsByVersion { get; set; }

	public CsvTableAttribute(string name, CsvType csvType = CsvType.Designer)
	{
		this.name = name;
		this.csvType = csvType;
	}

	public string GetPath(string name)
	{
		if (csvType == CsvType.Designer)
		{
			return GetCsvPath(name);
		}
		return name;
	}

	public static string GetCsvPath(string name)
	{
		return TableConfig.editorConfigFolder + "/region/cn/csv/" + name + ".csv";
	}
}
