using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Pool;

namespace Lens.Gameplay.Managers;

public class SetterStorage
{
	private static Dictionary<long, ITokenSetter> s_activeSetters;

	private static Dictionary<UnityEngine.Object, List<long>> s_objToSetters;

	private static List<UnityEngine.Object> s_objs;

	static SetterStorage()
	{
		s_activeSetters = new Dictionary<long, ITokenSetter>();
		s_objToSetters = new Dictionary<UnityEngine.Object, List<long>>();
		s_objs = new List<UnityEngine.Object>();
		if (Application.isPlaying)
		{
			AutoFree().Forget();
		}
	}

	private static async UniTaskVoid AutoFree()
	{
		while (true)
		{
			await UniTask.Delay(1000);
			if (s_objs.Count == 0)
			{
				continue;
			}
			int index = 0;
			for (int i = s_objs.Count - 1; i >= 0; i--)
			{
				index++;
				UnityEngine.Object obj = s_objs.get_Item(i);
				if (!obj)
				{
					CleanAllSetter(obj);
					s_objs.RemoveAt(i);
				}
				if (index == 500)
				{
					index = 0;
					await UniTask.Delay(1000);
				}
			}
		}
	}

	public static long GetTokenId<T>(T target, int propId) where T : UnityEngine.Object
	{
		return GetTokenId(target.GetInstanceID(), propId);
	}

	public static long GetTokenId(int targetHash, int propId)
	{
		return ((long)targetHash << 32) | (uint)propId;
	}

	public static ITokenSetter GetSetter(long tokenId)
	{
		s_activeSetters.TryGetValue(tokenId, out var value);
		return value;
	}

	private static void Record(ITokenSetter setter, UnityEngine.Object target)
	{
		long tokenId = setter.tokenId;
		s_activeSetters.Add(setter.tokenId, setter);
		if (!s_objToSetters.TryGetValue(target, out var value))
		{
			value = CollectionPool<List<long>, long>.Get();
			s_objs.Add(target);
			s_objToSetters.Add(target, value);
		}
		value.Add(tokenId);
	}

	public static bool IsSetterValid(long tokenId)
	{
		return GetSetter(tokenId)?.isValid ?? false;
	}

	public static ESetterStatus GetStatus<TLayer>(long tokenId, TLayer layer)
	{
		return (GetSetter(tokenId) as ILayerable<TLayer>).GetStatus(layer);
	}

	public static void GetAllSetterNoAlloc<T>(T target, List<ITokenSetter> setters) where T : UnityEngine.Object
	{
		if (!s_objToSetters.TryGetValue(target, out var value))
		{
			return;
		}
		foreach (long item in value)
		{
			if (s_activeSetters.TryGetValue(item, out var value2))
			{
				setters.Add(value2);
			}
		}
	}

	public static void GetAllSetterByLayerNoAlloc<T, TLayer>(T target, TLayer layer, List<ITokenSetter> setters) where T : UnityEngine.Object
	{
		if (!s_objToSetters.TryGetValue(target, out var value))
		{
			return;
		}
		foreach (long item in value)
		{
			if (s_activeSetters.TryGetValue(item, out var value2) && value2 is ILayerable<TLayer>)
			{
				setters.Add(value2);
			}
		}
	}

	public static void InjectAllSetter<T>(T target) where T : UnityEngine.Object
	{
		List<ITokenSetter> list = CollectionPool<List<ITokenSetter>, ITokenSetter>.Get();
		GetAllSetterNoAlloc(target, list);
		foreach (ITokenSetter item in list)
		{
			item.Invoke();
		}
		CollectionPool<List<ITokenSetter>, ITokenSetter>.Release(list);
	}

	public static void CleanAllSetter<T>(T target) where T : UnityEngine.Object
	{
		if (!s_objToSetters.Remove(target, out var value))
		{
			return;
		}
		foreach (long item in value)
		{
			if (s_activeSetters.Remove(item, out var value2))
			{
				ReleaseSetter(value2);
			}
		}
		CollectionPool<List<long>, long>.Release(value);
	}

	public static void InjectAllSetterByLayer<T, TLayer>(T target, TLayer layer) where T : UnityEngine.Object
	{
		List<ITokenSetter> list = CollectionPool<List<ITokenSetter>, ITokenSetter>.Get();
		GetAllSetterByLayerNoAlloc(target, layer, list);
		foreach (ITokenSetter item in list)
		{
			item.Invoke();
		}
		CollectionPool<List<ITokenSetter>, ITokenSetter>.Release(list);
	}

	public static bool TryGetSetter(long tokenId, out ITokenSetter setter)
	{
		return s_activeSetters.TryGetValue(tokenId, out setter);
	}

