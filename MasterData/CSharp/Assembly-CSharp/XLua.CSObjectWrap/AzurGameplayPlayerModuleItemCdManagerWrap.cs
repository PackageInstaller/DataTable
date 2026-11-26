using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.UI.ItemCD;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleItemCdManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ItemCdManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 0, 0);
		Utils.RegisterFunc(L, -3, "GetMedicineInfo", _m_GetMedicineInfo);
		Utils.RegisterFunc(L, -3, "GetMedicineInfoByType", _m_GetMedicineInfoByType);
		Utils.RegisterFunc(L, -3, "GetItemCdStore", _m_GetItemCdStore);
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
				ItemCdManager o = new ItemCdManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.ItemCdManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMedicineInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<uint, MedicineInfo> medicineInfo = ((ItemCdManager)objectTranslator.FastGetCSObj(L, 1)).GetMedicineInfo();
			objectTranslator.Push(L, medicineInfo);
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
			ItemCdManager itemCdManager = (ItemCdManager)objectTranslator.FastGetCSObj(L, 1);
			uint type = LuaRef.xlua_touint(L, 2);
			MedicineInfo medicineInfoByType = itemCdManager.GetMedicineInfoByType(type);
			objectTranslator.Push(L, medicineInfoByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetItemCdStore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ItemCdStore itemCdStore = ((ItemCdManager)objectTranslator.FastGetCSObj(L, 1)).GetItemCdStore();
			objectTranslator.Push(L, itemCdStore);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
