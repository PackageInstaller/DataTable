using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

internal static class ClassPoolCheckUtil
{
	private enum CheckKind
	{
		Equals,
		Delegate,
		Array,
		Enumerable,
		Recurse,
		Dynamic,
		Ignore
	}

	private sealed class TypeSnapshot
	{
		public FieldInfo[] Fields;

		public string[] DisplayNames;

		public CheckKind[] Kinds;

		public object[] TemplateValues;
	}

	private static readonly Dictionary<Type, TypeSnapshot> _snapshotCache = new Dictionary<Type, TypeSnapshot>();

	private static readonly Dictionary<Type, bool> _typeIgnoreCache = new Dictionary<Type, bool>();

	private static readonly HashSet<FieldInfo> _reportedFields = new HashSet<FieldInfo>();

	private static readonly object _cacheLock = new object();

	public static void CheckPoolClassReset(Type type, object data, bool putBack)
	{
		try
		{
			TypeSnapshot orBuildSnapshot = GetOrBuildSnapshot(type);
			Dictionary<FieldInfo, string> dictionary = new Dictionary<FieldInfo, string>();
			CompareWithSnapshot(data, orBuildSnapshot, "", dictionary, new HashSet<object>());
			if (dictionary.Count == 0)
			{
				return;
			}
			foreach (KeyValuePair<FieldInfo, string> item in dictionary)
			{
				if (_reportedFields.Add(item.Key))
				{
					string arg = item.Value.Replace(">k__BackingField", "").Replace("<", "");
					if (putBack)
					{
						Debug.LogError($"[To程序]ClassPool Get Error: 对象属性没有被重置, Complete type = {type}, field = {arg}");
					}
					else
					{
						Debug.LogError($"[To程序]ClassPool Get Error: 对象回池后属性被改变, Complete type = {type}, field = {arg}");
					}
				}
			}
		}
		catch (Exception message)
		{
			Debug.LogError("ClassPool Get Error: Data is exception type = " + type.Name);
			Debug.LogError(message);
		}
	}

	private static TypeSnapshot GetOrBuildSnapshot(Type type)
	{
		lock (_cacheLock)
		{
			if (_snapshotCache.TryGetValue(type, out var value))
			{
				return value;
			}
			TypeSnapshot typeSnapshot = BuildSnapshot(type);
			_snapshotCache.Add(type, typeSnapshot);
			return typeSnapshot;
		}
	}

	private static TypeSnapshot BuildSnapshot(Type type)
	{
		List<FieldInfo> list = new List<FieldInfo>();
		CollectFields(type, list);
		int count = list.Count;
		TypeSnapshot typeSnapshot = new TypeSnapshot
		{
			Fields = list.ToArray(),
			DisplayNames = new string[count],
			Kinds = new CheckKind[count],
			TemplateValues = new object[count]
		};
		if (count == 0)
		{
			return typeSnapshot;
		}
		object obj = Activator.CreateInstance(type);
		for (int i = 0; i < count; i++)
		{
			FieldInfo fieldInfo = typeSnapshot.Fields[i];
			typeSnapshot.DisplayNames[i] = fieldInfo.Name;
			typeSnapshot.Kinds[i] = ClassifyField(fieldInfo.FieldType);
			typeSnapshot.TemplateValues[i] = fieldInfo.GetValue(obj);
		}
		return typeSnapshot;
	}

