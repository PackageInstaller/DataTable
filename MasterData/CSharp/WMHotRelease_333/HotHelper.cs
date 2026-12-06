using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using ILRuntime.CLR.TypeSystem;
using ILRuntime.Mono.Cecil;
using ILRuntime.Mono.Collections.Generic;
using ILRuntime.Reflection;
using ILRuntime.Runtime.Intepreter;
using UnityEngine;

public class HotHelper
{
	public static Type TypeString = typeof(string);

	public static Type TypeInt = typeof(int);

	public static Type TypeBool = typeof(bool);

	public static Type TypeFloat = typeof(float);

	public static Type TypeLong = typeof(long);

	public static Type TypeDouble = typeof(double);

	public static Type TypeUInt = typeof(uint);

	public static Type TypeShort = typeof(short);

	public static Type TypeVector3 = typeof(Vector3);

	public static Type TypeVector2 = typeof(Vector2);

	public static Type TypeColor = typeof(Color);

	public static Type TypeUnityObject = typeof(UnityEngine.Object);

	public static Type TypeGameObject = typeof(GameObject);

	public static Type TypeComponent = typeof(Component);

	public static Type TypeList = typeof(List<>);

	public static Type TypeIEnumerator = typeof(IEnumerator);

	public static Type TypeWMInt = typeof(WMInt);

	public static Type TypeWMBool = typeof(WMBool);

	public static Type TypeWMFloat = typeof(WMFloat);

	public static Type TypeWMLong = typeof(WMLong);

	private static Type serilizeFieldType = typeof(SerializeField);

	private static List<string> emptyExcludeFieldNames = new List<string>();

	private static object[] emptyObjects = new object[0];

	public static object ParseEnum(Type type, string enumStr)
	{
		object obj = Enum.Parse(type, enumStr);
		if (WMHotAppDomain.HotType == WMHotType.ILRuntime)
		{
			return (!type.AssemblyQualifiedName.Contains("Assembly-CSharp")) ? ((object)(int)obj) : obj;
		}
		return (int)obj;
	}

	public static Vector3 ParseVector3(string strV3)
	{
		strV3 = strV3.Replace("(", string.Empty).Replace(")", string.Empty);
		string[] array = strV3.Split(',');
		return new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
	}

	public static Vector2 ParseVector2(string strV2)
	{
		strV2 = strV2.Replace("(", string.Empty).Replace(")", string.Empty);
		string[] array = strV2.Split(',');
		return new Vector2(float.Parse(array[0]), float.Parse(array[1]));
	}

	public static Color ParseColor4(string strColor4)
	{
		strColor4 = strColor4.Replace("RGBA(", string.Empty).Replace(")", string.Empty);
		string[] array = strColor4.Split(',');
		return new Color(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
	}

	public static Type GetElementByList(FieldInfo fieldInfo)
	{
		Type fieldType = fieldInfo.FieldType;
		if (fieldType is ILRuntimeWrapperType)
		{
			fieldType = fieldType.Assembly.GetType(fieldType.FullName);
			Type type = fieldType.GetGenericArguments()[0];
			if (type == typeof(ILTypeInstance))
			{
				ILRuntimeFieldInfo iLRuntimeFieldInfo = fieldInfo as ILRuntimeFieldInfo;
				KeyValuePair<string, IType>[] genericArguments = iLRuntimeFieldInfo.ILFieldType.GenericArguments;
				return genericArguments[0].Value.ReflectionType;
			}
			return type;
		}
		return fieldType.GetGenericArguments()[0];
	}

	public static List<FieldInfo> GetPublicFields(Type destType, Type excludeBaseType = null, List<string> excludeFieldNames = null)
	{
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		List<FieldInfo> list = new List<FieldInfo>();
		if (excludeFieldNames == null)
		{
			emptyExcludeFieldNames.Clear();
			excludeFieldNames = emptyExcludeFieldNames;
		}
		if (destType is ILRuntimeType)
		{
			TypeDefinition typeDefinition = ((ILRuntimeType)destType).ILType.TypeDefinition;
			Collection<FieldDefinition> fields = typeDefinition.Fields;
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			for (int i = 0; i < fields.Count; i++)
			{
				list2.Add(fields.get_Item(i).Name);
				if (fields.get_Item(i).IsPublic && !fields.get_Item(i).IsStatic)
				{
					list3.Add(fields.get_Item(i).Name);
				}
			}
			FieldInfo[] fields2 = destType.GetFields(bindingAttr);
			for (int j = 0; j < fields2.Length; j++)
			{
				if (!excludeFieldNames.Contains(fields2[j].Name) && (list3.Contains(fields2[j].Name) || (fields2[j].IsDefined(serilizeFieldType) && list2.Contains(fields2[j].Name))))
				{
					list.Add(fields2[j]);
				}
			}
		}
		else
		{
			FieldInfo[] fields3 = destType.GetFields(bindingAttr);
			for (int k = 0; k < fields3.Length; k++)
			{
				if (!excludeFieldNames.Contains(fields3[k].Name) && (fields3[k].IsPublic || fields3[k].IsDefined(serilizeFieldType)))
				{
					list.Add(fields3[k]);
				}
			}
		}
		Type baseType = destType.BaseType;
		if (baseType != null && (excludeBaseType == null || baseType != excludeBaseType))
		{
			for (int l = 0; l < list.Count; l++)
			{
				excludeFieldNames.Add(list.get_Item(l).Name);
			}
			list.AddRange(GetPublicFields(baseType, excludeBaseType, excludeFieldNames));
		}
		return list;
	}

	public static object InvokeWithFixedILBug(object obj, MethodInfo method, object[] objectParams = null)
	{
		if (method != null)
		{
			if (objectParams == null)
			{
				objectParams = emptyObjects;
			}
			return method.Invoke(obj, objectParams);
		}
		return null;
	}

	public static void UnloadAllHotObjects()
	{
		GameObject[] array = UnityEngine.Object.FindObjectsOfType<GameObject>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].transform.parent == null && array[i].GetComponent<HotBehaviourRef>() != null)
			{
				UnityEngine.Object.Destroy(array[i]);
			}
		}
	}

	public static string TimeMan(int zoneOffset, long timeUnix, string format = "yyyy-MM-dd HH:mm:ss")
	{
		if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			string[] array = format.Split(':');
			return array[0] + ":" + WMUtilTime.TimeMan(zoneOffset, timeUnix, array[1]);
		}
		return WMUtilTime.TimeMan(zoneOffset, timeUnix, format);
	}
}
