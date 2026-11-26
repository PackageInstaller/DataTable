using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace Lens.Framework.Utility;

public static class ReflectionUtility
{
	private static readonly Dictionary<Type, List<Type>> s_CachedSelfAndBaseTypesMap = new Dictionary<Type, List<Type>>();

	private static readonly Dictionary<Type, Dictionary<string, MemberInfo>> s_CachedTypeMemberInfoMap = new Dictionary<Type, Dictionary<string, MemberInfo>>();

	private static readonly Dictionary<Type, Dictionary<Type, Attribute[]>> s_CachedTypeAttributesMap = new Dictionary<Type, Dictionary<Type, Attribute[]>>();

	private static readonly Dictionary<Type, Dictionary<MemberInfo, Dictionary<Type, Attribute[]>>> s_CachedTypeMemberAttributesMap = new Dictionary<Type, Dictionary<MemberInfo, Dictionary<Type, Attribute[]>>>();

	public static List<Type> GetSubClasses(this Type baseType)
	{
		List<Type> list = new List<Type>();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			list.AddRange(from type in assembly.GetTypes()
				where type.IsSubclassOf(baseType) && !type.IsAbstract
				select type);
		}
		return list;
	}

	private static List<Type> GetSelfAndBaseTypes(this Type targetType)
	{
		if (!s_CachedSelfAndBaseTypesMap.ContainsKey(targetType))
		{
			List<Type> list = new List<Type> { targetType };
			while (list.First().BaseType != null)
			{
				list.Insert(0, list.First().BaseType);
			}
			list.AddRange(targetType.GetInterfaces());
			s_CachedSelfAndBaseTypesMap.Add(targetType, list);
		}
		return s_CachedSelfAndBaseTypesMap.get_Item(targetType);
	}

	public static bool IsChildTypeOf(this Type child, Type parent)
	{
		if (child == parent)
		{
			return true;
		}
		if (parent.IsAssignableFrom(child))
		{
			return true;
		}
		if (child.IsSubClassOfRawGeneric(parent))
		{
			return true;
		}
		return false;
	}

	public static bool IsSubClassOfRawGeneric(this Type type, Type genericType)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (genericType == null)
		{
			throw new ArgumentNullException("genericType");
		}
		while (type != null && type != typeof(object))
		{
			if (IsTheRawGenericType(type))
			{
				return true;
			}
			type = type.BaseType;
		}
		return false;
		bool IsTheRawGenericType(Type test)
		{
			return genericType == (test.IsGenericType ? test.GetGenericTypeDefinition() : test);
		}
	}

	public static bool TryGetGenericArgumentType(this Type type, Type genericType, out List<Type> genericArgumentTypes)
	{
		genericArgumentTypes = new List<Type>();
		foreach (Type selfAndBaseType in type.GetSelfAndBaseTypes())
		{
			if (selfAndBaseType.IsGenericType && selfAndBaseType.GetGenericTypeDefinition() == genericType)
			{
				genericArgumentTypes.Add(selfAndBaseType.GetGenericArguments()[selfAndBaseType.GetGenericArguments().Length - 1]);
			}
		}
		return genericArgumentTypes.Count > 0;
	}

	public static FieldInfo GetFieldInfo(this object target, string fieldName)
	{
		return target.GetMember(fieldName) as FieldInfo;
	}

	public static PropertyInfo GetPropertyInfo(this object target, string propertyName)
	{
		return target.GetMember(propertyName) as PropertyInfo;
	}

	public static MethodInfo GetMethodInfo(this object target, string methodName)
	{
		return target.GetMember(methodName) as MethodInfo;
	}

	public static MemberInfo GetMember(this object target, string memberName)
	{
		return target.GetMemberMap().GetValueOrDefault(memberName);
	}

	public static void GetAllFields(this object target, List<FieldInfo> fieldInfos)
	{
		fieldInfos.Clear();
		foreach (MemberInfo value in target.GetMemberMap().Values)
		{
			if (value is FieldInfo item)
			{
				fieldInfos.Add(item);
			}
		}
	}

	public static void GetAllProperties(this object target, List<PropertyInfo> propertyInfos)
	{
		propertyInfos.Clear();
		foreach (MemberInfo value in target.GetMemberMap().Values)
		{
			if (value is PropertyInfo item)
			{
				propertyInfos.Add(item);
			}
		}
	}

	public static void GetAllMethods(this object target, List<MethodInfo> methodInfos)
	{
		methodInfos.Clear();
		foreach (MemberInfo value in target.GetMemberMap().Values)
		{
			if (value is MethodInfo item)
			{
				methodInfos.Add(item);
			}
		}
	}

	public static Dictionary<string, MemberInfo> GetMemberMap(this object target)
	{
		Type type = (target as Type) ?? target.GetType();
		if (!s_CachedTypeMemberInfoMap.TryGetValue(type, out var value))
		{
			value = new Dictionary<string, MemberInfo>();
			foreach (Type selfAndBaseType in type.GetSelfAndBaseTypes())
			{
				if (!selfAndBaseType.IsInterface)
				{
					MemberInfo[] members = selfAndBaseType.GetMembers(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
					foreach (MemberInfo memberInfo in members)
					{
						value.set_Item(memberInfo.Name, memberInfo);
					}
				}
			}
			s_CachedTypeMemberInfoMap.Add(type, value);
		}
		return value;
	}

	public static T GetFieldValue<T>(this object target, string fieldName)
	{
		return (T)(target.GetFieldInfo(fieldName)?.GetValue(target));
	}

	public static void SetFieldValue(this object target, string fieldName, object value)
	{
		target.GetFieldInfo(fieldName)?.SetValue(target, value);
	}

	public static Func<T, W> CreateFieldGetter<T, W>(string fieldName)
	{
		FieldInfo field = typeof(T).GetField(fieldName, BindingFlags.Instance | BindingFlags.Public);
		if (field == null)
		{
			throw new ArgumentException("Field '" + fieldName + "' not found on type '" + typeof(T).Name + "'");
		}
		DynamicMethod dynamicMethod = new DynamicMethod("Get" + fieldName, typeof(W), new Type[1] { typeof(T) }, typeof(ReflectionUtility).Module);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Ldfld, field);
		iLGenerator.Emit(OpCodes.Box, field.FieldType);
		iLGenerator.Emit(OpCodes.Ret);
		return (Func<T, W>)dynamicMethod.CreateDelegate(typeof(Func<T, W>));
	}

	public static Func<object, object> CreateFieldGetter(Type type, string fieldName)
	{
		FieldInfo field = type.GetField(fieldName);
		if (field == null)
		{
			throw new ArgumentException("Field '" + fieldName + "' not found on type '" + type.Name + "'");
		}
		DynamicMethod dynamicMethod = new DynamicMethod("Get" + fieldName, typeof(object), new Type[1] { typeof(object) }, typeof(ReflectionUtility).Module);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Castclass, type);
		iLGenerator.Emit(OpCodes.Ldfld, field);
		iLGenerator.Emit(OpCodes.Box, field.FieldType);
		iLGenerator.Emit(OpCodes.Ret);
		return (Func<object, object>)dynamicMethod.CreateDelegate(typeof(Func<object, object>));
	}

	public static Func<T, W> CreatePropertyGetter<T, W>(string propertyName)
	{
		PropertyInfo property = typeof(T).GetProperty(propertyName);
		if (property == null)
		{
			throw new ArgumentException("Property '" + propertyName + "' not found on type '" + typeof(T).Name + "'");
		}
		DynamicMethod dynamicMethod = new DynamicMethod("Get" + propertyName, typeof(W), new Type[1] { typeof(T) }, typeof(ReflectionUtility).Module);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Callvirt, property.GetGetMethod());
		iLGenerator.Emit(OpCodes.Box, property.PropertyType);
		iLGenerator.Emit(OpCodes.Ret);
		return (Func<T, W>)dynamicMethod.CreateDelegate(typeof(Func<T, W>));
	}

	public static Func<object, object> CreatePropertyGetter(Type type, string propertyName)
	{
		PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
		if (property == null)
		{
			throw new ArgumentException("Property '" + propertyName + "' not found on type '" + type.Name + "'");
		}
		DynamicMethod dynamicMethod = new DynamicMethod("Get" + propertyName, typeof(object), new Type[1] { typeof(object) }, typeof(ReflectionUtility).Module);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Castclass, type);
		iLGenerator.Emit(OpCodes.Callvirt, property.GetGetMethod());
		iLGenerator.Emit(OpCodes.Box, property.PropertyType);
		iLGenerator.Emit(OpCodes.Ret);
		return (Func<object, object>)dynamicMethod.CreateDelegate(typeof(Func<object, object>));
	}

	public static T GetAttribute<T>(this object target) where T : Attribute
	{
		T[] attributes = target.GetAttributes<T>();
		if (attributes.Length == 0)
		{
			return null;
		}
		return attributes[0];
	}

	public static T[] GetAttributes<T>(this object target) where T : Attribute
	{
		Type type = (target as Type) ?? target.GetType();
		if (!s_CachedTypeAttributesMap.ContainsKey(type))
		{
			s_CachedTypeAttributesMap.Add(type, new Dictionary<Type, Attribute[]>());
		}
		Type typeFromHandle = typeof(T);
		if (!s_CachedTypeAttributesMap.get_Item(type).ContainsKey(typeFromHandle))
		{
			Dictionary<Type, Attribute[]> dictionary = s_CachedTypeAttributesMap.get_Item(type);
			Attribute[] value = (T[])type.GetCustomAttributes(typeFromHandle, inherit: true);
			dictionary.Add(typeFromHandle, value);
		}
		return (T[])s_CachedTypeAttributesMap.get_Item(type).get_Item(typeFromHandle);
	}

	public static T GetMemberAttribute<T>(this object target, string fieldName) where T : Attribute
	{
		T[] memberAttributes = target.GetMemberAttributes<T>(fieldName);
		if (memberAttributes == null || memberAttributes.Length == 0)
		{
			return null;
		}
		return memberAttributes[0];
	}

	public static T[] GetMemberAttributes<T>(this object target, string fieldName) where T : Attribute
	{
		Type type = target.GetType();
		if (!s_CachedTypeMemberAttributesMap.ContainsKey(type))
		{
			s_CachedTypeMemberAttributesMap.Add(type, new Dictionary<MemberInfo, Dictionary<Type, Attribute[]>>());
		}
		MemberInfo member = target.GetMember(fieldName);
		if (member == null)
		{
			return null;
		}
		if (!s_CachedTypeMemberAttributesMap.get_Item(type).ContainsKey(member))
		{
			s_CachedTypeMemberAttributesMap.get_Item(type).Add(member, new Dictionary<Type, Attribute[]>());
		}
		Type typeFromHandle = typeof(T);
		if (!s_CachedTypeMemberAttributesMap.get_Item(type).get_Item(member).ContainsKey(typeFromHandle))
		{
			Dictionary<Type, Attribute[]> dictionary = s_CachedTypeMemberAttributesMap.get_Item(type).get_Item(member);
			Attribute[] value = (T[])member.GetCustomAttributes(typeFromHandle, inherit: true);
			dictionary.Add(typeFromHandle, value);
		}
		return (T[])s_CachedTypeMemberAttributesMap.get_Item(type).get_Item(member).get_Item(typeFromHandle);
	}
}
