using System;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIHomeHomeStoreModule_CropWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeStoreModule_Crop);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 4, 1, 0);
		Utils.RegisterFunc(L, -3, "OnInit", _m_OnInit);
		Utils.RegisterFunc(L, -3, "OnClear", _m_OnClear);
		Utils.RegisterFunc(L, -3, "OnSyncHomeStore", _m_OnSyncHomeStore);
		Utils.RegisterFunc(L, -3, "GetIsHomeCropSettingOn", _m_GetIsHomeCropSettingOn);
		Utils.RegisterFunc(L, -2, "homeCropSetting", _g_get_homeCropSetting);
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
				HomeStoreModule_Crop o = new HomeStoreModule_Crop();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Home.HomeStoreModule_Crop constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnInit(IntPtr L)
	{
		try
		{
			((HomeStoreModule_Crop)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnInit();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnClear(IntPtr L)
	{
		try
		{
			((HomeStoreModule_Crop)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnClear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSyncHomeStore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Crop homeStoreModule_Crop = (HomeStoreModule_Crop)objectTranslator.FastGetCSObj(L, 1);
			SCHomeSync data = (SCHomeSync)objectTranslator.GetObject(L, 2, typeof(SCHomeSync));
			homeStoreModule_Crop.OnSyncHomeStore(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsHomeCropSettingOn(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeStoreModule_Crop homeStoreModule_Crop = (HomeStoreModule_Crop)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeStoreModule_Crop.EHomeCorpSetting val);
			bool isHomeCropSettingOn = homeStoreModule_Crop.GetIsHomeCropSettingOn(val);
			LuaRef.lua_pushboolean(L, isHomeCropSettingOn);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_homeCropSetting(IntPtr L)
	{
		try
		{
			HomeStoreModule_Crop homeStoreModule_Crop = (HomeStoreModule_Crop)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, homeStoreModule_Crop.homeCropSetting);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