	private static void CollectFields(Type type, List<FieldInfo> result)
	{
		HashSet<string> hashSet = new HashSet<string>();
		Type type2 = type;
		while (type2 != null && type2.IsClass && type2 != typeof(object))
		{
			if (!IsTypeIgnored(type2))
			{
				HashSet<string> hashSet2 = null;
				PropertyInfo[] properties = type2.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (PropertyInfo propertyInfo in properties)
				{
					if (propertyInfo.IsDefined(typeof(ClassPoolCheckIgnore), inherit: true))
					{
						if (hashSet2 == null)
						{
							hashSet2 = new HashSet<string>();
						}
						hashSet2.Add("<" + propertyInfo.Name + ">k__BackingField");
					}
				}
				FieldInfo[] fields = type2.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in fields)
				{
					if (!fieldInfo.IsDefined(typeof(ClassPoolCheckIgnore), inherit: true) && !IsTypeIgnored(fieldInfo.FieldType) && (hashSet2 == null || !hashSet2.Contains(fieldInfo.Name)) && hashSet.Add(fieldInfo.Name))
					{
						result.Add(fieldInfo);
					}
				}
			}
			type2 = type2.BaseType;
		}
	}

	private static bool IsTypeIgnored(Type type)
	{
		lock (_cacheLock)
		{
			if (_typeIgnoreCache.TryGetValue(type, out var value))
			{
				return value;
			}
			bool flag = type.IsDefined(typeof(ClassPoolCheckIgnore), inherit: false);
			_typeIgnoreCache.Add(type, flag);
			return flag;
		}
	}

	private static CheckKind ClassifyField(Type fieldType)
	{
		if (fieldType == typeof(string))
		{
			return CheckKind.Equals;
		}
		if (fieldType.IsPrimitive || fieldType.IsEnum || fieldType == typeof(decimal))
		{
			return CheckKind.Equals;
		}
		if (typeof(Delegate).IsAssignableFrom(fieldType))
		{
			return CheckKind.Delegate;
		}
		if (fieldType.IsArray)
		{
			return CheckKind.Array;
		}
		if (typeof(IReusableClass).IsAssignableFrom(fieldType) || typeof(IConcurrentReusableClass).IsAssignableFrom(fieldType))
		{
			return CheckKind.Recurse;
		}
		if (typeof(IEnumerable).IsAssignableFrom(fieldType))
		{
			return CheckKind.Enumerable;
		}
		if (fieldType.IsClass && fieldType.Namespace != null && fieldType.Namespace.StartsWith("IQIGame"))
		{
			return CheckKind.Recurse;
		}
		if (fieldType.IsValueType)
		{
			return CheckKind.Equals;
		}
		return CheckKind.Dynamic;
	}

	private static CheckKind ClassifyRuntime(object value)
	{
		Type type = value.GetType();
		if (IsTypeIgnored(type))
		{
			return CheckKind.Ignore;
		}
		if (value is IReusableClass || value is IConcurrentReusableClass)
		{
			return CheckKind.Recurse;
		}
		if (value is string)
		{
			return CheckKind.Equals;
		}
		if (value is Array)
		{
			return CheckKind.Array;
		}
		if (value is Delegate)
		{
			return CheckKind.Delegate;
		}
		if (value is IEnumerable)
		{
			return CheckKind.Enumerable;
		}
		string text = type.Namespace;
		if (text != null && text.StartsWith("IQIGame"))
		{
			return CheckKind.Recurse;
		}
		return CheckKind.Equals;
	}

	private static void CompareWithSnapshot(object obj, TypeSnapshot snapshot, string prefix, Dictionary<FieldInfo, string> errors, HashSet<object> visited)
	{
		if (visited.Add(obj))
		{
			FieldInfo[] fields = snapshot.Fields;
			string[] displayNames = snapshot.DisplayNames;
			CheckKind[] kinds = snapshot.Kinds;
			object[] templateValues = snapshot.TemplateValues;
			for (int i = 0; i < fields.Length; i++)
			{
				FieldInfo fieldInfo = fields[i];
				object value = fieldInfo.GetValue(obj);
				object template = templateValues[i];
				CompareValue(value, template, kinds[i], prefix + displayNames[i], fieldInfo, errors, visited);
			}
		}
	}

	private static void CompareNested(object current, object template, string prefix, Dictionary<FieldInfo, string> errors, HashSet<object> visited)
	{
		if (visited.Add(current))
		{
			TypeSnapshot orBuildSnapshot = GetOrBuildSnapshot(current.GetType());
			FieldInfo[] fields = orBuildSnapshot.Fields;
			string[] displayNames = orBuildSnapshot.DisplayNames;
			CheckKind[] kinds = orBuildSnapshot.Kinds;
			for (int i = 0; i < fields.Length; i++)
			{
				FieldInfo fieldInfo = fields[i];
				object value = fieldInfo.GetValue(current);
				object value2 = fieldInfo.GetValue(template);
				CompareValue(value, value2, kinds[i], prefix + displayNames[i], fieldInfo, errors, visited);
			}
		}
	}

	private static void CompareValue(object current, object template, CheckKind kind, string path, FieldInfo field, Dictionary<FieldInfo, string> errors, HashSet<object> visited)
	{
		if (kind == CheckKind.Dynamic)
		{
			object obj = current ?? template;
			if (obj == null)
			{
				return;
			}
			kind = ClassifyRuntime(obj);
		}
		if (kind == CheckKind.Ignore)
		{
			return;
		}
		if (current == null)
		{
			if (template != null)
			{
				errors.TryAdd(field, path);
			}
			return;
		}
		if (template == null)
		{
			errors.TryAdd(field, path);
			return;
		}
		switch (kind)
		{
		case CheckKind.Recurse:
			CompareNested(current, template, path + "->", errors, visited);
			break;
		case CheckKind.Delegate:
			if (((Delegate)current).Method != ((Delegate)template).Method)
			{
				errors.TryAdd(field, path);
			}
			break;
		case CheckKind.Array:
			if (!AreArraysEqual((Array)current, (Array)template))
			{
				errors.TryAdd(field, path);
			}
			break;
		case CheckKind.Enumerable:
			if (!AreIteratorsEqual(((IEnumerable)current).GetEnumerator(), ((IEnumerable)template).GetEnumerator()))
			{
				errors.TryAdd(field, path);
			}
			break;
		default:
			if (!object.Equals(current, template))
			{
				errors.TryAdd(field, path);
			}
			break;
		}
	}

	private static bool AreArraysEqual(Array array1, Array array2)
	{
		if (array1.Rank != array2.Rank)
		{
			return false;
		}
		if (array1.Length != array2.Length)
		{
			return false;
		}
		for (int i = 0; i < array1.Length; i++)
		{
			object value = array1.GetValue(i);
			object value2 = array2.GetValue(i);
			if (value != null || value2 != null)
			{
				if (value == null || value2 == null)
				{
					return false;
				}
				if (value.GetType().IsArray && value2.GetType().IsArray && !AreArraysEqual((Array)value, (Array)value2))
				{
					return false;
				}
				if (!value.Equals(value2))
				{
					return false;
				}
			}
		}
		return true;
	}

	private static bool AreIteratorsEqual(IEnumerator iterator1, IEnumerator iterator2)
	{
		while (iterator1.MoveNext())
		{
			if (!iterator2.MoveNext() || !object.Equals(iterator1.Current, iterator2.Current))
			{
				return false;
			}
		}
		return !iterator2.MoveNext();
	}

	public static void Test()
	{
		CPCT_AllKinds cPCT_AllKinds = ClassPool.Get<CPCT_AllKinds>();
		cPCT_AllKinds.IntField = 42;
		cPCT_AllKinds.StringField = "hello";
		cPCT_AllKinds.EnumField = CPCT_Enum.B;
		cPCT_AllKinds.Callback = (int i) =>
		{
		};
		cPCT_AllKinds.IntArray = new int[3] { 1, 2, 3 };
		cPCT_AllKinds.IntList.Add(7);
		cPCT_AllKinds.NestedRef.Value = 9;
		ClassPool.PutAutoType(cPCT_AllKinds);
		CPCT_BadInt cPCT_BadInt = ClassPool.Get<CPCT_BadInt>();
		cPCT_BadInt.Value = 1;
		ClassPool.PutAutoType(cPCT_BadInt);
		CPCT_BadString cPCT_BadString = ClassPool.Get<CPCT_BadString>();
		cPCT_BadString.Text = "x";
		ClassPool.PutAutoType(cPCT_BadString);
		CPCT_BadEnum cPCT_BadEnum = ClassPool.Get<CPCT_BadEnum>();
		cPCT_BadEnum.E = CPCT_Enum.C;
		ClassPool.PutAutoType(cPCT_BadEnum);
		CPCT_BadDelegate cPCT_BadDelegate = ClassPool.Get<CPCT_BadDelegate>();
		cPCT_BadDelegate.OnDone = (Action)Delegate.Combine(cPCT_BadDelegate.OnDone, (Action)(() =>
		{
		}));
		ClassPool.PutAutoType(cPCT_BadDelegate);
		CPCT_BadArrayNull cPCT_BadArrayNull = ClassPool.Get<CPCT_BadArrayNull>();
		cPCT_BadArrayNull.Arr = new int[1] { 1 };
		ClassPool.PutAutoType(cPCT_BadArrayNull);
		CPCT_BadArrayContent cPCT_BadArrayContent = ClassPool.Get<CPCT_BadArrayContent>();
		cPCT_BadArrayContent.Arr[0] = 9;
		ClassPool.PutAutoType(cPCT_BadArrayContent);
		CPCT_BadList cPCT_BadList = ClassPool.Get<CPCT_BadList>();
		cPCT_BadList.List.Add(1);
		ClassPool.PutAutoType(cPCT_BadList);
		CPCT_BadNested cPCT_BadNested = ClassPool.Get<CPCT_BadNested>();
		cPCT_BadNested.Inner.Value = 9;
		ClassPool.PutAutoType(cPCT_BadNested);
		CPCT_BadDynamic cPCT_BadDynamic = ClassPool.Get<CPCT_BadDynamic>();
		cPCT_BadDynamic.Field = "xyz";
		ClassPool.PutAutoType(cPCT_BadDynamic);
		ClassPool.PutAutoType(ClassPool.Get<CPCT_BadNullVsTemplate>());
		CPCT_PostPutLeak cPCT_PostPutLeak = ClassPool.Get<CPCT_PostPutLeak>();
		ClassPool.PutAutoType(cPCT_PostPutLeak);
		cPCT_PostPutLeak.IntField = 999;
		ClassPool.PutAutoType(ClassPool.Get<CPCT_PostPutLeak>());
		CPCT_Ignore cPCT_Ignore = ClassPool.Get<CPCT_Ignore>();
		cPCT_Ignore.IgnoredField = 7;
		cPCT_Ignore.IgnoredProp = 8;
		cPCT_Ignore.CheckedField = 0;
		ClassPool.PutAutoType(cPCT_Ignore);
		CPCT_IgnoreWholeClass cPCT_IgnoreWholeClass = ClassPool.Get<CPCT_IgnoreWholeClass>();
		cPCT_IgnoreWholeClass.Value = 7;
		cPCT_IgnoreWholeClass.Text = "dirty";
		ClassPool.PutAutoType(cPCT_IgnoreWholeClass);
		CPCT_IgnoreRefHolder cPCT_IgnoreRefHolder = ClassPool.Get<CPCT_IgnoreRefHolder>();
		cPCT_IgnoreRefHolder.Ref.Value = 7;
		cPCT_IgnoreRefHolder.DynamicRef = new CPCT_IgnoredRef
		{
			Value = 8
		};
		ClassPool.PutAutoType(cPCT_IgnoreRefHolder);
		CPCT_BadDerivedFromIgnoredBase cPCT_BadDerivedFromIgnoredBase = ClassPool.Get<CPCT_BadDerivedFromIgnoredBase>();
		cPCT_BadDerivedFromIgnoredBase.BaseValue = 1;
		cPCT_BadDerivedFromIgnoredBase.DerivedValue = 2;
		ClassPool.PutAutoType(cPCT_BadDerivedFromIgnoredBase);
		ClassPool.PutAutoType(ClassPool.Get<CPCT_CycleSelf>());
		CPCT_BadDerived cPCT_BadDerived = ClassPool.Get<CPCT_BadDerived>();
		cPCT_BadDerived.Base = 1;
		cPCT_BadDerived.Derived = 2;
		ClassPool.PutAutoType(cPCT_BadDerived);
	}
}
