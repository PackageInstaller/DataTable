using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas;

[SpoofAOT]
public static class TypeConverter
{
	public delegate ValueHandler<object> CustomConverter(Type sourceType, Type targetType, ValueHandler<object> func);

	public static event CustomConverter customConverter;

	public static ValueHandler<T> GetConverterFuncFromTo<T>(Type sourceType, Type targetType, ValueHandler<object> func)
	{
		if (customConverter != null)
		{
			ValueHandler<object> converter = customConverter(sourceType, targetType, func);
			if (converter != null)
			{
				return () => (T)converter();
			}
		}
		if (targetType.RTIsAssignableFrom(sourceType))
		{
			return () => (T)func();
		}
		if (typeof(IConvertible).RTIsAssignableFrom(targetType) && typeof(IConvertible).RTIsAssignableFrom(sourceType))
		{
			return () => (T)Convert.ChangeType(func(), targetType);
		}
		if (targetType == typeof(string))
		{
			return () =>
			{
				try
				{
					return (T)(object)func().ToString();
				}
				catch
				{
					return default;
				}
			};
		}
		if (targetType == typeof(Type))
		{
			return () =>
			{
				try
				{
					return (T)(object)func().GetType();
				}
				catch
				{
					return default;
				}
			};
		}
		if (targetType == typeof(Vector3) && typeof(IConvertible).RTIsAssignableFrom(sourceType))
		{
			return () =>
			{
				float num = (float)Convert.ChangeType(func(), typeof(float));
				return (T)(object)new Vector3(num, num, num);
			};
		}
		if (targetType == typeof(bool) && typeof(UnityEngine.Object).RTIsAssignableFrom(sourceType))
		{
			return () => (T)(object)(func() as UnityEngine.Object != null);
		}
		if (targetType.RTIsSubclassOf(sourceType))
		{
			return () => (T)func();
		}
		if (sourceType == typeof(GameObject) && targetType.RTIsInterface())
		{
			return () =>
			{
				try
				{
					return (func() as GameObject).GetComponent<T>();
				}
				catch
				{
					return default;
				}
			};
		}
		if (typeof(Component).RTIsAssignableFrom(sourceType) && targetType.RTIsInterface())
		{
			return () =>
			{
				try
				{
					return (func() as Component).GetComponent<T>();
				}
				catch
				{
					return default;
				}
			};
		}
		if (ReflectionTools.TryConvert(sourceType, targetType, out var exp))
		{
			return () =>
			{
				try
				{
					return (T)func();
				}
				catch
				{
					return (T)exp.Method.Invoke(null, ReflectionTools.SingleTempArgsArray(func()));
				}
			};
		}
		if (targetType == typeof(Vector3) && typeof(Component).RTIsAssignableFrom(sourceType))
		{
			return () =>
			{
				try
				{
					return (T)(object)(func() as Component).transform.position;
				}
				catch
				{
					return default;
				}
			};
		}
		if (targetType == typeof(Vector3) && sourceType == typeof(GameObject))
		{
			return () =>
			{
				try
				{
					return (T)(object)(func() as GameObject).transform.position;
				}
				catch
				{
					return default;
				}
			};
		}
		if (targetType == typeof(Quaternion) && typeof(Component).RTIsAssignableFrom(sourceType))
		{
			return () =>
			{
				try
				{
					return (T)(object)(func() as Component).transform.rotation;
				}
				catch
				{
					return default;
				}
			};
		}
		if (targetType == typeof(Quaternion) && sourceType == typeof(GameObject))
		{
			return () =>
			{
				try
				{
					return (T)(object)(func() as GameObject).transform.rotation;
				}
				catch
				{
					return default;
				}
			};
		}
		if (typeof(Component).RTIsAssignableFrom(targetType) && typeof(Component).RTIsAssignableFrom(sourceType))
		{
			return () =>
			{
				try
				{
					return (T)(object)(func() as Component).GetComponent(targetType);
				}
				catch
				{
					return default;
				}
			};
		}
		if (typeof(Component).RTIsAssignableFrom(targetType) && sourceType == typeof(GameObject))
		{
			return () =>
			{
				try
				{
					return (T)(object)(func() as GameObject).GetComponent(targetType);
				}
				catch
				{
					return default;
				}
			};
		}
		if (targetType == typeof(GameObject) && typeof(Component).RTIsAssignableFrom(sourceType))
		{
			return () =>
			{
				try
				{
					return (T)(object)(func() as Component).gameObject;
				}
				catch
				{
					return default;
				}
			};
		}
		if (typeof(IEnumerable).RTIsAssignableFrom(sourceType) && typeof(IEnumerable).RTIsAssignableFrom(targetType))
		{
			try
			{
				Type other = (sourceType.RTIsArray() ? sourceType.GetElementType() : sourceType.RTGetGenericArguments().Single());
				Type type = (targetType.RTIsArray() ? targetType.GetElementType() : targetType.RTGetGenericArguments().Single());
				if (type.RTIsAssignableFrom(other))
				{
					Type listType = typeof(List<>).RTMakeGenericType(type);
					return () =>
					{
						IList list = (IList)Activator.CreateInstance(listType);
						foreach (object item in (IEnumerable)func())
						{
							list.Add(item);
						}
						return (T)list;
					};
				}
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	public static bool HasConvertion(Type sourceType, Type targetType)
	{
		if (sourceType == typeof(Flow) && sourceType != targetType)
		{
			return false;
		}
		return GetConverterFuncFromTo<object>(sourceType, targetType, null) != null;
	}

	public static T QuickConvert<T>(object obj)
	{
		return (T)QuickConvert(obj, typeof(T));
	}

	public static object QuickConvert(object obj, Type type)
	{
		if (obj == null || type == null)
		{
			return null;
		}
		return GetConverterFuncFromTo<object>(obj.GetType(), type, () => obj)();
	}
}
