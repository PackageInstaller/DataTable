using System;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using Lens.Framework.Utility;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUtilityLuaUtilityAsyncOperationHandleAnimatorConfigWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LuaUtility.AsyncOperationHandleAnimatorConfig);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 2, 2);
		Utils.RegisterFunc(L, -2, "handle", _g_get_handle);
		Utils.RegisterFunc(L, -2, "config", _g_get_config);
		Utils.RegisterFunc(L, -1, "handle", _s_set_handle);
		Utils.RegisterFunc(L, -1, "config", _s_set_config);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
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
				objectTranslator.Push(L, default(LuaUtility.AsyncOperationHandleAnimatorConfig));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Utility.LuaUtility.AsyncOperationHandleAnimatorConfig constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_handle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleAnimatorConfig v);
			objectTranslator.Push(L, v.handle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_config(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleAnimatorConfig v);
			objectTranslator.Push(L, v.config);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_handle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleAnimatorConfig v);
			objectTranslator.Get(L, 2, out AssetOperation v2);
			v.handle = v2;
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_config(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out LuaUtility.AsyncOperationHandleAnimatorConfig v);
			v.config = (AnimatorConfig)objectTranslator.GetObject(L, 2, typeof(AnimatorConfig));
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
