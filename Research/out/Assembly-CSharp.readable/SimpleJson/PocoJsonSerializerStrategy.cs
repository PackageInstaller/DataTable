using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using SimpleJson.Reflection;

namespace SimpleJson;

[GeneratedCode("simple-json", "1.0.0")]
public class PocoJsonSerializerStrategy : IJsonSerializerStrategy
{
	internal IDictionary<Type, ReflectionUtils.ConstructorDelegate> ConstructorCache;

	internal IDictionary<Type, IDictionary<string, ReflectionUtils.GetDelegate>> GetCache;

	internal IDictionary<Type, IDictionary<string, KeyValuePair<Type, ReflectionUtils.SetDelegate>>> SetCache;

	internal static readonly Type[] EmptyTypes = new Type[0];

	internal static readonly Type[] ArrayConstructorParameterTypes = new Type[1] { typeof(int) };

	private static readonly string[] Iso8601Format = new string[3] { "yyyy-MM-dd\\THH:mm:ss.FFFFFFF\\Z", "yyyy-MM-dd\\THH:mm:ss\\Z", "yyyy-MM-dd\\THH:mm:ssK" };

	public PocoJsonSerializerStrategy()
	{
		ConstructorCache = new ReflectionUtils.ThreadSafeDictionary<Type, ReflectionUtils.ConstructorDelegate>(ContructorDelegateFactory);
		GetCache = new ReflectionUtils.ThreadSafeDictionary<Type, IDictionary<string, ReflectionUtils.GetDelegate>>(GetterValueFactory);
		SetCache = new ReflectionUtils.ThreadSafeDictionary<Type, IDictionary<string, KeyValuePair<Type, ReflectionUtils.SetDelegate>>>(SetterValueFactory);
	}

	protected virtual string MapClrMemberNameToJsonFieldName(string p1)
	{
		return p1;
	}

	internal virtual ReflectionUtils.ConstructorDelegate ContructorDelegateFactory(Type p1)
	{
		return ReflectionUtils.GetContructor(p1, p1.IsArray ? ArrayConstructorParameterTypes : EmptyTypes);
	}

	internal virtual IDictionary<string, ReflectionUtils.GetDelegate> GetterValueFactory(Type p1)
	{
		IDictionary<string, ReflectionUtils.GetDelegate> dictionary = new Dictionary<string, ReflectionUtils.GetDelegate>();
		foreach (PropertyInfo property in ReflectionUtils.GetProperties(p1))
		{
			if (property.CanRead)
			{
				MethodInfo getterMethodInfo = ReflectionUtils.GetGetterMethodInfo(property);
				if (!getterMethodInfo.IsStatic && getterMethodInfo.IsPublic)
				{
					dictionary.set_Item(MapClrMemberNameToJsonFieldName(property.Name), ReflectionUtils.GetGetMethod(property));
				}
			}
		}
		foreach (FieldInfo field in ReflectionUtils.GetFields(p1))
		{
			if (!field.IsStatic && field.IsPublic)
			{
				dictionary.set_Item(MapClrMemberNameToJsonFieldName(field.Name), ReflectionUtils.GetGetMethod(field));
			}
		}
		return dictionary;
	}

	internal virtual IDictionary<string, KeyValuePair<Type, ReflectionUtils.SetDelegate>> SetterValueFactory(Type p1)
	{
		IDictionary<string, KeyValuePair<Type, ReflectionUtils.SetDelegate>> dictionary = new Dictionary<string, KeyValuePair<Type, ReflectionUtils.SetDelegate>>();
		foreach (PropertyInfo property in ReflectionUtils.GetProperties(p1))
		{
			if (property.CanWrite)
			{
				MethodInfo setterMethodInfo = ReflectionUtils.GetSetterMethodInfo(property);
				if (!setterMethodInfo.IsStatic && setterMethodInfo.IsPublic)
				{
					dictionary.set_Item(MapClrMemberNameToJsonFieldName(property.Name), new KeyValuePair<Type, ReflectionUtils.SetDelegate>(property.PropertyType, ReflectionUtils.GetSetMethod(property)));
				}
			}
		}
		foreach (FieldInfo field in ReflectionUtils.GetFields(p1))
		{
			if (!field.IsInitOnly && !field.IsStatic && field.IsPublic)
			{
				dictionary.set_Item(MapClrMemberNameToJsonFieldName(field.Name), new KeyValuePair<Type, ReflectionUtils.SetDelegate>(field.FieldType, ReflectionUtils.GetSetMethod(field)));
			}
		}
		return dictionary;
	}

	public virtual bool TrySerializeNonPrimitiveObject(object p1, out object p2)
	{
		if (!TrySerializeKnownTypes(p1, out p2))
		{
			return TrySerializeUnknownTypes(p1, out p2);
		}
		return true;
	}

