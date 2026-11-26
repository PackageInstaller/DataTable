using System;
using System.Collections.Generic;
using Azur.Gameplay;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayUIConfigDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIConfigData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 7, 7);
		Utils.RegisterFunc(L, -2, "config", _g_get_config);
		Utils.RegisterFunc(L, -2, "audioDefault", _g_get_audioDefault);
		Utils.RegisterFunc(L, -2, "prefix", _g_get_prefix);
		Utils.RegisterFunc(L, -2, "memoryWeight", _g_get_memoryWeight);
		Utils.RegisterFunc(L, -2, "pagesExtraProperty", _g_get_pagesExtraProperty);
		Utils.RegisterFunc(L, -2, "auxiliary", _g_get_auxiliary);
		Utils.RegisterFunc(L, -2, "pages", _g_get_pages);
		Utils.RegisterFunc(L, -1, "config", _s_set_config);
		Utils.RegisterFunc(L, -1, "audioDefault", _s_set_audioDefault);
		Utils.RegisterFunc(L, -1, "prefix", _s_set_prefix);
		Utils.RegisterFunc(L, -1, "memoryWeight", _s_set_memoryWeight);
		Utils.RegisterFunc(L, -1, "pagesExtraProperty", _s_set_pagesExtraProperty);
		Utils.RegisterFunc(L, -1, "auxiliary", _s_set_auxiliary);
		Utils.RegisterFunc(L, -1, "pages", _s_set_pages);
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
			if (LuaRef.lua_gettop(L) == 8 && objectTranslator.Assignable<ConfigSection>(L, 2) && objectTranslator.Assignable<AudioDefaultSection>(L, 3) && objectTranslator.Assignable<PrefixSection>(L, 4) && objectTranslator.Assignable<MemoryWeightSection>(L, 5) && objectTranslator.Assignable<PagesExtraPropertySection>(L, 6) && objectTranslator.Assignable<List<AuxiliaryItem>>(L, 7) && objectTranslator.Assignable<Dictionary<string, PageConfig>>(L, 8))
			{
				objectTranslator.Get(L, 2, out ConfigSection v);
				objectTranslator.Get(L, 3, out AudioDefaultSection v2);
				objectTranslator.Get(L, 4, out PrefixSection v3);
				objectTranslator.Get(L, 5, out MemoryWeightSection v4);
				objectTranslator.Get(L, 6, out PagesExtraPropertySection v5);
				List<AuxiliaryItem> auxiliary = (List<AuxiliaryItem>)objectTranslator.GetObject(L, 7, typeof(List<AuxiliaryItem>));
				Dictionary<string, PageConfig> pages = (Dictionary<string, PageConfig>)objectTranslator.GetObject(L, 8, typeof(Dictionary<string, PageConfig>));
				UIConfigData uIConfigData = new UIConfigData(v, v2, v3, v4, v5, auxiliary, pages);
				objectTranslator.Push(L, uIConfigData);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 1)
			{
				objectTranslator.Push(L, default(UIConfigData));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UIConfigData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_config(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			objectTranslator.Push(L, v.config);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_audioDefault(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			objectTranslator.Push(L, v.audioDefault);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_prefix(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			objectTranslator.Push(L, v.prefix);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_memoryWeight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			objectTranslator.Push(L, v.memoryWeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pagesExtraProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			objectTranslator.Push(L, v.pagesExtraProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_auxiliary(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			objectTranslator.Push(L, v.auxiliary);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pages(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			objectTranslator.Push(L, v.pages);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_config(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			objectTranslator.Get(L, 2, out ConfigSection v2);
			v.config = v2;
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_audioDefault(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			objectTranslator.Get(L, 2, out AudioDefaultSection v2);
			v.audioDefault = v2;
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_prefix(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			objectTranslator.Get(L, 2, out PrefixSection v2);
			v.prefix = v2;
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_memoryWeight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			objectTranslator.Get(L, 2, out MemoryWeightSection v2);
			v.memoryWeight = v2;
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pagesExtraProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			objectTranslator.Get(L, 2, out PagesExtraPropertySection v2);
			v.pagesExtraProperty = v2;
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_auxiliary(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			v.auxiliary = (List<AuxiliaryItem>)objectTranslator.GetObject(L, 2, typeof(List<AuxiliaryItem>));
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pages(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out UIConfigData v);
			v.pages = (Dictionary<string, PageConfig>)objectTranslator.GetObject(L, 2, typeof(Dictionary<string, PageConfig>));
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
