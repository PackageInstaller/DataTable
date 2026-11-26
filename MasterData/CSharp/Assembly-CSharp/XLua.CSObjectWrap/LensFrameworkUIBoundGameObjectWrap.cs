using System;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUIBoundGameObjectWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BoundGameObject);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 0, 0);
		Utils.RegisterFunc(L, -4, "Destroy", _m_Destroy_xlua_st_);
		Utils.RegisterFunc(L, -4, "DestroyImmediate", _m_DestroyImmediate_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnbindByUIBinding", _m_UnbindByUIBinding_xlua_st_);
		Utils.RegisterFunc(L, -4, "Unbind", _m_Unbind_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Framework.UI.BoundGameObject does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Destroy_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				bool byUIBind = LuaRef.lua_toboolean(L, 2);
				BoundGameObject.Destroy(obj, byUIBind);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
			{
				BoundGameObject.Destroy((UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.BoundGameObject.Destroy!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyImmediate_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				bool byUIBind = LuaRef.lua_toboolean(L, 2);
				BoundGameObject.DestroyImmediate(obj, byUIBind);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
			{
				BoundGameObject.DestroyImmediate((UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.BoundGameObject.DestroyImmediate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnbindByUIBinding_xlua_st_(IntPtr L)
	{
		try
		{
			BoundGameObject.UnbindByUIBinding((GameObject)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(GameObject)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Unbind_xlua_st_(IntPtr L)
	{
		try
		{
			BoundGameObject.Unbind((GameObject)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(GameObject)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
