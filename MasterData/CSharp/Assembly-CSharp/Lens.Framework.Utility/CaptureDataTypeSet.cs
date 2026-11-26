using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Lens.Framework.Utility;

public static class CaptureDataTypeSet
{
	private sealed class ReferenceEqualityComparer<T> : IEqualityComparer<T> where T : class
	{
		public static readonly ReferenceEqualityComparer<T> Instance = new ReferenceEqualityComparer<T>();

		public bool Equals(T x, T y)
		{
			return x == y;
		}

		public int GetHashCode(T obj)
		{
			return RuntimeHelpers.GetHashCode(obj);
		}
	}

	private static readonly Dictionary<ICaptureDataFactory[], HashSet<Type>> s_cache = new Dictionary<ICaptureDataFactory[], HashSet<Type>>(ReferenceEqualityComparer<ICaptureDataFactory[]>.Instance);

	public static bool IsCapturable(ICaptureDataFactory[] factories, Type dataType)
	{
		if (factories == null)
		{
			return true;
		}
		if (!s_cache.TryGetValue(factories, out var value))
		{
			value = new HashSet<Type>();
			foreach (ICaptureDataFactory captureDataFactory in factories)
			{
				value.Add(captureDataFactory.DataType);
			}
			s_cache.set_Item(factories, value);
		}
		return value.Contains(dataType);
	}

	public static bool IsCapturable(ICaptureDataFactory[] factories, ICaptureData data)
	{
		if (data == null)
		{
			return false;
		}
		return IsCapturable(factories, data.GetType());
	}
}
