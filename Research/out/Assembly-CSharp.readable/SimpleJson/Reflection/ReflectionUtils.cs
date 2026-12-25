using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace SimpleJson.Reflection;

[GeneratedCode("reflection-utils", "1.0.0")]
internal class ReflectionUtils
{
	public delegate object GetDelegate(object p1);

	public delegate void SetDelegate(object p1, object p2);

	public delegate object ConstructorDelegate(params object[] p1);

	public delegate TValue ThreadSafeDictionaryValueFactory<TKey, TValue>(TKey p1);

	public sealed class ThreadSafeDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		private readonly object _lock = new object();

		private readonly ThreadSafeDictionaryValueFactory<TKey, TValue> _valueFactory;

		private Dictionary<TKey, TValue> _dictionary;

		public ICollection<TKey> Keys => _dictionary.Keys;

		public ICollection<TValue> Values => _dictionary.Values;

		public TValue this[TKey p1]
		{
			get
			{
				return Get(p1);
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		public int Count => _dictionary.Count;

		public bool IsReadOnly
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public ThreadSafeDictionary(ThreadSafeDictionaryValueFactory<TKey, TValue> p1)
		{
			_valueFactory = p1;
		}

		private TValue Get(TKey p1)
		{
			if (_dictionary == null)
			{
				return AddValue(p1);
			}
			if (!_dictionary.TryGetValue(p1, out var value))
			{
				return AddValue(p1);
			}
			return value;
		}

		private TValue AddValue(TKey p1)
		{
			TValue val = _valueFactory(p1);
			lock (_lock)
			{
				if (_dictionary == null)
				{
					_dictionary = new Dictionary<TKey, TValue>();
					_dictionary.set_Item(p1, val);
				}
				else
				{
					if (_dictionary.TryGetValue(p1, out var value))
					{
						return value;
					}
					Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>(_dictionary);
					dictionary.set_Item(p1, val);
					_dictionary = dictionary;
				}
			}
			return val;
		}

		public void Add(TKey p1, TValue p2)
		{
			throw new NotImplementedException();
		}

		public bool ContainsKey(TKey p1)
		{
			return _dictionary.ContainsKey(p1);
		}

		public bool Remove(TKey p1)
		{
			throw new NotImplementedException();
		}

		public bool TryGetValue(TKey p1, out TValue p2)
		{
			p2 = this[p1];
			return true;
		}

		public void Add(KeyValuePair<TKey, TValue> p1)
		{
			throw new NotImplementedException();
		}

		public void Clear()
		{
			throw new NotImplementedException();
		}

		public bool Contains(KeyValuePair<TKey, TValue> p1)
		{
			throw new NotImplementedException();
		}

		public void CopyTo(KeyValuePair<TKey, TValue>[] p1, int p2)
		{
			throw new NotImplementedException();
		}

		public bool Remove(KeyValuePair<TKey, TValue> p1)
		{
			throw new NotImplementedException();
		}

		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return _dictionary.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return _dictionary.GetEnumerator();
		}
	}

	private static readonly object[] EmptyObjects = new object[0];

	public static Type GetTypeInfo(Type p1)
	{
		return p1;
	}

	public static Attribute GetAttribute(MemberInfo p1, Type p2)
	{
		if (p1 == null || p2 == null || !Attribute.IsDefined(p1, p2))
		{
			return null;
		}
		return Attribute.GetCustomAttribute(p1, p2);
	}

	public static Type GetGenericListElementType(Type p1)
	{
		foreach (Type item in (IEnumerable<Type>)p1.GetInterfaces())
		{
			if (IsTypeGeneric(item) && item.GetGenericTypeDefinition() == typeof(IList<>))
			{
				return GetGenericTypeArguments(item)[0];
			}
		}
		return GetGenericTypeArguments(p1)[0];
	}

	public static Attribute GetAttribute(Type p1, Type p2)
	{
		if (p1 == null || p2 == null || !Attribute.IsDefined(p1, p2))
		{
			return null;
		}
		return Attribute.GetCustomAttribute(p1, p2);
	}

	public static Type[] GetGenericTypeArguments(Type p1)
	{
		return p1.GetGenericArguments();
	}

	public static bool IsTypeGeneric(Type p1)
	{
		return GetTypeInfo(p1).IsGenericType;
	}

	public static bool IsTypeGenericeCollectionInterface(Type p1)
	{
		if (!IsTypeGeneric(p1))
		{
			return false;
		}
		Type genericTypeDefinition = p1.GetGenericTypeDefinition();
		if (!(genericTypeDefinition == typeof(IList<>)) && !(genericTypeDefinition == typeof(ICollection<>)))
		{
			return genericTypeDefinition == typeof(IEnumerable<>);
		}
		return true;
	}

