using System;
using Lens.Framework.Extension;
using UnityEngine;
using UnityEngine.SceneManagement;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineObjectWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UnityEngine.Object);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 5, 2, 2);
		Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
		Utils.RegisterFunc(L, -3, "GetInstanceID", _m_GetInstanceID);
		Utils.RegisterFunc(L, -3, "GetHashCode", _m_GetHashCode);
		Utils.RegisterFunc(L, -3, "Equals", _m_Equals);
		Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
		Utils.RegisterFunc(L, -3, "IsNull", _m_IsNull);
		Utils.RegisterFunc(L, -2, "name", _g_get_name);
		Utils.RegisterFunc(L, -2, "hideFlags", _g_get_hideFlags);
		Utils.RegisterFunc(L, -1, "name", _s_set_name);
		Utils.RegisterFunc(L, -1, "hideFlags", _s_set_hideFlags);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 11, 0, 0);
		Utils.RegisterFunc(L, -4, "InstantiateAsync", _m_InstantiateAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "Instantiate", _m_Instantiate_xlua_st_);
		Utils.RegisterFunc(L, -4, "Destroy", _m_Destroy_xlua_st_);
		Utils.RegisterFunc(L, -4, "DestroyImmediate", _m_DestroyImmediate_xlua_st_);
		Utils.RegisterFunc(L, -4, "FindObjectsOfType", _m_FindObjectsOfType_xlua_st_);
		Utils.RegisterFunc(L, -4, "FindObjectsByType", _m_FindObjectsByType_xlua_st_);
		Utils.RegisterFunc(L, -4, "DontDestroyOnLoad", _m_DontDestroyOnLoad_xlua_st_);
		Utils.RegisterFunc(L, -4, "FindObjectOfType", _m_FindObjectOfType_xlua_st_);
		Utils.RegisterFunc(L, -4, "FindFirstObjectByType", _m_FindFirstObjectByType_xlua_st_);
		Utils.RegisterFunc(L, -4, "FindAnyObjectByType", _m_FindAnyObjectByType_xlua_st_);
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
				UnityEngine.Object o = new UnityEngine.Object();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __EqMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<UnityEngine.Object>(L, 2))
			{
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				UnityEngine.Object obj2 = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
				LuaRef.lua_pushboolean(L, obj == obj2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need UnityEngine.Object!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInstanceID(IntPtr L)
	{
		try
		{
			int instanceID = ((UnityEngine.Object)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetInstanceID();
			LuaRef.xlua_pushinteger(L, instanceID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHashCode(IntPtr L)
	{
		try
		{
			int hashCode = ((UnityEngine.Object)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
			LuaRef.xlua_pushinteger(L, hashCode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Equals(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.FastGetCSObj(L, 1);
			object obj2 = objectTranslator.GetObject(L, 2, typeof(object));
			bool value = obj.Equals(obj2);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InstantiateAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
			{
				AsyncInstantiateOperation<UnityEngine.Object> o = UnityEngine.Object.InstantiateAsync((UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object)));
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				UnityEngine.Object original = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				int count = LuaRef.xlua_tointeger(L, 2);
				AsyncInstantiateOperation<UnityEngine.Object> o2 = UnityEngine.Object.InstantiateAsync(original, count);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Transform>(L, 2))
			{
				UnityEngine.Object original2 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				Transform parent = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				AsyncInstantiateOperation<UnityEngine.Object> o3 = UnityEngine.Object.InstantiateAsync(original2, parent);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<InstantiateParameters>(L, 2))
			{
				UnityEngine.Object original3 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				objectTranslator.Get(L, 2, out InstantiateParameters v);
				AsyncInstantiateOperation<UnityEngine.Object> o4 = UnityEngine.Object.InstantiateAsync(original3, v);
				objectTranslator.Push(L, o4);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Transform>(L, 3))
			{
				UnityEngine.Object original4 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				int count2 = LuaRef.xlua_tointeger(L, 2);
				Transform parent2 = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				AsyncInstantiateOperation<UnityEngine.Object> o5 = UnityEngine.Object.InstantiateAsync(original4, count2, parent2);
				objectTranslator.Push(L, o5);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<InstantiateParameters>(L, 3))
			{
				UnityEngine.Object original5 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				int count3 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out InstantiateParameters v2);
				AsyncInstantiateOperation<UnityEngine.Object> o6 = UnityEngine.Object.InstantiateAsync(original5, count3, v2);
				objectTranslator.Push(L, o6);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3))
			{
				UnityEngine.Object original6 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				objectTranslator.Get(L, 2, out Vector3 val);
				objectTranslator.Get(L, 3, out Quaternion val2);
				AsyncInstantiateOperation<UnityEngine.Object> o7 = UnityEngine.Object.InstantiateAsync(original6, val, val2);
				objectTranslator.Push(L, o7);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4))
			{
				UnityEngine.Object original7 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				int count4 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val3);
				objectTranslator.Get(L, 4, out Quaternion val4);
				AsyncInstantiateOperation<UnityEngine.Object> o8 = UnityEngine.Object.InstantiateAsync(original7, count4, val3, val4);
				objectTranslator.Push(L, o8);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Transform>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4))
			{
				UnityEngine.Object original8 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				Transform parent3 = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				objectTranslator.Get(L, 3, out Vector3 val5);
				objectTranslator.Get(L, 4, out Quaternion val6);
				AsyncInstantiateOperation<UnityEngine.Object> o9 = UnityEngine.Object.InstantiateAsync(original8, parent3, val5, val6);
				objectTranslator.Push(L, o9);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && objectTranslator.Assignable<InstantiateParameters>(L, 4))
			{
				UnityEngine.Object original9 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				objectTranslator.Get(L, 2, out Vector3 val7);
				objectTranslator.Get(L, 3, out Quaternion val8);
				objectTranslator.Get(L, 4, out InstantiateParameters v3);
				AsyncInstantiateOperation<UnityEngine.Object> o10 = UnityEngine.Object.InstantiateAsync(original9, val7, val8, v3);
				objectTranslator.Push(L, o10);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Transform>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && objectTranslator.Assignable<Quaternion>(L, 5))
			{
				UnityEngine.Object original10 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				int count5 = LuaRef.xlua_tointeger(L, 2);
				Transform parent4 = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
				objectTranslator.Get(L, 4, out Vector3 val9);
				objectTranslator.Get(L, 5, out Quaternion val10);
				AsyncInstantiateOperation<UnityEngine.Object> o11 = UnityEngine.Object.InstantiateAsync(original10, count5, parent4, val9, val10);
				objectTranslator.Push(L, o11);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<InstantiateParameters>(L, 5))
			{
				UnityEngine.Object original11 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				int count6 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val11);
				objectTranslator.Get(L, 4, out Quaternion val12);
				objectTranslator.Get(L, 5, out InstantiateParameters v4);
				AsyncInstantiateOperation<UnityEngine.Object> o12 = UnityEngine.Object.InstantiateAsync(original11, count6, val11, val12, v4);
				objectTranslator.Push(L, o12);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.InstantiateAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Instantiate_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
			{
				UnityEngine.Object o = UnityEngine.Object.Instantiate((UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object)));
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
			{
				UnityEngine.Object o2 = UnityEngine.Object.Instantiate((UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object)));
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Scene>(L, 2))
			{
				UnityEngine.Object original = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				objectTranslator.Get(L, 2, out Scene v);
				UnityEngine.Object o3 = UnityEngine.Object.Instantiate(original, v);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<InstantiateParameters>(L, 2))
			{
				UnityEngine.Object original2 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				objectTranslator.Get(L, 2, out InstantiateParameters v2);
				UnityEngine.Object o4 = UnityEngine.Object.Instantiate(original2, v2);
				objectTranslator.Push(L, o4);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Transform>(L, 2))
			{
				UnityEngine.Object original3 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				Transform parent = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				UnityEngine.Object o5 = UnityEngine.Object.Instantiate(original3, parent);
				objectTranslator.Push(L, o5);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Transform>(L, 2))
			{
				UnityEngine.Object original4 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				Transform parent2 = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				UnityEngine.Object o6 = UnityEngine.Object.Instantiate(original4, parent2);
				objectTranslator.Push(L, o6);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Transform>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				UnityEngine.Object original5 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				Transform parent3 = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				bool instantiateInWorldSpace = LuaRef.lua_toboolean(L, 3);
				UnityEngine.Object o7 = UnityEngine.Object.Instantiate(original5, parent3, instantiateInWorldSpace);
				objectTranslator.Push(L, o7);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Transform>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				UnityEngine.Object original6 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				Transform parent4 = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				bool instantiateInWorldSpace2 = LuaRef.lua_toboolean(L, 3);
				UnityEngine.Object o8 = UnityEngine.Object.Instantiate(original6, parent4, instantiateInWorldSpace2);
				objectTranslator.Push(L, o8);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3))
			{
				UnityEngine.Object original7 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				objectTranslator.Get(L, 2, out Vector3 val);
				objectTranslator.Get(L, 3, out Quaternion val2);
				UnityEngine.Object o9 = UnityEngine.Object.Instantiate(original7, val, val2);
				objectTranslator.Push(L, o9);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3))
			{
				UnityEngine.Object original8 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				objectTranslator.Get(L, 2, out Vector3 val3);
				objectTranslator.Get(L, 3, out Quaternion val4);
				UnityEngine.Object o10 = UnityEngine.Object.Instantiate(original8, val3, val4);
				objectTranslator.Push(L, o10);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && objectTranslator.Assignable<Transform>(L, 4))
			{
				UnityEngine.Object original9 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				objectTranslator.Get(L, 2, out Vector3 val5);
				objectTranslator.Get(L, 3, out Quaternion val6);
				UnityEngine.Object o11 = UnityEngine.Object.Instantiate(parent: (Transform)objectTranslator.GetObject(L, 4, typeof(Transform)), original: original9, position: val5, rotation: val6);
				objectTranslator.Push(L, o11);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && objectTranslator.Assignable<InstantiateParameters>(L, 4))
			{
				UnityEngine.Object original10 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				objectTranslator.Get(L, 2, out Vector3 val7);
				objectTranslator.Get(L, 3, out Quaternion val8);
				objectTranslator.Get(L, 4, out InstantiateParameters v3);
				UnityEngine.Object o12 = UnityEngine.Object.Instantiate(original10, val7, val8, v3);
				objectTranslator.Push(L, o12);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3) && objectTranslator.Assignable<Transform>(L, 4))
			{
				UnityEngine.Object original11 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				objectTranslator.Get(L, 2, out Vector3 val9);
				objectTranslator.Get(L, 3, out Quaternion val10);
				UnityEngine.Object o13 = UnityEngine.Object.Instantiate(parent: (Transform)objectTranslator.GetObject(L, 4, typeof(Transform)), original: original11, position: val9, rotation: val10);
				objectTranslator.Push(L, o13);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.Instantiate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Destroy_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
			{
				UnityEngine.Object.Destroy((UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object)));
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				float t = (float)LuaRef.lua_tonumber(L, 2);
				UnityEngine.Object.Destroy(obj, t);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.Destroy!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyImmediate_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
			{
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object)));
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				bool allowDestroyingAssets = LuaRef.lua_toboolean(L, 2);
				UnityEngine.Object.DestroyImmediate(obj, allowDestroyingAssets);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.DestroyImmediate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindObjectsOfType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Type>(L, 1))
			{
				UnityEngine.Object[] o = UnityEngine.Object.FindObjectsOfType((Type)objectTranslator.GetObject(L, 1, typeof(Type)));
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Type>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				Type type = (Type)objectTranslator.GetObject(L, 1, typeof(Type));
				bool includeInactive = LuaRef.lua_toboolean(L, 2);
				UnityEngine.Object[] o2 = UnityEngine.Object.FindObjectsOfType(type, includeInactive);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.FindObjectsOfType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindObjectsByType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Type>(L, 1) && objectTranslator.Assignable<FindObjectsSortMode>(L, 2))
			{
				Type type = (Type)objectTranslator.GetObject(L, 1, typeof(Type));
				objectTranslator.Get(L, 2, out FindObjectsSortMode v);
				UnityEngine.Object[] o = UnityEngine.Object.FindObjectsByType(type, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Type>(L, 1) && objectTranslator.Assignable<FindObjectsInactive>(L, 2) && objectTranslator.Assignable<FindObjectsSortMode>(L, 3))
			{
				Type type2 = (Type)objectTranslator.GetObject(L, 1, typeof(Type));
				objectTranslator.Get(L, 2, out FindObjectsInactive v2);
				objectTranslator.Get(L, 3, out FindObjectsSortMode v3);
				UnityEngine.Object[] o2 = UnityEngine.Object.FindObjectsByType(type2, v2, v3);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.FindObjectsByType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DontDestroyOnLoad_xlua_st_(IntPtr L)
	{
		try
		{
			UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(UnityEngine.Object)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindObjectOfType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Type>(L, 1))
			{
				UnityEngine.Object o = UnityEngine.Object.FindObjectOfType((Type)objectTranslator.GetObject(L, 1, typeof(Type)));
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Type>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				Type type = (Type)objectTranslator.GetObject(L, 1, typeof(Type));
				bool includeInactive = LuaRef.lua_toboolean(L, 2);
				UnityEngine.Object o2 = UnityEngine.Object.FindObjectOfType(type, includeInactive);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.FindObjectOfType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindFirstObjectByType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Type>(L, 1))
			{
				UnityEngine.Object o = UnityEngine.Object.FindFirstObjectByType((Type)objectTranslator.GetObject(L, 1, typeof(Type)));
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Type>(L, 1) && objectTranslator.Assignable<FindObjectsInactive>(L, 2))
			{
				Type type = (Type)objectTranslator.GetObject(L, 1, typeof(Type));
				objectTranslator.Get(L, 2, out FindObjectsInactive v);
				UnityEngine.Object o2 = UnityEngine.Object.FindFirstObjectByType(type, v);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.FindFirstObjectByType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindAnyObjectByType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Type>(L, 1))
			{
				UnityEngine.Object o = UnityEngine.Object.FindAnyObjectByType((Type)objectTranslator.GetObject(L, 1, typeof(Type)));
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Type>(L, 1) && objectTranslator.Assignable<FindObjectsInactive>(L, 2))
			{
				Type type = (Type)objectTranslator.GetObject(L, 1, typeof(Type));
				objectTranslator.Get(L, 2, out FindObjectsInactive v);
				UnityEngine.Object o2 = UnityEngine.Object.FindAnyObjectByType(type, v);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.FindAnyObjectByType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToString(IntPtr L)
	{
		try
		{
			string str = ((UnityEngine.Object)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNull(IntPtr L)
	{
		try
		{
			bool value = ((UnityEngine.Object)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsNull();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_name(IntPtr L)
	{
		try
		{
			UnityEngine.Object obj = (UnityEngine.Object)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, obj.name);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hideFlags(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, obj.hideFlags);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_name(IntPtr L)
	{
		try
		{
			((UnityEngine.Object)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).name = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hideFlags(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HideFlags v);
			obj.hideFlags = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
