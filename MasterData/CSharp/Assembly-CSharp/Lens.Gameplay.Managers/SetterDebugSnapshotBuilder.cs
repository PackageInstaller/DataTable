using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public static class SetterDebugSnapshotBuilder
{
	internal interface ISetterDebugAdapter
	{
		void BuildSnapshot(ISetter setter, SetterDebugSnapshot snapshot);

		bool Cancel(ISetter setter, object layer);
	}

	private sealed class SetterDebugAdapter<TVal, TLayer> : ISetterDebugAdapter
	{
		public void BuildSnapshot(ISetter setter, SetterDebugSnapshot snapshot)
		{
			Setter<TVal, TLayer> setter2 = (Setter<TVal, TLayer>)setter;
			BuildCurrentData(setter2, snapshot);
			snapshot.strategyText = $"Strategy: {setter2.strategy}";
			BuildConflictList(setter2, snapshot);
		}

		public bool Cancel(ISetter setter, object layer)
		{
			return ((Setter<TVal, TLayer>)setter).Cancel((TLayer)layer);
		}

		private static void BuildCurrentData(Setter<TVal, TLayer> setter, SetterDebugSnapshot snapshot)
		{
			if (!setter.hasValue)
			{
				snapshot.defaultText = "Default: " + FormatValue(setter.defaultVal);
				return;
			}
			snapshot.hasCurrentLine = true;
			snapshot.currentLine = CreateDataLineSnapshot("Value", setter.value, setter.layer, setter.priority, null);
		}

		private static void BuildConflictList(Setter<TVal, TLayer> setter, SetterDebugSnapshot snapshot)
		{
			int num = (snapshot.conflictCount = setter.conflictCount);
			if (num > 0)
			{
				snapshot.conflictTitle = $"Conflict List ({num})";
				foreach (SetterData<TVal, TLayer> conflict in setter.conflicts)
				{
					snapshot.AddConflictLine(CreateDataLineSnapshot("Value", conflict.value, conflict.layer, conflict.priority, conflict.status));
				}
			}
		}
	}

	private sealed class SetterReflectionInfo
	{
		public bool isValid;

		public Type valueType;

		public Type layerType;

		public ISetterDebugAdapter drawAdapter;
	}

	private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly Dictionary<Type, SetterReflectionInfo> s_infoCache = new Dictionary<Type, SetterReflectionInfo>();

	private static readonly Dictionary<Type, FieldInfo[]> s_normalArgsFieldCache = new Dictionary<Type, FieldInfo[]>();

	public static SetterDebugSnapshot CreateSnapshot(string title, ISetter setter, int foldKey)
	{
		SetterDebugSnapshot setterDebugSnapshot = new SetterDebugSnapshot(title, setter, foldKey);
		if (setter == null)
		{
			setterDebugSnapshot.headerText = title + "-null";
			return setterDebugSnapshot;
		}
		SetterReflectionInfo info = GetInfo(setter.GetType());
		string text = (setter.hasValue ? "hasValue" : "defaultValue");
		setterDebugSnapshot.headerText = title + "-" + text;
		if (!info.isValid)
		{
			setterDebugSnapshot.invalidTypeText = "Type: " + setter.GetType().Name;
			return setterDebugSnapshot;
		}
		setterDebugSnapshot.isValid = true;
		setterDebugSnapshot.drawAdapter = info.drawAdapter;
		info.drawAdapter.BuildSnapshot(setter, setterDebugSnapshot);
		return setterDebugSnapshot;
	}

	public static Type GetValueType(ISetter setter)
	{
		if (setter == null)
		{
			return null;
		}
		return GetInfo(setter.GetType()).valueType;
	}

	public static int GetFoldKey(ISetter setter, int fallback)
	{
		if (setter is ITokenSetter { tokenId: var tokenId })
		{
			return (int)(tokenId ^ (tokenId >> 32));
		}
		return setter?.GetHashCode() ?? fallback;
	}

	public static string GetSetterDisplayName(ISetter setter)
	{
		if (setter == null)
		{
			return "null";
		}
		if (!TryGetPropertyId(setter, out var propertyId))
		{
			return setter.GetType().Name;
		}
		string arg = GetValueType(setter)?.Name ?? setter.GetType().Name;
		if (Enum.IsDefined(typeof(ERenderId), propertyId))
		{
			return $"{(ERenderId)propertyId} ({arg})";
		}
		return $"CustomProp {propertyId} ({arg})";
	}

	internal static string FormatValue(object value)
	{
		if (value == null)
		{
			return "null";
		}
		if (value is UnityEngine.Object obj)
		{
			if (!obj)
			{
				return "null";
			}
			return obj.name;
		}
		if (value is float num)
		{
			return num.ToString("0.###");
		}
		if (value is double num2)
		{
			return num2.ToString("0.###");
		}
		if (value is Vector2 vector)
		{
			return $"({vector.x:0.###}, {vector.y:0.###})";
		}
		if (value is Vector3 vector2)
		{
			return $"({vector2.x:0.###}, {vector2.y:0.###}, {vector2.z:0.###})";
		}
		if (value is Vector4 vector3)
		{
			return $"({vector3.x:0.###}, {vector3.y:0.###}, {vector3.z:0.###}, {vector3.w:0.###})";
		}
		if (value is Color color)
		{
			return $"({color.r:0.##},{color.g:0.##},{color.b:0.##},{color.a:0.##})";
		}
		Type type = value.GetType();
		if (type.IsGenericType && type.Name.StartsWith("NormalArgs", StringComparison.Ordinal))
		{
			return FormatNormalArgs(value, type);
		}
		if (type.IsValueType && !type.IsPrimitive && !type.IsEnum && type.Namespace == typeof(EffectUtility).Namespace)
		{
			return type.Name;
		}
		return value.ToString();
	}

	private static SetterDataLineSnapshot CreateDataLineSnapshot(string valueLabel, object value, object layer, object priority, object status)
	{
		return new SetterDataLineSnapshot(valueLabel + ": " + FormatValue(value), "Layer: " + FormatValue(layer), "Priority: " + FormatValue(priority), (status != null) ? $"Status: {status}" : null, layer);
	}

	private static string FormatNormalArgs(object value, Type type)
	{
		FieldInfo[] normalArgsFields = GetNormalArgsFields(type);
		if (normalArgsFields.Length == 0)
		{
			return string.Empty;
		}
		string text = FormatValue(normalArgsFields[0].GetValue(value));
		if (normalArgsFields.Length == 1)
		{
			return text;
		}
		string text2 = FormatValue(normalArgsFields[1].GetValue(value));
		if (normalArgsFields.Length == 2)
		{
			return text + ", " + text2;
		}
		string text3 = FormatValue(normalArgsFields[2].GetValue(value));
		if (normalArgsFields.Length == 3)
		{
			return text + ", " + text2 + ", " + text3;
		}
		string text4 = FormatValue(normalArgsFields[3].GetValue(value));
		return text + ", " + text2 + ", " + text3 + ", " + text4;
	}

	private static FieldInfo[] GetNormalArgsFields(Type type)
	{
		if (s_normalArgsFieldCache.TryGetValue(type, out var value))
		{
			return value;
		}
		FieldInfo[] array = new FieldInfo[4];
		int num = 0;
		for (int i = 1; i <= array.Length; i++)
		{
			FieldInfo field = type.GetField($"v{i}", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field == null)
			{
				break;
			}
			array[num++] = field;
		}
		if (num == 0)
		{
			value = Array.Empty<FieldInfo>();
		}
		else if (num == array.Length)
		{
			value = array;
		}
		else
		{
			value = new FieldInfo[num];
			Array.Copy(array, value, num);
		}
		s_normalArgsFieldCache.Add(type, value);
		return value;
	}

	private static SetterReflectionInfo GetInfo(Type setterType)
	{
		if (s_infoCache.TryGetValue(setterType, out var value))
		{
			return value;
		}
		value = new SetterReflectionInfo();
		Type type = FindSetterBase(setterType);
		if (type != null)
		{
			Type[] genericArguments = type.GetGenericArguments();
			value.valueType = genericArguments[0];
			value.layerType = genericArguments[1];
			Type type2 = typeof(SetterDebugAdapter<, >).MakeGenericType(value.valueType, value.layerType);
			value.drawAdapter = (ISetterDebugAdapter)Activator.CreateInstance(type2, nonPublic: true);
			value.isValid = value.drawAdapter != null;
		}
		s_infoCache.Add(setterType, value);
		return value;
	}

	private static Type FindSetterBase(Type type)
	{
		while (type != null)
		{
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Setter<, >))
			{
				return type;
			}
			type = type.BaseType;
		}
		return null;
	}

	private static bool TryGetPropertyId(ISetter setter, out int propertyId)
	{
		PropertyInfo property = setter.GetType().GetProperty("propertyId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (property != null && property.GetValue(setter) is int num)
		{
			propertyId = num;
			return true;
		}
		propertyId = 0;
		return false;
	}
}