	public static bool IsAssignableFrom(Type p1, Type p2)
	{
		return GetTypeInfo(p1).IsAssignableFrom(GetTypeInfo(p2));
	}

	public static bool IsTypeDictionary(Type p1)
	{
		if (typeof(IDictionary).IsAssignableFrom(p1))
		{
			return true;
		}
		if (!GetTypeInfo(p1).IsGenericType)
		{
			return false;
		}
		return p1.GetGenericTypeDefinition() == typeof(IDictionary<, >);
	}

	public static bool IsNullableType(Type p1)
	{
		if (GetTypeInfo(p1).IsGenericType)
		{
			return p1.GetGenericTypeDefinition() == typeof(Nullable<>);
		}
		return false;
	}

	public static object ToNullableType(object p1, Type p2)
	{
		if (p1 != null)
		{
			return Convert.ChangeType(p1, Nullable.GetUnderlyingType(p2), CultureInfo.InvariantCulture);
		}
		return null;
	}

	public static bool IsValueType(Type p1)
	{
		return GetTypeInfo(p1).IsValueType;
	}

	public static IEnumerable<ConstructorInfo> GetConstructors(Type p1)
	{
		return p1.GetConstructors();
	}

	public static ConstructorInfo GetConstructorInfo(Type p1, params Type[] p2)
	{
		foreach (ConstructorInfo constructor in GetConstructors(p1))
		{
			ParameterInfo[] parameters = constructor.GetParameters();
			if (p2.Length != parameters.Length)
			{
				continue;
			}
			int num = 0;
			bool flag = true;
			ParameterInfo[] parameters2 = constructor.GetParameters();
			for (int i = 0; i < parameters2.Length; i++)
			{
				if (parameters2[i].ParameterType != p2[num])
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return constructor;
			}
		}
		return null;
	}

	public static IEnumerable<PropertyInfo> GetProperties(Type p1)
	{
		return p1.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
	}

	public static IEnumerable<FieldInfo> GetFields(Type p1)
	{
		return p1.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
	}

	public static MethodInfo GetGetterMethodInfo(PropertyInfo p1)
	{
		return p1.GetGetMethod(nonPublic: true);
	}

	public static MethodInfo GetSetterMethodInfo(PropertyInfo p1)
	{
		return p1.GetSetMethod(nonPublic: true);
	}

	public static ConstructorDelegate GetContructor(ConstructorInfo p1)
	{
		return GetConstructorByReflection(p1);
	}

	public static ConstructorDelegate GetContructor(Type p1, params Type[] p2)
	{
		return GetConstructorByReflection(p1, p2);
	}

	public static ConstructorDelegate GetConstructorByReflection(ConstructorInfo p1)
	{
		return (object[] parameters) => p1.Invoke(parameters);
	}

	public static ConstructorDelegate GetConstructorByReflection(Type p1, params Type[] p2)
	{
		ConstructorInfo constructorInfo = GetConstructorInfo(p1, p2);
		if (!(constructorInfo == null))
		{
			return GetConstructorByReflection(constructorInfo);
		}
		return null;
	}

	public static GetDelegate GetGetMethod(PropertyInfo p1)
	{
		return GetGetMethodByReflection(p1);
	}

	public static GetDelegate GetGetMethod(FieldInfo p1)
	{
		return GetGetMethodByReflection(p1);
	}

	public static GetDelegate GetGetMethodByReflection(PropertyInfo p1)
	{
		MethodInfo methodInfo = GetGetterMethodInfo(p1);
		return (object obj) => methodInfo.Invoke(obj, EmptyObjects);
	}

	public static GetDelegate GetGetMethodByReflection(FieldInfo p1)
	{
		return (object obj) => p1.GetValue(obj);
	}

	public static SetDelegate GetSetMethod(PropertyInfo p1)
	{
		return GetSetMethodByReflection(p1);
	}

	public static SetDelegate GetSetMethod(FieldInfo p1)
	{
		return GetSetMethodByReflection(p1);
	}

	public static SetDelegate GetSetMethodByReflection(PropertyInfo p1)
	{
		MethodInfo methodInfo = GetSetterMethodInfo(p1);
		return (object obj, object obj2) =>
		{
			methodInfo.Invoke(obj, new object[1] { obj2 });
		};
	}

	public static SetDelegate GetSetMethodByReflection(FieldInfo p1)
	{
		return (object obj, object value) =>
		{
			p1.SetValue(obj, value);
		};
	}
}
