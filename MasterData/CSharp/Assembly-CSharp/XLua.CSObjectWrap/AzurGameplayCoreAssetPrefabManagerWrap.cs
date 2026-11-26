using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Asset.GO;
using UnityEngine;
using XLua.LuaDLL;
using YooAsset;

namespace XLua.CSObjectWrap;

public class AzurGameplayCoreAssetPrefabManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PrefabManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 8, 2, 0);
		Utils.RegisterFunc(L, -3, "Instantiate", _m_Instantiate);
		Utils.RegisterFunc(L, -3, "InstantiateAsync", _m_InstantiateAsync);
		Utils.RegisterFunc(L, -3, "Destroy", _m_Destroy);
		Utils.RegisterFunc(L, -3, "GetObjByInstanceId", _m_GetObjByInstanceId);
		Utils.RegisterFunc(L, -3, "GetLoader", _m_GetLoader);
		Utils.RegisterFunc(L, -3, "RecycleByLoader", _m_RecycleByLoader);
		Utils.RegisterFunc(L, -3, "DisposeAllLoaderUnUsings", _m_DisposeAllLoaderUnUsings);
		Utils.RegisterFunc(L, -3, "DebugAllInstantiatedObjectsCount", _m_DebugAllInstantiatedObjectsCount);
		Utils.RegisterFunc(L, -2, "goLoaderRoot", _g_get_goLoaderRoot);
		Utils.RegisterFunc(L, -2, "defaultLoader", _g_get_defaultLoader);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 1, 0);
		Utils.RegisterFunc(L, -2, "Instance", _g_get_Instance);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 1)
			{
				PrefabManager o = new PrefabManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Asset.PrefabManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Instantiate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PrefabManager prefabManager = (PrefabManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string address = Lua.lua_tostring(L, 2);
				Transform parent = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				float prefabDisposeCacheDuration = (float)LuaRef.lua_tonumber(L, 4);
				GameObject o = prefabManager.Instantiate(address, parent, prefabDisposeCacheDuration);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 3))
			{
				string address2 = Lua.lua_tostring(L, 2);
				Transform parent2 = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				GameObject o2 = prefabManager.Instantiate(address2, parent2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string address3 = Lua.lua_tostring(L, 2);
				GameObject o3 = prefabManager.Instantiate(address3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EAssetOperationModule>(L, 3) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string address4 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out EAssetOperationModule v);
				Transform parent3 = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				float prefabDisposeCacheDuration2 = (float)LuaRef.lua_tonumber(L, 5);
				GameObject o4 = prefabManager.Instantiate(address4, v, parent3, prefabDisposeCacheDuration2);
				objectTranslator.Push(L, o4);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EAssetOperationModule>(L, 3) && objectTranslator.Assignable<Transform>(L, 4))
			{
				string address5 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out EAssetOperationModule v2);
				Transform parent4 = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				GameObject o5 = prefabManager.Instantiate(address5, v2, parent4);
				objectTranslator.Push(L, o5);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EAssetOperationModule>(L, 3))
			{
				string address6 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out EAssetOperationModule v3);
				GameObject o6 = prefabManager.Instantiate(address6, v3);
				objectTranslator.Push(L, o6);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Asset.PrefabManager.Instantiate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InstantiateAsync(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PrefabManager prefabManager = (PrefabManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<uint, GameObject>>(L, 3) && objectTranslator.Assignable<Transform>(L, 4))
			{
				string address = Lua.lua_tostring(L, 2);
				Action<uint, GameObject> onComplete = objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 3);
				Transform parent = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				uint value = prefabManager.InstantiateAsync(address, onComplete, parent);
				LuaRef.xlua_pushuint(L, value);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<uint, GameObject>>(L, 3))
			{
				string address2 = Lua.lua_tostring(L, 2);
				Action<uint, GameObject> onComplete2 = objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 3);
				uint value2 = prefabManager.InstantiateAsync(address2, onComplete2);
				LuaRef.xlua_pushuint(L, value2);
				return 1;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EAssetOperationModule>(L, 3) && objectTranslator.Assignable<Action<uint, GameObject>>(L, 4) && objectTranslator.Assignable<Transform>(L, 5) && objectTranslator.Assignable<LoadPriority>(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				string address3 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out EAssetOperationModule v);
				Action<uint, GameObject> onComplete3 = objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 4);
				Transform parent2 = (Transform)objectTranslator.GetObject(L, 5, typeof(Transform));
				objectTranslator.Get(L, 6, out LoadPriority v2);
				float prefabDisposeCacheDuration = (float)LuaRef.lua_tonumber(L, 7);
				uint value3 = prefabManager.InstantiateAsync(address3, v, onComplete3, parent2, v2, prefabDisposeCacheDuration);
				LuaRef.xlua_pushuint(L, value3);
				return 1;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EAssetOperationModule>(L, 3) && objectTranslator.Assignable<Action<uint, GameObject>>(L, 4) && objectTranslator.Assignable<Transform>(L, 5) && objectTranslator.Assignable<LoadPriority>(L, 6))
			{
				string address4 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out EAssetOperationModule v3);
				Action<uint, GameObject> onComplete4 = objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 4);
				Transform parent3 = (Transform)objectTranslator.GetObject(L, 5, typeof(Transform));
				objectTranslator.Get(L, 6, out LoadPriority v4);
				uint value4 = prefabManager.InstantiateAsync(address4, v3, onComplete4, parent3, v4);
				LuaRef.xlua_pushuint(L, value4);
				return 1;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EAssetOperationModule>(L, 3) && objectTranslator.Assignable<Action<uint, GameObject>>(L, 4) && objectTranslator.Assignable<Transform>(L, 5))
			{
				string address5 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out EAssetOperationModule v5);
				Action<uint, GameObject> onComplete5 = objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 4);
				Transform parent4 = (Transform)objectTranslator.GetObject(L, 5, typeof(Transform));
				uint value5 = prefabManager.InstantiateAsync(address5, v5, onComplete5, parent4);
				LuaRef.xlua_pushuint(L, value5);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<EAssetOperationModule>(L, 3) && objectTranslator.Assignable<Action<uint, GameObject>>(L, 4))
			{
				string address6 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out EAssetOperationModule v6);
				Action<uint, GameObject> onComplete6 = objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 4);
				uint value6 = prefabManager.InstantiateAsync(address6, v6, onComplete6);
				LuaRef.xlua_pushuint(L, value6);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Asset.PrefabManager.InstantiateAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Destroy(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PrefabManager prefabManager = (PrefabManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint instanceId = LuaRef.xlua_touint(L, 2);
				prefabManager.Destroy(instanceId);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<GameObject>(L, 2))
			{
				GameObject go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				prefabManager.Destroy(go);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Asset.PrefabManager.Destroy!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetObjByInstanceId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PrefabManager prefabManager = (PrefabManager)objectTranslator.FastGetCSObj(L, 1);
			uint instanceId = LuaRef.xlua_touint(L, 2);
			GameObject objByInstanceId = prefabManager.GetObjByInstanceId(instanceId);
			objectTranslator.Push(L, objByInstanceId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLoader(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PrefabManager prefabManager = (PrefabManager)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			GOLoader loader = prefabManager.GetLoader(name);
			objectTranslator.Push(L, loader);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecycleByLoader(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PrefabManager prefabManager = (PrefabManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				uint instanceId = LuaRef.xlua_touint(L, 2);
				bool destroyImmediate = LuaRef.lua_toboolean(L, 3);
				prefabManager.RecycleByLoader(instanceId, destroyImmediate);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint instanceId2 = LuaRef.xlua_touint(L, 2);
				prefabManager.RecycleByLoader(instanceId2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<GameObject>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				GameObject go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				bool destroyImmediate2 = LuaRef.lua_toboolean(L, 3);
				prefabManager.RecycleByLoader(go, destroyImmediate2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<GameObject>(L, 2))
			{
				GameObject go2 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				prefabManager.RecycleByLoader(go2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Asset.PrefabManager.RecycleByLoader!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposeAllLoaderUnUsings(IntPtr L)
	{
		try
		{
			((PrefabManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisposeAllLoaderUnUsings();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DebugAllInstantiatedObjectsCount(IntPtr L)
	{
		try
		{
			int value = ((PrefabManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DebugAllInstantiatedObjectsCount();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Instance(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, PrefabManager.Instance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_goLoaderRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PrefabManager prefabManager = (PrefabManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, prefabManager.goLoaderRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultLoader(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PrefabManager prefabManager = (PrefabManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, prefabManager.defaultLoader);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
