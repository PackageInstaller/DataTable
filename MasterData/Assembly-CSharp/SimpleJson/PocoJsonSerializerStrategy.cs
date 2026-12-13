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

	protected virtual string MapClrMemberNameToJsonFieldName(string _1)
	{
		return _1;
	}

	internal virtual ReflectionUtils.ConstructorDelegate ContructorDelegateFactory(Type _1)
	{
		return ReflectionUtils.GetContructor(_1, _1.IsArray ? ArrayConstructorParameterTypes : EmptyTypes);
	}

	internal virtual IDictionary<string, ReflectionUtils.GetDelegate> GetterValueFactory(Type _1)
	{
		IDictionary<string, ReflectionUtils.GetDelegate> dictionary = new Dictionary<string, ReflectionUtils.GetDelegate>();
		foreach (PropertyInfo property in ReflectionUtils.GetProperties(_1))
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
		foreach (FieldInfo field in ReflectionUtils.GetFields(_1))
		{
			if (!field.IsStatic && field.IsPublic)
			{
				dictionary.set_Item(MapClrMemberNameToJsonFieldName(field.Name), ReflectionUtils.GetGetMethod(field));
			}
		}
		return dictionary;
	}

	internal virtual IDictionary<string, KeyValuePair<Type, ReflectionUtils.SetDelegate>> SetterValueFactory(Type _1)
	{
		IDictionary<string, KeyValuePair<Type, ReflectionUtils.SetDelegate>> dictionary = new Dictionary<string, KeyValuePair<Type, ReflectionUtils.SetDelegate>>();
		foreach (PropertyInfo property in ReflectionUtils.GetProperties(_1))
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
		foreach (FieldInfo field in ReflectionUtils.GetFields(_1))
		{
			if (!field.IsInitOnly && !field.IsStatic && field.IsPublic)
			{
				dictionary.set_Item(MapClrMemberNameToJsonFieldName(field.Name), new KeyValuePair<Type, ReflectionUtils.SetDelegate>(field.FieldType, ReflectionUtils.GetSetMethod(field)));
			}
		}
		return dictionary;
	}

	public virtual bool TrySerializeNonPrimitiveObject(object _1, out object _1)
	{
		if (!TrySerializeKnownTypes(_1, out _1))
		{
			return TrySerializeUnknownTypes(_1, out _1);
		}
		return true;
	}

	public virtual object DeserializeObject(object _1, Type _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("type");
		}
		string text = _1 as string;
		if (_1 == typeof(Guid) && string.IsNullOrEmpty(text))
		{
			return default(Guid);
		}
		if (_1 == null)
		{
			return null;
		}
		object obj = null;
		if (text != null)
		{
			if (text.Length != 0)
			{
				if (_1 == typeof(DateTime) || (ReflectionUtils.IsNullableType(_1) && Nullable.GetUnderlyingType(_1) == typeof(DateTime)))
				{
					return DateTime.ParseExact(text, Iso8601Format, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
				}
				if (_1 == typeof(DateTimeOffset) || (ReflectionUtils.IsNullableType(_1) && Nullable.GetUnderlyingType(_1) == typeof(DateTimeOffset)))
				{
					return DateTimeOffset.ParseExact(text, Iso8601Format, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
				}
				if (_1 == typeof(Guid) || (ReflectionUtils.IsNullableType(_1) && Nullable.GetUnderlyingType(_1) == typeof(Guid)))
				{
					return new Guid(text);
				}
				if (_1 == typeof(Uri))
				{
					if (Uri.IsWellFormedUriString(text, UriKind.RelativeOrAbsolute) && Uri.TryCreate(text, UriKind.RelativeOrAbsolute, out var result))
					{
						return result;
					}
					return null;
				}
				if (_1 == typeof(string))
				{
					return text;
				}
				return Convert.ChangeType(text, _1, CultureInfo.InvariantCulture);
			}
			if (_1 == typeof(Guid))
			{
				obj = default(Guid);
			}
			else
			{
				obj = ((!ReflectionUtils.IsNullableType(_1) || !(Nullable.GetUnderlyingType(_1) == typeof(Guid))) ? text : null);
			}
			if (!ReflectionUtils.IsNullableType(_1) && Nullable.GetUnderlyingType(_1) == typeof(Guid))
			{
				return text;
			}
		}
		else if (_1 is bool)
		{
			return _1;
		}
		bool flag = _1 is long;
		bool flag2 = _1 is double;
		if ((flag && _1 == typeof(long)) || (flag2 && _1 == typeof(double)))
		{
			return _1;
		}
		if ((flag2 && _1 != typeof(double)) || (flag && _1 != typeof(long)))
		{
			obj = ((_1 == typeof(int) || _1 == typeof(long) || _1 == typeof(double) || _1 == typeof(float) || _1 == typeof(bool) || _1 == typeof(decimal) || _1 == typeof(byte) || _1 == typeof(short)) ? Convert.ChangeType(_1, _1, CultureInfo.InvariantCulture) : _1);
			if (ReflectionUtils.IsNullableType(_1))
			{
				return ReflectionUtils.ToNullableType(obj, _1);
			}
			return obj;
		}
		if (_1 is IDictionary<string, object> dictionary)
		{
			IDictionary<string, object> dictionary2 = dictionary;
			if (ReflectionUtils.IsTypeDictionary(_1))
			{
				Type[] genericTypeArguments = ReflectionUtils.GetGenericTypeArguments(_1);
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
			else if (_1 == typeof(object))
			{
				obj = _1;
			}
			else
			{
				obj = ConstructorCache.get_Item(_1)();
				foreach (KeyValuePair<string, KeyValuePair<Type, ReflectionUtils.SetDelegate>> item2 in SetCache.get_Item(_1))
				{
					if (dictionary2.TryGetValue(item2.Key, out var value))
					{
						value = DeserializeObject(value, item2.Value.Key);
						item2.Value.Value(obj, value);
					}
				}
			}
		}
		else if (_1 is IList<object> list)
		{
			IList<object> list2 = list;
			IList list3 = null;
			if (_1.IsArray)
			{
				list3 = (IList)ConstructorCache.get_Item(_1)(list2.Count);
				int num = 0;
				foreach (object item3 in list2)
				{
					list3.set_Item(num++, DeserializeObject(item3, _1.GetElementType()));
				}
			}
			else if (ReflectionUtils.IsTypeGenericeCollectionInterface(_1) || ReflectionUtils.IsAssignableFrom(typeof(IList), _1))
			{
				Type genericListElementType = ReflectionUtils.GetGenericListElementType(_1);
				list3 = (IList)(ConstructorCache.get_Item(_1) ?? ConstructorCache.get_Item(typeof(List<>).MakeGenericType(genericListElementType)))(list2.Count);
				foreach (object item4 in list2)
				{
					list3.Add(DeserializeObject(item4, genericListElementType));
				}
			}
			obj = list3;
		}
		return obj;
	}

	protected virtual object SerializeEnum(Enum _1)
	{
		return Convert.ToDouble(_1, CultureInfo.InvariantCulture);
	}

	protected virtual bool TrySerializeKnownTypes(object _1, out object _1)
	{
		bool result = true;
		if (_1 is DateTime)
		{
			_1 = ((DateTime)_1).ToUniversalTime().ToString(Iso8601Format[0], CultureInfo.InvariantCulture);
		}
		else if (_1 is DateTimeOffset)
		{
			_1 = ((DateTimeOffset)_1).ToUniversalTime().ToString(Iso8601Format[0], CultureInfo.InvariantCulture);
		}
		else if (_1 is Guid)
		{
			_1 = ((Guid)_1).ToString("D");
		}
		else if (_1 is Uri)
		{
			_1 = _1.ToString();
		}
		else if (_1 is Enum obj)
		{
			_1 = SerializeEnum(obj);
		}
		else
		{
			result = false;
			_1 = null;
		}
		return result;
	}

	protected virtual bool TrySerializeUnknownTypes(object _1, out object _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("input");
		}
		_1 = null;
		Type type = _1.GetType();
		if (type.FullName == null)
		{
			return false;
		}
		IDictionary<string, object> dictionary = new JsonObject();
		foreach (KeyValuePair<string, ReflectionUtils.GetDelegate> item in GetCache.get_Item(type))
		{
			if (item.Value != null)
			{
				dictionary.Add(MapClrMemberNameToJsonFieldName(item.Key), item.Value(_1));
			}
		}
		_1 = dictionary;
		return true;
	}
}
