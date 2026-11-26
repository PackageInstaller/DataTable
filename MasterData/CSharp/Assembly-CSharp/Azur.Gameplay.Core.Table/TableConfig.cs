using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Azur.Gameplay.Core.Table;

public static class TableConfig
{
	public const string TableVStringName = "TableConfig";

	public const string MMapPath = "Config/NewTableMMap/table_data.bytes";

	public static bool UseMMap = true;

	public const string Version = "1001";

	public static byte[] VersionBytes = Encoding.UTF8.GetBytes("1001");

	public static bool showErrorTips = false;

	public const bool UseNewTableTool = true;

	public const string ConfigFolderName = "AzurConfig";

	private static string s_editorConfigFolder;

	private static TDTableMetaData[] s_delayLoadTableArray;

	public static string editorConfigFolder
	{
		get
		{
			if (string.IsNullOrEmpty(s_editorConfigFolder))
			{
				s_editorConfigFolder = Path.GetFullPath(Path.Combine(Application.dataPath, "../../", "AzurConfig"));
			}
			return s_editorConfigFolder;
		}
	}

	public static TDTableMetaData[] preLoadTableArray => null;

	public static TDTableMetaData[] delayLoadTableArray
	{
		get
		{
			_ = s_delayLoadTableArray;
			return s_delayLoadTableArray;
		}
	}

	public static IEnumerable<object> GetAllTableInstances()
	{
		Type[] types = typeof(TableConfig).Assembly.GetTypes();
		Type[] array = types;
		foreach (Type type in array)
		{
			if (type.IsInterface || type.IsAbstract || type.IsGenericTypeDefinition || !IsSubclassOfTDBaseTable(type))
			{
				continue;
			}
			MethodInfo method = type.GetMethod("GetInstance", BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy, null, new Type[1] { typeof(bool) }, null);
			if (!(method == null) && !method.ContainsGenericParameters)
			{
				object obj = method.Invoke(null, new object[1] { false });
				if (obj != null)
				{
					yield return obj;
				}
			}
		}
	}

	private static bool IsSubclassOfTDBaseTable(Type type)
	{
		Type baseType = type.BaseType;
		while (baseType != null)
		{
			if (baseType.IsGenericType && baseType.GetGenericTypeDefinition() == typeof(TDBaseTable<, , >))
			{
				return true;
			}
			baseType = baseType.BaseType;
		}
		return false;
	}
}
