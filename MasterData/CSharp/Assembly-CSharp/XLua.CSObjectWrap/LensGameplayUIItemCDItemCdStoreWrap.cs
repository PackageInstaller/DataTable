using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Lens.Gameplay.UI.ItemCD;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIItemCDItemCdStoreWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ItemCdStore);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 11, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "syncMedicineCdInfo", _m_syncMedicineCdInfo);
		Utils.RegisterFunc(L, -3, "GetMedicineCdInfos", _m_GetMedicineCdInfos);
		Utils.RegisterFunc(L, -3, "GetMedicineInfoByType", _m_GetMedicineInfoByType);
		Utils.RegisterFunc(L, -3, "GetCurrentMedicineCDByType", _m_GetCurrentMedicineCDByType);
		Utils.RegisterFunc(L, -3, "RegisterEvent", _m_RegisterEvent);
		Utils.RegisterFunc(L, -3, "UnregisterEvent", _m_UnregisterEvent);
		Utils.RegisterFunc(L, -3, "HasCoolDown", _m_HasCoolDown);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "UpdateTick", _m_UpdateTick);
		Utils.RegisterFunc(L, -3, "GetCurrentUnixTimestamp", _m_GetCurrentUnixTimestamp);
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
				ItemCdStore o = new ItemCdStore();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.ItemCD.ItemCdStore constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			((ItemCdStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_syncMedicineCdInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ItemCdStore itemCdStore = (ItemCdStore)objectTranslator.FastGetCSObj(L, 1);
			SCMedicineInfoSync infoSync = (SCMedicineInfoSync)objectTranslator.GetObject(L, 2, typeof(SCMedicineInfoSync));
			itemCdStore.syncMedicineCdInfo(infoSync);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMedicineCdInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<uint, MedicineInfo> medicineCdInfos = ((ItemCdStore)objectTranslator.FastGetCSObj(L, 1)).GetMedicineCdInfos();
			objectTranslator.Push(L, medicineCdInfos);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMedicineInfoByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ItemCdStore itemCdStore = (ItemCdStore)objectTranslator.FastGetCSObj(L, 1);
			uint type = LuaRef.xlua_touint(L, 2);
			MedicineInfo medicineInfoByType = itemCdStore.GetMedicineInfoByType(type);
			objectTranslator.Push(L, medicineInfoByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentMedicineCDByType(IntPtr L)
	{
		try
		{
			ItemCdStore itemCdStore = (ItemCdStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint type = LuaRef.xlua_touint(L, 2);
			int currentMedicineCDByType = itemCdStore.GetCurrentMedicineCDByType(type);
			LuaRef.xlua_pushinteger(L, currentMedicineCDByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ItemCdStore itemCdStore = (ItemCdStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMedicineCdEvent v);
			IEventDispatcher<EMedicineCdEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EMedicineCdEvent>.Listener>(L, 3);
			itemCdStore.RegisterEvent(v, listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ItemCdStore itemCdStore = (ItemCdStore)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMedicineCdEvent v);
			IEventDispatcher<EMedicineCdEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EMedicineCdEvent>.Listener>(L, 3);
			itemCdStore.UnregisterEvent(v, listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasCoolDown(IntPtr L)
	{
		try
		{
			ItemCdStore itemCdStore = (ItemCdStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint type = LuaRef.xlua_touint(L, 2);
			bool value = itemCdStore.HasCoolDown(type);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((ItemCdStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateTick(IntPtr L)
	{
		try
		{
			ItemCdStore itemCdStore = (ItemCdStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float dt = (float)LuaRef.lua_tonumber(L, 2);
			itemCdStore.UpdateTick(dt);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentUnixTimestamp(IntPtr L)
	{
		try
		{
			uint currentUnixTimestamp = ((ItemCdStore)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentUnixTimestamp();
			LuaRef.xlua_pushuint(L, currentUnixTimestamp);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