	public virtual object DeserializeObject(object p1, Type p2)
	{
		if (p2 == null)
		{
			throw new ArgumentNullException("type");
		}
		string text = p1 as string;
		if (p2 == typeof(Guid) && string.IsNullOrEmpty(text))
		{
			return default(Guid);
		}
		if (p1 == null)
		{
			return null;
		}
		object obj = null;
		if (text != null)
		{
			if (text.Length != 0)
			{
				if (p2 == typeof(DateTime) || (ReflectionUtils.IsNullableType(p2) && Nullable.GetUnderlyingType(p2) == typeof(DateTime)))
				{
					return DateTime.ParseExact(text, Iso8601Format, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
				}
				if (p2 == typeof(DateTimeOffset) || (ReflectionUtils.IsNullableType(p2) && Nullable.GetUnderlyingType(p2) == typeof(DateTimeOffset)))
				{
					return DateTimeOffset.ParseExact(text, Iso8601Format, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
				}
				if (p2 == typeof(Guid) || (ReflectionUtils.IsNullableType(p2) && Nullable.GetUnderlyingType(p2) == typeof(Guid)))
				{
					return new Guid(text);
				}
				if (p2 == typeof(Uri))
				{
					if (Uri.IsWellFormedUriString(text, UriKind.RelativeOrAbsolute) && Uri.TryCreate(text, UriKind.RelativeOrAbsolute, out var result))
					{
						return result;
					}
					return null;
				}
				if (p2 == typeof(string))
				{
					return text;
				}
				return Convert.ChangeType(text, p2, CultureInfo.InvariantCulture);
			}
			if (p2 == typeof(Guid))
			{
				obj = default(Guid);
			}
			else
			{
				obj = ((!ReflectionUtils.IsNullableType(p2) || !(Nullable.GetUnderlyingType(p2) == typeof(Guid))) ? text : null);
			}
			if (!ReflectionUtils.IsNullableType(p2) && Nullable.GetUnderlyingType(p2) == typeof(Guid))
			{
				return text;
			}
		}
		else if (p1 is bool)
		{
			return p1;
		}
		bool flag = p1 is long;
		bool flag2 = p1 is double;
		if ((flag && p2 == typeof(long)) || (flag2 && p2 == typeof(double)))
		{
			return p1;
		}
		if ((flag2 && p2 != typeof(double)) || (flag && p2 != typeof(long)))
		{
			obj = ((p2 == typeof(int) || p2 == typeof(long) || p2 == typeof(double) || p2 == typeof(float) || p2 == typeof(bool) || p2 == typeof(decimal) || p2 == typeof(byte) || p2 == typeof(short)) ? Convert.ChangeType(p1, p2, CultureInfo.InvariantCulture) : p1);
			if (ReflectionUtils.IsNullableType(p2))
			{
				return ReflectionUtils.ToNullableType(obj, p2);
			}
			return obj;
		}
		if (p1 is IDictionary<string, object> dictionary)
		{
			IDictionary<string, object> dictionary2 = dictionary;
			if (ReflectionUtils.IsTypeDictionary(p2))
			{
				Type[] genericTypeArguments = ReflectionUtils.GetGenericTypeArguments(p2);
				Type type = genericTypeArguments[0];
				Type type2 = genericTypeArguments[1];
				Type key = typeof(Dictionary<, >).MakeGenericType(type, type2);
				IDictionary dictionary3 = (IDictionary)ConstructorCache.get_Item(key)();
				foreach (KeyValuePair<string, object> item in dictionary2)
				{
					dictionary3.Add(item.Key, DeserializeObject(item.Value, type2));
				}
				obj = dictionary3;
			}
			else if (p2 == typeof(object))
			{
				obj = p1;
			}
			else
			{
				obj = ConstructorCache.get_Item(p2)();
				foreach (KeyValuePair<string, KeyValuePair<Type, ReflectionUtils.SetDelegate>> item2 in SetCache.get_Item(p2))
				{
					if (dictionary2.TryGetValue(item2.Key, out var value))
					{
						value = DeserializeObject(value, item2.Value.Key);
						item2.Value.Value(obj, value);
					}
				}
			}
		}
		else if (p1 is IList<object> list)
		{
			IList<object> list2 = list;
			IList list3 = null;
			if (p2.IsArray)
			{
				list3 = (IList)ConstructorCache.get_Item(p2)(list2.Count);
				int num = 0;
				foreach (object item3 in list2)
				{
					list3.set_Item(num++, DeserializeObject(item3, p2.GetElementType()));
				}
			}
			else if (ReflectionUtils.IsTypeGenericeCollectionInterface(p2) || ReflectionUtils.IsAssignableFrom(typeof(IList), p2))
			{
				Type genericListElementType = ReflectionUtils.GetGenericListElementType(p2);
				list3 = (IList)(ConstructorCache.get_Item(p2) ?? ConstructorCache.get_Item(typeof(List<>).MakeGenericType(genericListElementType)))(list2.Count);
				foreach (object item4 in list2)
				{
					list3.Add(DeserializeObject(item4, genericListElementType));
				}
			}
			obj = list3;
		}
		return obj;
	}

	protected virtual object SerializeEnum(Enum p1)
	{
		return Convert.ToDouble(p1, CultureInfo.InvariantCulture);
	}

	protected virtual bool TrySerializeKnownTypes(object p1, out object p2)
	{
		bool result = true;
		if (p1 is DateTime)
		{
			p2 = ((DateTime)p1).ToUniversalTime().ToString(Iso8601Format[0], CultureInfo.InvariantCulture);
		}
		else if (p1 is DateTimeOffset)
		{
			p2 = ((DateTimeOffset)p1).ToUniversalTime().ToString(Iso8601Format[0], CultureInfo.InvariantCulture);
		}
		else if (p1 is Guid)
		{
			p2 = ((Guid)p1).ToString("D");
		}
		else if (p1 is Uri)
		{
			p2 = p1.ToString();
		}
		else if (p1 is Enum p3)
		{
			p2 = SerializeEnum(p3);
		}
		else
		{
			result = false;
			p2 = null;
		}
		return result;
	}

	protected virtual bool TrySerializeUnknownTypes(object p1, out object p2)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("input");
		}
		p2 = null;
		Type type = p1.GetType();
		if (type.FullName == null)
		{
			return false;
		}
		IDictionary<string, object> dictionary = new JsonObject();
		foreach (KeyValuePair<string, ReflectionUtils.GetDelegate> item in GetCache.get_Item(type))
		{
			if (item.Value != null)
			{
				dictionary.Add(MapClrMemberNameToJsonFieldName(item.Key), item.Value(p1));
			}
		}
		p2 = dictionary;
		return true;
	}
}
