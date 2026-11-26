using System;
using Lens.Gameplay.Home;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayHomeHomeModule_WishWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeModule_Wish);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 1, 0);
		Utils.RegisterFunc(L, -3, "AddWishlist", _m_AddWishlist);
		Utils.RegisterFunc(L, -3, "UpdateWishlist", _m_UpdateWishlist);
		Utils.RegisterFunc(L, -3, "RemoveWishlist", _m_RemoveWishlist);
		Utils.RegisterFunc(L, -3, "TraceWishItem", _m_TraceWishItem);
		Utils.RegisterFunc(L, -3, "UntraceWishItem", _m_UntraceWishItem);
		Utils.RegisterFunc(L, -3, "SetWishSelect", _m_SetWishSelect);
		Utils.RegisterFunc(L, -3, "TryGetWishItem", _m_TryGetWishItem);
		Utils.RegisterFunc(L, -3, "TryGetCurTraceItem", _m_TryGetCurTraceItem);
		Utils.RegisterFunc(L, -3, "GetProductCount", _m_GetProductCount);
		Utils.RegisterFunc(L, -3, "IsReachLimitNum", _m_IsReachLimitNum);
		Utils.RegisterFunc(L, -2, "WishList", _g_get_WishList);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterObject(L, translator, -4, "TYPE_HOME_BUILDING", 13);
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
				HomeModule_Wish o = new HomeModule_Wish();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Wish constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddWishlist(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Wish homeModule_Wish = (HomeModule_Wish)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<uint[]>(L, 4))
			{
				int product_id = LuaRef.xlua_tointeger(L, 2);
				uint count = LuaRef.xlua_touint(L, 3);
				uint[] selects = (uint[])objectTranslator.GetObject(L, 4, typeof(uint[]));
				homeModule_Wish.AddWishlist(product_id, count, selects);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int product_id2 = LuaRef.xlua_tointeger(L, 2);
				uint count2 = LuaRef.xlua_touint(L, 3);
				homeModule_Wish.AddWishlist(product_id2, count2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Wish.AddWishlist!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateWishlist(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Wish homeModule_Wish = (HomeModule_Wish)objectTranslator.FastGetCSObj(L, 1);
			HomeMaterialWishlist wishData = (HomeMaterialWishlist)objectTranslator.GetObject(L, 2, typeof(HomeMaterialWishlist));
			homeModule_Wish.UpdateWishlist(wishData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveWishlist(IntPtr L)
	{
		try
		{
			HomeModule_Wish homeModule_Wish = (HomeModule_Wish)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint uid = LuaRef.xlua_touint(L, 2);
			homeModule_Wish.RemoveWishlist(uid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TraceWishItem(IntPtr L)
	{
		try
		{
			HomeModule_Wish homeModule_Wish = (HomeModule_Wish)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint uid = LuaRef.xlua_touint(L, 2);
			homeModule_Wish.TraceWishItem(uid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UntraceWishItem(IntPtr L)
	{
		try
		{
			HomeModule_Wish homeModule_Wish = (HomeModule_Wish)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint uid = LuaRef.xlua_touint(L, 2);
			homeModule_Wish.UntraceWishItem(uid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWishSelect(IntPtr L)
	{
		try
		{
			HomeModule_Wish homeModule_Wish = (HomeModule_Wish)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint uid = LuaRef.xlua_touint(L, 2);
			int group_id = LuaRef.xlua_tointeger(L, 3);
			uint select_id = LuaRef.xlua_touint(L, 4);
			homeModule_Wish.SetWishSelect(uid, group_id, select_id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetWishItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Wish homeModule_Wish = (HomeModule_Wish)objectTranslator.FastGetCSObj(L, 1);
			uint uid = LuaRef.xlua_touint(L, 2);
			bool value = homeModule_Wish.TryGetWishItem(uid, out var wishItem);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, wishItem);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetCurTraceItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool value = ((HomeModule_Wish)objectTranslator.FastGetCSObj(L, 1)).TryGetCurTraceItem(out var wishItem);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, wishItem);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetProductCount(IntPtr L)
	{
		try
		{
			HomeModule_Wish homeModule_Wish = (HomeModule_Wish)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int product_id = LuaRef.xlua_tointeger(L, 2);
			int productCount = homeModule_Wish.GetProductCount(product_id);
			LuaRef.xlua_pushinteger(L, productCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsReachLimitNum(IntPtr L)
	{
		try
		{
			bool value = ((HomeModule_Wish)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsReachLimitNum();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WishList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Wish homeModule_Wish = (HomeModule_Wish)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeModule_Wish.WishList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
