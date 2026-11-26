using System;
using System.Collections.Generic;
using System.Diagnostics;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Framework.Core;

namespace Lens.Gameplay.UI;

public class StoreManager : Singleton<StoreManager>
{
	private Dictionary<Type, BaseStore> m_typeDict = new Dictionary<Type, BaseStore>();

	private HashSet<Type> m_initializingTypes = new HashSet<Type>();

	public override void Ctor()
	{
		base.Ctor();
	}

	public static void AddStore<T>(T store) where T : BaseStore
	{
		if (!Singleton<StoreManager>.isInstanced)
		{
			return;
		}
		Type type = store.GetType();
		if (Singleton<StoreManager>.p_instance.m_typeDict.TryGetValue(type, out var _))
		{
			if (Singleton<StoreManager>.p_instance.m_initializingTypes.Contains(type))
			{
				throw new InvalidOperationException(StringTool.Format("Store is initializing: {0}", type.Name));
			}
			throw new InvalidOperationException(StringTool.Format("Store already exists: {0}", type.Name));
		}
		Singleton<StoreManager>.p_instance.m_typeDict.set_Item(type, (BaseStore)store);
		try
		{
			InitializeStore(store, type);
		}
		catch
		{
			Singleton<StoreManager>.p_instance.m_typeDict.Remove(type);
			throw;
		}
	}

	public static T GetStore<T>() where T : BaseStore, new()
	{
		if (!Singleton<StoreManager>.isInstanced)
		{
			return null;
		}
		if (Singleton<StoreManager>.p_instance.m_typeDict.TryGetValue(typeof(T), out var value))
		{
			Type typeFromHandle = typeof(T);
			if (Singleton<StoreManager>.p_instance.m_initializingTypes.Contains(typeFromHandle))
			{
				throw new InvalidOperationException(StringTool.Format("Store is initializing: {0}", typeFromHandle.Name));
			}
			if (!value.IsInitialized)
			{
				InitializeStore(value, typeFromHandle);
			}
			return value as T;
		}
		value = new T();
		AddStore(value);
		return value as T;
	}

	private static void InitializeStore(BaseStore store, Type type)
	{
		Singleton<StoreManager>.p_instance.m_initializingTypes.Add(type);
		try
		{
			store.Initialize();
			store.SetInitialize();
		}
		finally
		{
			Singleton<StoreManager>.p_instance.m_initializingTypes.Remove(type);
		}
	}

	public override void Reset()
	{
		base.Reset();
		List<KeyValuePair<Type, BaseStore>> list = new List<KeyValuePair<Type, BaseStore>>(m_typeDict);
		_ = list.Count;
		int num = 0;
		int num2 = 0;
		Stopwatch stopwatch = Stopwatch.StartNew();
		foreach (KeyValuePair<Type, BaseStore> item in list)
		{
			string name = item.Key.Name;
			try
			{
				item.Value.Clear();
				item.Value.Reset();
				num++;
			}
			catch (Exception arg)
			{
				num2++;
				MJLog.LogError("StoreManager.Reset 清除 Store 失败: {0}, 异常: {1}", name, arg);
			}
		}
		m_typeDict.Clear();
		m_initializingTypes.Clear();
		stopwatch.Stop();
	}
}
