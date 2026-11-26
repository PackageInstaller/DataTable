using System;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIPetAttrCalcContextWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PetAttrCalcContext);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 7, 7);
		Utils.RegisterFunc(L, -3, "Resolve", _m_Resolve);
		Utils.RegisterFunc(L, -3, "SetComprehensionFactorOverride", _m_SetComprehensionFactorOverride);
		Utils.RegisterFunc(L, -2, "guid", _g_get_guid);
		Utils.RegisterFunc(L, -2, "lv", _g_get_lv);
		Utils.RegisterFunc(L, -2, "configId", _g_get_configId);
		Utils.RegisterFunc(L, -2, "heroId", _g_get_heroId);
		Utils.RegisterFunc(L, -2, "isKiboArena", _g_get_isKiboArena);
		Utils.RegisterFunc(L, -2, "petData", _g_get_petData);
		Utils.RegisterFunc(L, -2, "isPreview", _g_get_isPreview);
		Utils.RegisterFunc(L, -1, "guid", _s_set_guid);
		Utils.RegisterFunc(L, -1, "lv", _s_set_lv);
		Utils.RegisterFunc(L, -1, "configId", _s_set_configId);
		Utils.RegisterFunc(L, -1, "heroId", _s_set_heroId);
		Utils.RegisterFunc(L, -1, "isKiboArena", _s_set_isKiboArena);
		Utils.RegisterFunc(L, -1, "petData", _s_set_petData);
		Utils.RegisterFunc(L, -1, "isPreview", _s_set_isPreview);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterFunc(L, -4, "Create", _m_Create_xlua_st_);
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
				PetAttrCalcContext o = new PetAttrCalcContext();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.PetAttrCalcContext constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Resolve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetAttrCalcContext petAttrCalcContext = (PetAttrCalcContext)objectTranslator.FastGetCSObj(L, 1);
			PetData data = (PetData)objectTranslator.GetObject(L, 2, typeof(PetData));
			petAttrCalcContext.Resolve(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetComprehensionFactorOverride(IntPtr L)
	{
		try
		{
			PetAttrCalcContext petAttrCalcContext = (PetAttrCalcContext)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int attrId = LuaRef.xlua_tointeger(L, 2);
			double factor = LuaRef.lua_tonumber(L, 3);
			petAttrCalcContext.SetComprehensionFactorOverride(attrId, factor);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Create_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetAttrCalcContext o = PetAttrCalcContext.Create((PetData)objectTranslator.GetObject(L, 1, typeof(PetData)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_guid(IntPtr L)
	{
		try
		{
			PetAttrCalcContext petAttrCalcContext = (PetAttrCalcContext)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, petAttrCalcContext.guid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lv(IntPtr L)
	{
		try
		{
			PetAttrCalcContext petAttrCalcContext = (PetAttrCalcContext)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, petAttrCalcContext.lv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_configId(IntPtr L)
	{
		try
		{
			PetAttrCalcContext petAttrCalcContext = (PetAttrCalcContext)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, petAttrCalcContext.configId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroId(IntPtr L)
	{
		try
		{
			PetAttrCalcContext petAttrCalcContext = (PetAttrCalcContext)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, petAttrCalcContext.heroId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isKiboArena(IntPtr L)
	{
		try
		{
			PetAttrCalcContext petAttrCalcContext = (PetAttrCalcContext)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petAttrCalcContext.isKiboArena);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetAttrCalcContext petAttrCalcContext = (PetAttrCalcContext)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petAttrCalcContext.petData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPreview(IntPtr L)
	{
		try
		{
			PetAttrCalcContext petAttrCalcContext = (PetAttrCalcContext)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petAttrCalcContext.isPreview);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_guid(IntPtr L)
	{
		try
		{
			((PetAttrCalcContext)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).guid = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lv(IntPtr L)
	{
		try
		{
			((PetAttrCalcContext)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lv = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_configId(IntPtr L)
	{
		try
		{
			((PetAttrCalcContext)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).configId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_heroId(IntPtr L)
	{
		try
		{
			((PetAttrCalcContext)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).heroId = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isKiboArena(IntPtr L)
	{
		try
		{
			((PetAttrCalcContext)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isKiboArena = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetAttrCalcContext)objectTranslator.FastGetCSObj(L, 1)).petData = (PetData)objectTranslator.GetObject(L, 2, typeof(PetData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isPreview(IntPtr L)
	{
		try
		{
			((PetAttrCalcContext)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isPreview = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
