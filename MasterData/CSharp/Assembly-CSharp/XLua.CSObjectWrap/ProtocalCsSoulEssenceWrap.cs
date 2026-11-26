using System;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class ProtocalCsSoulEssenceWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(SoulEssence);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 31, 10, 10);
		Utils.RegisterFunc(L, -3, "SetGuid", _m_SetGuid);
		Utils.RegisterFunc(L, -3, "ShouldSerializeGuid", _m_ShouldSerializeGuid);
		Utils.RegisterFunc(L, -3, "ResetGuid", _m_ResetGuid);
		Utils.RegisterFunc(L, -3, "SetId", _m_SetId);
		Utils.RegisterFunc(L, -3, "ShouldSerializeId", _m_ShouldSerializeId);
		Utils.RegisterFunc(L, -3, "ResetId", _m_ResetId);
		Utils.RegisterFunc(L, -3, "SetLv", _m_SetLv);
		Utils.RegisterFunc(L, -3, "ShouldSerializeLv", _m_ShouldSerializeLv);
		Utils.RegisterFunc(L, -3, "ResetLv", _m_ResetLv);
		Utils.RegisterFunc(L, -3, "SetWearHero", _m_SetWearHero);
		Utils.RegisterFunc(L, -3, "ShouldSerializeWearHero", _m_ShouldSerializeWearHero);
		Utils.RegisterFunc(L, -3, "ResetWearHero", _m_ResetWearHero);
		Utils.RegisterFunc(L, -3, "SetAdvance", _m_SetAdvance);
		Utils.RegisterFunc(L, -3, "ShouldSerializeAdvance", _m_ShouldSerializeAdvance);
		Utils.RegisterFunc(L, -3, "ResetAdvance", _m_ResetAdvance);
		Utils.RegisterFunc(L, -3, "SetExp", _m_SetExp);
		Utils.RegisterFunc(L, -3, "ShouldSerializeExp", _m_ShouldSerializeExp);
		Utils.RegisterFunc(L, -3, "ResetExp", _m_ResetExp);
		Utils.RegisterFunc(L, -3, "SetLock", _m_SetLock);
		Utils.RegisterFunc(L, -3, "ShouldSerializeLock", _m_ShouldSerializeLock);
		Utils.RegisterFunc(L, -3, "ResetLock", _m_ResetLock);
		Utils.RegisterFunc(L, -3, "SetRank", _m_SetRank);
		Utils.RegisterFunc(L, -3, "ShouldSerializeRank", _m_ShouldSerializeRank);
		Utils.RegisterFunc(L, -3, "ResetRank", _m_ResetRank);
		Utils.RegisterFunc(L, -3, "SetNums", _m_SetNums);
		Utils.RegisterFunc(L, -3, "ShouldSerializeNums", _m_ShouldSerializeNums);
		Utils.RegisterFunc(L, -3, "ResetNums", _m_ResetNums);
		Utils.RegisterFunc(L, -3, "SetZombie", _m_SetZombie);
		Utils.RegisterFunc(L, -3, "ShouldSerializeZombie", _m_ShouldSerializeZombie);
		Utils.RegisterFunc(L, -3, "ResetZombie", _m_ResetZombie);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "guid", _g_get_guid);
		Utils.RegisterFunc(L, -2, "id", _g_get_id);
		Utils.RegisterFunc(L, -2, "lv", _g_get_lv);
		Utils.RegisterFunc(L, -2, "wearHero", _g_get_wearHero);
		Utils.RegisterFunc(L, -2, "advance", _g_get_advance);
		Utils.RegisterFunc(L, -2, "exp", _g_get_exp);
		Utils.RegisterFunc(L, -2, "lock", _g_get_lock);
		Utils.RegisterFunc(L, -2, "rank", _g_get_rank);
		Utils.RegisterFunc(L, -2, "nums", _g_get_nums);
		Utils.RegisterFunc(L, -2, "zombie", _g_get_zombie);
		Utils.RegisterFunc(L, -1, "guid", _s_set_guid);
		Utils.RegisterFunc(L, -1, "id", _s_set_id);
		Utils.RegisterFunc(L, -1, "lv", _s_set_lv);
		Utils.RegisterFunc(L, -1, "wearHero", _s_set_wearHero);
		Utils.RegisterFunc(L, -1, "advance", _s_set_advance);
		Utils.RegisterFunc(L, -1, "exp", _s_set_exp);
		Utils.RegisterFunc(L, -1, "lock", _s_set_lock);
		Utils.RegisterFunc(L, -1, "rank", _s_set_rank);
		Utils.RegisterFunc(L, -1, "nums", _s_set_nums);
		Utils.RegisterFunc(L, -1, "zombie", _s_set_zombie);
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
				SoulEssence o = new SoulEssence();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Protocal.Cs.SoulEssence constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGuid(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			soulEssence.SetGuid(guid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeGuid(IntPtr L)
	{
		try
		{
			bool value = ((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeGuid();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetGuid(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetGuid();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetId(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint id = LuaRef.xlua_touint(L, 2);
			soulEssence.SetId(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeId(IntPtr L)
	{
		try
		{
			bool value = ((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeId();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetId(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetId();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLv(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint lv = LuaRef.xlua_touint(L, 2);
			soulEssence.SetLv(lv);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeLv(IntPtr L)
	{
		try
		{
			bool value = ((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeLv();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetLv(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetLv();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWearHero(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong wearHero = LuaRef.lua_touint64(L, 2);
			soulEssence.SetWearHero(wearHero);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeWearHero(IntPtr L)
	{
		try
		{
			bool value = ((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeWearHero();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetWearHero(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetWearHero();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAdvance(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint advance = LuaRef.xlua_touint(L, 2);
			soulEssence.SetAdvance(advance);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeAdvance(IntPtr L)
	{
		try
		{
			bool value = ((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeAdvance();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAdvance(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetAdvance();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetExp(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint exp = LuaRef.xlua_touint(L, 2);
			soulEssence.SetExp(exp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeExp(IntPtr L)
	{
		try
		{
			bool value = ((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeExp();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetExp(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetExp();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLock(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool flag = LuaRef.lua_toboolean(L, 2);
			soulEssence.SetLock(flag);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeLock(IntPtr L)
	{
		try
		{
			bool value = ((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeLock();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetLock(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetLock();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRank(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint rank = LuaRef.xlua_touint(L, 2);
			soulEssence.SetRank(rank);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeRank(IntPtr L)
	{
		try
		{
			bool value = ((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeRank();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetRank(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetRank();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetNums(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint nums = LuaRef.xlua_touint(L, 2);
			soulEssence.SetNums(nums);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeNums(IntPtr L)
	{
		try
		{
			bool value = ((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeNums();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetNums(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetNums();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetZombie(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool zombie = LuaRef.lua_toboolean(L, 2);
			soulEssence.SetZombie(zombie);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeZombie(IntPtr L)
	{
		try
		{
			bool value = ((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeZombie();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetZombie(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetZombie();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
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
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, soulEssence.guid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_id(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, soulEssence.id);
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
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, soulEssence.lv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_wearHero(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, soulEssence.wearHero);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_advance(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, soulEssence.advance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_exp(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, soulEssence.exp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lock(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, soulEssence.@lock);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rank(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, soulEssence.rank);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nums(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, soulEssence.nums);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_zombie(IntPtr L)
	{
		try
		{
			SoulEssence soulEssence = (SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, soulEssence.zombie);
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
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).guid = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_id(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).id = LuaRef.xlua_touint(L, 2);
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
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lv = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_wearHero(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).wearHero = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_advance(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).advance = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_exp(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).exp = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lock(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).@lock = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rank(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rank = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_nums(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).nums = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_zombie(IntPtr L)
	{
		try
		{
			((SoulEssence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).zombie = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