	public static bool TryGetVal<T, TVal, TLayer>(T target, int propId, TLayer layer, out TVal val, TVal defVal = default(TVal)) where T : UnityEngine.Object
	{
		if (TryGetSetter(GetTokenId(target, propId), out var setter) && setter.hasValue && setter is ObjectSetter<T, TVal, TLayer> objectSetter)
		{
			return objectSetter.TryGetValue(layer, out val, defVal);
		}
		val = defVal;
		return false;
	}

	public static bool TryGetCurVal<T, TVal>(T target, int propId, out TVal val, TVal defVal = default(TVal)) where T : UnityEngine.Object
	{
		if (TryGetSetter(GetTokenId(target, propId), out var setter) && setter.hasValue && setter is IValuable<TVal> valuable)
		{
			val = valuable.value;
			return true;
		}
		val = defVal;
		return false;
	}

	public static void TryLinkerApply<T, TVal>(T target, int propId, TVal val)
	{
		SetterLinker<T>.Default.Execute(target, propId, val);
	}

	public static Setter<TVal, TLayer> GetSetter<TVal, TLayer>(TVal defVal = default(TVal), IConflictResolver<TVal, TLayer> resolver = null)
	{
		Setter<TVal, TLayer> setter = ClassManager.Get<Setter<TVal, TLayer>>();
		setter.defaultVal = defVal;
		if (resolver != null)
		{
			setter.resolver = resolver;
		}
		return setter;
	}

	public static EnumSetter<TVal, TLayer> GetEnumSetter<TVal, TLayer>(TVal defVal = default(TVal), IConflictResolver<TVal, TLayer> resolver = null) where TLayer : Enum
	{
		EnumSetter<TVal, TLayer> enumSetter = ClassManager.Get<EnumSetter<TVal, TLayer>>();
		enumSetter.defaultVal = defVal;
		if (resolver != null)
		{
			enumSetter.resolver = resolver;
		}
		return enumSetter;
	}

	public static PropertySetter<TVal, TLayer> GetPropertySetter<TVal, TLayer>(int propId, TVal defVal = default(TVal), IConflictResolver<TVal, TLayer> resolver = null)
	{
		PropertySetter<TVal, TLayer> propertySetter = ClassManager.Get<PropertySetter<TVal, TLayer>>();
		propertySetter.defaultVal = defVal;
		propertySetter.Initialize(propId, resolver);
		return propertySetter;
	}

	public static ArgSetter<TVal, TLayer, TArg> GetArgSetter<TVal, TLayer, TArg>(TArg propId, TVal defVal = default(TVal), IConflictResolver<TVal, TLayer> resolver = null)
	{
		ArgSetter<TVal, TLayer, TArg> argSetter = ClassManager.Get<ArgSetter<TVal, TLayer, TArg>>();
		argSetter.defaultVal = defVal;
		argSetter.Initialize(propId, resolver);
		return argSetter;
	}

	public static void ReleaseSetter(IClass setter)
	{
		ClassManager.Free(setter);
	}

	public static bool GetObjectSetter<T, TVal, TLayer>(T target, int propId, out ObjectSetter<T, TVal, TLayer> setter) where T : UnityEngine.Object
	{
		long tokenId = GetTokenId(target, propId);
		bool flag = !s_activeSetters.TryGetValue(tokenId, out var value);
		if (flag)
		{
			setter = ClassManager.Get<ObjectSetter<T, TVal, TLayer>>();
			setter.Initialize(target, propId, tokenId);
			Record(setter, target);
			return flag;
		}
		setter = value as ObjectSetter<T, TVal, TLayer>;
		return flag;
	}

	public static SetterHandle<TLayer> TryApply<T, TVal, TLayer>(T target, int propId, TVal val, TLayer layer, int priority) where T : UnityEngine.Object
	{
		long tokenId = GetTokenId(target, propId);
		GetObjectSetter(target, propId, out ObjectSetter<T, TVal, TLayer> setter);
		ESetterStatus applyStatus = setter.TryApply(val, layer, priority);
		return new SetterHandle<TLayer>(tokenId, layer, applyStatus);
	}

	public static bool Cancel<T, TLayer>(T target, int propId, TLayer layer) where T : UnityEngine.Object
	{
		return Cancel(GetTokenId(target, propId), layer);
	}

	public static void CancelAll<T>(T target, int propId) where T : UnityEngine.Object
	{
		CancelAll(GetTokenId(target, propId));
	}

	public static bool Cancel<TLayer>(long tokenId, TLayer layer)
	{
		if (!(GetSetter(tokenId) is ILayerable<TLayer> layerable))
		{
			return false;
		}
		return layerable.Cancel(layer);
	}

	public static void CancelAll(long tokenId)
	{
		GetSetter(tokenId).CancelAll();
	}

	private static bool Cancel(long tokenId, int layer)
	{
		return SetterStorage.Cancel<int>(tokenId, layer);
	}
}
