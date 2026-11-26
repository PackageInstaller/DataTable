using System;
using System.Collections.Generic;
using System.Reflection;
using Azur.Gameplay.Log;

namespace Lens.Framework.Utility;

public static class CaptureFieldBlockList
{
	private readonly struct BlockedField(FieldInfo value, FieldInfo valid)
	{
		public readonly FieldInfo Value = value;

		public readonly FieldInfo Valid = valid;

		public readonly object DefaultValue = (value.FieldType.IsValueType ? Activator.CreateInstance(value.FieldType) : null);
	}

	private static readonly (Type Controller, Type DataType, string[] Fields)[] k_declares;

	private static readonly Dictionary<Type, Dictionary<Type, BlockedField[]>> s_blockByController;

	private static readonly Dictionary<Type, Dictionary<string, HashSet<string>>> s_hiddenByController;

	static CaptureFieldBlockList()
	{
		k_declares = new (Type, Type, string[])[1] { (typeof(MultiPlatformPrefabConfig), typeof(LTextMeshProUGUIData), new string[1] { "wordsKey" }) };
		s_blockByController = new Dictionary<Type, Dictionary<Type, BlockedField[]>>();
		s_hiddenByController = new Dictionary<Type, Dictionary<string, HashSet<string>>>();
		(Type, Type, string[])[] array = k_declares;
		for (int i = 0; i < array.Length; i++)
		{
			(Type, Type, string[]) tuple = array[i];
			Type item = tuple.Item1;
			Type item2 = tuple.Item2;
			string[] item3 = tuple.Item3;
			List<BlockedField> list = new List<BlockedField>(item3.Length);
			HashSet<string> hashSet = new HashSet<string>();
			string[] array2 = item3;
			foreach (string text in array2)
			{
				FieldInfo field = item2.GetField(text, BindingFlags.Instance | BindingFlags.Public);
				FieldInfo field2 = item2.GetField(text + "IsValid", BindingFlags.Instance | BindingFlags.Public);
				if (field == null || field2 == null || field2.FieldType != typeof(bool))
				{
					MJLog.LogError("[CaptureFieldBlockList] {0}.{1} 屏蔽声明无效：字段或配套的 {2}IsValid 不存在", item2.Name, text, text);
					continue;
				}
				list.Add(new BlockedField(field, field2));
				hashSet.Add(text);
			}
			if (list.Count != 0)
			{
				if (!s_blockByController.TryGetValue(item, out var value))
				{
					s_blockByController.set_Item(item, value = new Dictionary<Type, BlockedField[]>());
				}
				value.set_Item(item2, list.ToArray());
				if (!s_hiddenByController.TryGetValue(item, out var value2))
				{
					s_hiddenByController.set_Item(item, value2 = new Dictionary<string, HashSet<string>>());
				}
				value2.set_Item(MakeGroupTitle(item2), hashSet);
			}
		}
	}

	public static void Block(Type controllerType, ICaptureData data)
	{
		if (data != null && !(controllerType == null) && s_blockByController.TryGetValue(controllerType, out var value) && value.TryGetValue(data.GetType(), out var value2))
		{
			for (int i = 0; i < value2.Length; i++)
			{
				value2[i].Valid.SetValue(data, false);
				value2[i].Value.SetValue(data, value2[i].DefaultValue);
			}
		}
	}

	public static HashSet<string> GetHiddenFields(Type controllerType, string groupTitle)
	{
		if (controllerType == null || string.IsNullOrEmpty(groupTitle))
		{
			return null;
		}
		if (!s_hiddenByController.TryGetValue(controllerType, out var value))
		{
			return null;
		}
		if (!value.TryGetValue(groupTitle, out var value2))
		{
			return null;
		}
		return value2;
	}

	private static string MakeGroupTitle(Type dataType)
	{
		string text = dataType.Name;
		if (text.EndsWith("Data", StringComparison.Ordinal))
		{
			text = text.Substring(0, text.Length - "Data".Length);
		}
		return text + "：";
	}
}
