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
	public delegate object GetDelegate(object _1);

	public delegate void SetDelegate(object _1, object _1);

	public delegate object ConstructorDelegate(params object[] _1);

	public delegate TValue ThreadSafeDictionaryValueFactory<TKey, TValue>(TKey _1);

	public sealed class ThreadSafeDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		private readonly object _lock = new object();

		private readonly ThreadSafeDictionaryValueFactory<TKey, TValue> _valueFactory;

		private Dictionary<TKey, TValue> _dictionary;

		public ICollection<TKey> Keys => _dictionary.Keys;

		public ICollection<TValue> Values => _dictionary.Values;

		public TValue this[TKey _1]
		{
			get
			{
				return Get(_1);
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

		public ThreadSafeDictionary(ThreadSafeDictionaryValueFactory<TKey, TValue> _1)
		{
			_valueFactory = _1;
		}

		private TValue Get(TKey _1)
		{
			if (_dictionary == null)
			{
				return AddValue(_1);
			}
			if (!_dictionary.TryGetValue(_1, out var value))
			{
				return AddValue(_1);
			}
			return value;
		}

		private TValue AddValue(TKey _1)
		{
			TValue val = _valueFactory(_1);
			lock (_lock)
			{
				if (_dictionary == null)
				{
					_dictionary = new Dictionary<TKey, TValue>();
					_dictionary.set_Item(_1, val);
				}
				else
				{
					if (_dictionary.TryGetValue(_1, out var value))
					{
						return value;
					}
					Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>(_dictionary);
					dictionary.set_Item(_1, val);
					_dictionary = dictionary;
				}
			}
			return val;
		}

		public void Add(TKey _1, TValue _1)
		{
			throw new NotImplementedException();
		}

		public bool ContainsKey(TKey _1)
		{
			return _dictionary.ContainsKey(_1);
		}

		public bool Remove(TKey _1)
		{
			throw new NotImplementedException();
		}

		public bool TryGetValue(TKey _1, out TValue _1)
		{
			_1 = this[_1];
			return true;
		}

		public void Add(KeyValuePair<TKey, TValue> _1)
		{
			throw new NotImplementedException();
		}

		public void Clear()
		{
			throw new NotImplementedException();
		}

		public bool Contains(KeyValuePair<TKey, TValue> _1)
		{
			throw new NotImplementedException();
		}

		public void CopyTo(KeyValuePair<TKey, TValue>[] _1, int _1)
		{
			throw new NotImplementedException();
		}

		public bool Remove(KeyValuePair<TKey, TValue> _1)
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

	public static Type GetTypeInfo(Type _1)
	{
		return _1;
	}

	public static Attribute GetAttribute(MemberInfo _1, Type _1)
	{
		if (_1 == null || _1 == null || !Attribute.IsDefined(_1, _1))
		{
			return null;
		}
		return Attribute.GetCustomAttribute(_1, _1);
	}

	public static Type GetGenericListElementType(Type _1)
	{
		foreach (Type item in (IEnumerable<Type>)_1.GetInterfaces())
		{
			if (IsTypeGeneric(item) && item.GetGenericTypeDefinition() == typeof(IList<>))
			{
				return GetGenericTypeArguments(item)[0];
			}
		}
		return GetGenericTypeArguments(_1)[0];
	}

	public static Attribute GetAttribute(Type _1, Type _1)
	{
		if (_1 == null || _1 == null || !Attribute.IsDefined(_1, _1))
		{
			return null;
		}
		return Attribute.GetCustomAttribute(_1, _1);
	}

	public static Type[] GetGenericTypeArguments(Type _1)
	{
		return _1.GetGenericArguments();
	}

	public static bool IsTypeGeneric(Type _1)
	{
		return GetTypeInfo(_1).IsGenericType;
	}

	public static bool IsTypeGenericeCollectionInterface(Type _1)
	{
		if (!IsTypeGeneric(_1))
		{
			return false;
		}
		Type genericTypeDefinition = _1.GetGenericTypeDefinition();
		if (!(genericTypeDefinition == typeof(IList<>)) && !(genericTypeDefinition == typeof(ICollection<>)))
		{
			return genericTypeDefinition == typeof(IEnumerable<>);
		}
		return true;
	}

	public static bool IsAssignableFrom(Type _1, Type _1)
	{
		return GetTypeInfo(_1).IsAssignableFrom(GetTypeInfo(_1));
	}

	public static bool IsTypeDictionary(Type _1)
	{
		if (typeof(IDictionary).IsAssignableFrom(_1))
		{
			return true;
		}
		if (!GetTypeInfo(_1).IsGenericType)
		{
			return false;
		}
		return _1.GetGenericTypeDefinition() == typeof(IDictionary<, >);
	}

	public static bool IsNullableType(Type _1)
	{
		if (GetTypeInfo(_1).IsGenericType)
		{
			return _1.GetGenericTypeDefinition() == typeof(Nullable<>);
		}
		return false;
	}

	public static object ToNullableType(object _1, Type _1)
	{
		if (_1 != null)
		{
			return Convert.ChangeType(_1, Nullable.GetUnderlyingType(_1), CultureInfo.InvariantCulture);
		}
		return null;
	}

	public static bool IsValueType(Type _1)
	{
		return GetTypeInfo(_1).IsValueType;
	}

	public static IEnumerable<ConstructorInfo> GetConstructors(Type _1)
	{
		return _1.GetConstructors();
	}

	public static ConstructorInfo GetConstructorInfo(Type _1, params Type[] _1)
	{
		foreach (ConstructorInfo constructor in GetConstructors(_1))
		{
			ParameterInfo[] parameters = constructor.GetParameters();
			if (_1.Length != parameters.Length)
			{
				continue;
			}
			int num = 0;
			bool flag = true;
			ParameterInfo[] parameters2 = constructor.GetParameters();
			for (int i = 0; i < parameters2.Length; i++)
			{
				if (parameters2[i].ParameterType != _1[num])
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

	public static IEnumerable<PropertyInfo> GetProperties(Type _1)
	{
		return _1.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
	}

	public static IEnumerable<FieldInfo> GetFields(Type _1)
	{
		return _1.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
	}

	public static MethodInfo GetGetterMethodInfo(PropertyInfo _1)
	{
		return _1.GetGetMethod(nonPublic: true);
	}

	public static MethodInfo GetSetterMethodInfo(PropertyInfo _1)
	{
		return _1.GetSetMethod(nonPublic: true);
	}

	public static ConstructorDelegate GetContructor(ConstructorInfo _1)
	{
		return GetConstructorByReflection(_1);
	}

	public static ConstructorDelegate GetContructor(Type _1, params Type[] _1)
	{
		return GetConstructorByReflection(_1, _1);
	}

	public static ConstructorDelegate GetConstructorByReflection(ConstructorInfo _1)
	{
		return (object[] parameters) => _1.Invoke(parameters);
	}

	public static ConstructorDelegate GetConstructorByReflection(Type _1, params Type[] _1)
	{
		ConstructorInfo constructorInfo = GetConstructorInfo(_1, _1);
		if (!(constructorInfo == null))
		{
			return GetConstructorByReflection(constructorInfo);
		}
		return null;
	}

	public static GetDelegate GetGetMethod(PropertyInfo _1)
	{
		return GetGetMethodByReflection(_1);
	}

	public static GetDelegate GetGetMethod(FieldInfo _1)
	{
		return GetGetMethodByReflection(_1);
	}

	public static GetDelegate GetGetMethodByReflection(PropertyInfo _1)
	{
		MethodInfo methodInfo = GetGetterMethodInfo(_1);
		return (object obj) => methodInfo.Invoke(obj, EmptyObjects);
	}

	public static GetDelegate GetGetMethodByReflection(FieldInfo _1)
	{
		return (object obj) => _1.GetValue(obj);
	}

	public static SetDelegate GetSetMethod(PropertyInfo _1)
	{
		return GetSetMethodByReflection(_1);
	}

	public static SetDelegate GetSetMethod(FieldInfo _1)
	{
		return GetSetMethodByReflection(_1);
	}

	public static SetDelegate GetSetMethodByReflection(PropertyInfo _1)
	{
		MethodInfo methodInfo = GetSetterMethodInfo(_1);
		return (object obj, object obj2) =>
		{
			methodInfo.Invoke(obj, new object[1] { obj2 });
		};
	}

	public static SetDelegate GetSetMethodByReflection(FieldInfo _1)
	{
		return (object obj, object value) =>
		{
			_1.SetValue(obj, value);
		};
	}
}
