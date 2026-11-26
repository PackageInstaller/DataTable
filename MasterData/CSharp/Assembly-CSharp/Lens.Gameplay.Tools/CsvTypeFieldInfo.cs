using System;
using System.Collections.Generic;
using System.Reflection;

namespace Lens.Gameplay.Tools;

public class CsvTypeFieldInfo : IComparable<CsvTypeFieldInfo>
{
	public int index;

	public string name;

	public string describe;

	public string type;

	public string scope;

	public string version = string.Empty;

	public FieldInfo fieldInfo;

	public Type fieldType;

	public bool isFind;

	public Dictionary<int, string> fieldValues = new Dictionary<int, string>();

	public int CompareTo(CsvTypeFieldInfo other)
	{
		return index.CompareTo(other.index);
	}

	public override string ToString()
	{
		return $"Index: {index}, Name: {name}";
	}
}
