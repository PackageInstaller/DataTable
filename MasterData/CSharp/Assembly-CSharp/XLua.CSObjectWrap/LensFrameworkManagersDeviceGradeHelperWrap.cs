using System;
using Lens.Framework.Managers;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersDeviceGradeHelperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DeviceGradeHelper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 1, 1);
		Utils.RegisterFunc(L, -4, "GetGrade", _m_GetGrade_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsLowMemoryDevice", _m_IsLowMemoryDevice_xlua_st_);
		Utils.RegisterFunc(L, -2, "LowMemoryModeFlag", _g_get_LowMemoryModeFlag);
		Utils.RegisterFunc(L, -1, "LowMemoryModeFlag", _s_set_LowMemoryModeFlag);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Framework.Managers.DeviceGradeHelper does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGrade_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DeviceGradeHelper.GradeInfo grade = DeviceGradeHelper.GetGrade((DeviceGradingConfig)objectTranslator.GetObject(L, 1, typeof(DeviceGradingConfig)));
			objectTranslator.Push(L, grade);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsLowMemoryDevice_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = DeviceGradeHelper.IsLowMemoryDevice();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LowMemoryModeFlag(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, DeviceGradeHelper.LowMemoryModeFlag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LowMemoryModeFlag(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out DeviceGradeHelper.LowMemoryMode v);
			DeviceGradeHelper.LowMemoryModeFlag = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
