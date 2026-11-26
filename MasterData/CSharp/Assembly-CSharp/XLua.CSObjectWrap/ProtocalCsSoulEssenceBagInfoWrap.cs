using System;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class ProtocalCsSoulEssenceBagInfoWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(SoulEssenceBagInfo);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 3, 2);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "soulessences", _g_get_soulessences);
		Utils.RegisterFunc(L, -2, "delPos", _g_get_delPos);
		Utils.RegisterFunc(L, -2, "cfgStoryIds", _g_get_cfgStoryIds);
		Utils.RegisterFunc(L, -1, "delPos", _s_set_delPos);
		Utils.RegisterFunc(L, -1, "cfgStoryIds", _s_set_cfgStoryIds);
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
				SoulEssenceBagInfo o = new SoulEssenceBagInfo();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Protocal.Cs.SoulEssenceBagInfo constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset(IntPtr L)
	{
		try
		{
			((SoulEssenceBagInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_soulessences(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SoulEssenceBagInfo soulEssenceBagInfo = (SoulEssenceBagInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, soulEssenceBagInfo.soulessences);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_delPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SoulEssenceBagInfo soulEssenceBagInfo = (SoulEssenceBagInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, soulEssenceBagInfo.delPos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cfgStoryIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SoulEssenceBagInfo soulEssenceBagInfo = (SoulEssenceBagInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, soulEssenceBagInfo.cfgStoryIds);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_delPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SoulEssenceBagInfo)objectTranslator.FastGetCSObj(L, 1)).delPos = (uint[])objectTranslator.GetObject(L, 2, typeof(uint[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cfgStoryIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SoulEssenceBagInfo)objectTranslator.FastGetCSObj(L, 1)).cfgStoryIds = (uint[])objectTranslator.GetObject(L, 2, typeof(uint[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
