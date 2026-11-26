using System;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class ProtocalCsCommonItemWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CommonItem);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 25, 11, 9);
		Utils.RegisterFunc(L, -3, "SetItemid", _m_SetItemid);
		Utils.RegisterFunc(L, -3, "ShouldSerializeItemid", _m_ShouldSerializeItemid);
		Utils.RegisterFunc(L, -3, "ResetItemid", _m_ResetItemid);
		Utils.RegisterFunc(L, -3, "SetItemnum", _m_SetItemnum);
		Utils.RegisterFunc(L, -3, "ShouldSerializeItemnum", _m_ShouldSerializeItemnum);
		Utils.RegisterFunc(L, -3, "ResetItemnum", _m_ResetItemnum);
		Utils.RegisterFunc(L, -3, "SetDeadtime", _m_SetDeadtime);
		Utils.RegisterFunc(L, -3, "ShouldSerializeDeadtime", _m_ShouldSerializeDeadtime);
		Utils.RegisterFunc(L, -3, "ResetDeadtime", _m_ResetDeadtime);
		Utils.RegisterFunc(L, -3, "SetItemtype", _m_SetItemtype);
		Utils.RegisterFunc(L, -3, "ShouldSerializeItemtype", _m_ShouldSerializeItemtype);
		Utils.RegisterFunc(L, -3, "ResetItemtype", _m_ResetItemtype);
		Utils.RegisterFunc(L, -3, "SetGuid", _m_SetGuid);
		Utils.RegisterFunc(L, -3, "ShouldSerializeGuid", _m_ShouldSerializeGuid);
		Utils.RegisterFunc(L, -3, "ResetGuid", _m_ResetGuid);
		Utils.RegisterFunc(L, -3, "SetMoreItemnum", _m_SetMoreItemnum);
		Utils.RegisterFunc(L, -3, "ShouldSerializeMoreItemnum", _m_ShouldSerializeMoreItemnum);
		Utils.RegisterFunc(L, -3, "ResetMoreItemnum", _m_ResetMoreItemnum);
		Utils.RegisterFunc(L, -3, "SetSortArg1", _m_SetSortArg1);
		Utils.RegisterFunc(L, -3, "ShouldSerializeSortArg1", _m_ShouldSerializeSortArg1);
		Utils.RegisterFunc(L, -3, "ResetSortArg1", _m_ResetSortArg1);
		Utils.RegisterFunc(L, -3, "SetSortArg2", _m_SetSortArg2);
		Utils.RegisterFunc(L, -3, "ShouldSerializeSortArg2", _m_ShouldSerializeSortArg2);
		Utils.RegisterFunc(L, -3, "ResetSortArg2", _m_ResetSortArg2);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "itemid", _g_get_itemid);
		Utils.RegisterFunc(L, -2, "itemnum", _g_get_itemnum);
		Utils.RegisterFunc(L, -2, "deadtime", _g_get_deadtime);
		Utils.RegisterFunc(L, -2, "exts", _g_get_exts);
		Utils.RegisterFunc(L, -2, "itemtype", _g_get_itemtype);
		Utils.RegisterFunc(L, -2, "varitems", _g_get_varitems);
		Utils.RegisterFunc(L, -2, "guid", _g_get_guid);
		Utils.RegisterFunc(L, -2, "extContexts", _g_get_extContexts);
		Utils.RegisterFunc(L, -2, "moreItemnum", _g_get_moreItemnum);
		Utils.RegisterFunc(L, -2, "sortArg1", _g_get_sortArg1);
		Utils.RegisterFunc(L, -2, "sortArg2", _g_get_sortArg2);
		Utils.RegisterFunc(L, -1, "itemid", _s_set_itemid);
		Utils.RegisterFunc(L, -1, "itemnum", _s_set_itemnum);
		Utils.RegisterFunc(L, -1, "deadtime", _s_set_deadtime);
		Utils.RegisterFunc(L, -1, "exts", _s_set_exts);
		Utils.RegisterFunc(L, -1, "itemtype", _s_set_itemtype);
		Utils.RegisterFunc(L, -1, "guid", _s_set_guid);
		Utils.RegisterFunc(L, -1, "moreItemnum", _s_set_moreItemnum);
		Utils.RegisterFunc(L, -1, "sortArg1", _s_set_sortArg1);
		Utils.RegisterFunc(L, -1, "sortArg2", _s_set_sortArg2);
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
				CommonItem o = new CommonItem();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Protocal.Cs.CommonItem constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetItemid(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint itemid = LuaRef.xlua_touint(L, 2);
			commonItem.SetItemid(itemid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeItemid(IntPtr L)
	{
		try
		{
			bool value = ((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeItemid();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetItemid(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetItemid();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetItemnum(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint itemnum = LuaRef.xlua_touint(L, 2);
			commonItem.SetItemnum(itemnum);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeItemnum(IntPtr L)
	{
		try
		{
			bool value = ((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeItemnum();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetItemnum(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetItemnum();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDeadtime(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint deadtime = LuaRef.xlua_touint(L, 2);
			commonItem.SetDeadtime(deadtime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeDeadtime(IntPtr L)
	{
		try
		{
			bool value = ((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeDeadtime();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetDeadtime(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetDeadtime();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetItemtype(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint itemtype = LuaRef.xlua_touint(L, 2);
			commonItem.SetItemtype(itemtype);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeItemtype(IntPtr L)
	{
		try
		{
			bool value = ((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeItemtype();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetItemtype(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetItemtype();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGuid(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			commonItem.SetGuid(guid);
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
			bool value = ((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeGuid();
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
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetGuid();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMoreItemnum(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint moreItemnum = LuaRef.xlua_touint(L, 2);
			commonItem.SetMoreItemnum(moreItemnum);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeMoreItemnum(IntPtr L)
	{
		try
		{
			bool value = ((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeMoreItemnum();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetMoreItemnum(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetMoreItemnum();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSortArg1(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint sortArg = LuaRef.xlua_touint(L, 2);
			commonItem.SetSortArg1(sortArg);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeSortArg1(IntPtr L)
	{
		try
		{
			bool value = ((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeSortArg1();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetSortArg1(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetSortArg1();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSortArg2(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint sortArg = LuaRef.xlua_touint(L, 2);
			commonItem.SetSortArg2(sortArg);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeSortArg2(IntPtr L)
	{
		try
		{
			bool value = ((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeSortArg2();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetSortArg2(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetSortArg2();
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
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_itemid(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, commonItem.itemid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_itemnum(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, commonItem.itemnum);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deadtime(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, commonItem.deadtime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_exts(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CommonItem commonItem = (CommonItem)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, commonItem.exts);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_itemtype(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, commonItem.itemtype);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_varitems(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CommonItem commonItem = (CommonItem)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, commonItem.varitems);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_guid(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, commonItem.guid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_extContexts(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CommonItem commonItem = (CommonItem)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, commonItem.extContexts);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moreItemnum(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, commonItem.moreItemnum);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sortArg1(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, commonItem.sortArg1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sortArg2(IntPtr L)
	{
		try
		{
			CommonItem commonItem = (CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, commonItem.sortArg2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_itemid(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).itemid = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_itemnum(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).itemnum = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_deadtime(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).deadtime = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_exts(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CommonItem)objectTranslator.FastGetCSObj(L, 1)).exts = (uint[])objectTranslator.GetObject(L, 2, typeof(uint[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_itemtype(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).itemtype = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_guid(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).guid = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_moreItemnum(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).moreItemnum = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sortArg1(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sortArg1 = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sortArg2(IntPtr L)
	{
		try
		{
			((CommonItem)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sortArg2 = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
