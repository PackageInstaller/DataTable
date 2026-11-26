using System;
using Unity.Collections;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineProfilingProfilerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Profiler);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 24, 8, 5);
		Utils.RegisterFunc(L, -4, "SetAreaEnabled", _m_SetAreaEnabled_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAreaEnabled", _m_GetAreaEnabled_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddFramesFromFile", _m_AddFramesFromFile_xlua_st_);
		Utils.RegisterFunc(L, -4, "BeginThreadProfiling", _m_BeginThreadProfiling_xlua_st_);
		Utils.RegisterFunc(L, -4, "EndThreadProfiling", _m_EndThreadProfiling_xlua_st_);
		Utils.RegisterFunc(L, -4, "BeginSample", _m_BeginSample_xlua_st_);
		Utils.RegisterFunc(L, -4, "EndSample", _m_EndSample_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRuntimeMemorySizeLong", _m_GetRuntimeMemorySizeLong_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMonoHeapSizeLong", _m_GetMonoHeapSizeLong_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMonoUsedSizeLong", _m_GetMonoUsedSizeLong_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTempAllocatorRequestedSize", _m_SetTempAllocatorRequestedSize_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTempAllocatorSize", _m_GetTempAllocatorSize_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTotalAllocatedMemoryLong", _m_GetTotalAllocatedMemoryLong_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTotalUnusedReservedMemoryLong", _m_GetTotalUnusedReservedMemoryLong_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTotalReservedMemoryLong", _m_GetTotalReservedMemoryLong_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTotalFragmentationInfo", _m_GetTotalFragmentationInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllocatedMemoryForGraphicsDriver", _m_GetAllocatedMemoryForGraphicsDriver_xlua_st_);
		Utils.RegisterFunc(L, -4, "EmitFrameMetaData", _m_EmitFrameMetaData_xlua_st_);
		Utils.RegisterFunc(L, -4, "EmitSessionMetaData", _m_EmitSessionMetaData_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCategoryEnabled", _m_SetCategoryEnabled_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsCategoryEnabled", _m_IsCategoryEnabled_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCategoriesCount", _m_GetCategoriesCount_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllCategories", _m_GetAllCategories_xlua_st_);
		Utils.RegisterFunc(L, -2, "supported", _g_get_supported);
		Utils.RegisterFunc(L, -2, "logFile", _g_get_logFile);
		Utils.RegisterFunc(L, -2, "enableBinaryLog", _g_get_enableBinaryLog);
		Utils.RegisterFunc(L, -2, "maxUsedMemory", _g_get_maxUsedMemory);
		Utils.RegisterFunc(L, -2, "enabled", _g_get_enabled);
		Utils.RegisterFunc(L, -2, "enableAllocationCallstacks", _g_get_enableAllocationCallstacks);
		Utils.RegisterFunc(L, -2, "areaCount", _g_get_areaCount);
		Utils.RegisterFunc(L, -2, "usedHeapSizeLong", _g_get_usedHeapSizeLong);
		Utils.RegisterFunc(L, -1, "logFile", _s_set_logFile);
		Utils.RegisterFunc(L, -1, "enableBinaryLog", _s_set_enableBinaryLog);
		Utils.RegisterFunc(L, -1, "maxUsedMemory", _s_set_maxUsedMemory);
		Utils.RegisterFunc(L, -1, "enabled", _s_set_enabled);
		Utils.RegisterFunc(L, -1, "enableAllocationCallstacks", _s_set_enableAllocationCallstacks);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "UnityEngine.Profiling.Profiler does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAreaEnabled_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ProfilerArea _);
			LuaRef.lua_toboolean(L, 2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAreaEnabled_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ProfilerArea v);
			bool areaEnabled = Profiler.GetAreaEnabled(v);
			LuaRef.lua_pushboolean(L, areaEnabled);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddFramesFromFile_xlua_st_(IntPtr L)
	{
		try
		{
			Lua.lua_tostring(L, 1);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BeginThreadProfiling_xlua_st_(IntPtr L)
	{
		try
		{
			Lua.lua_tostring(L, 1);
			Lua.lua_tostring(L, 2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EndThreadProfiling_xlua_st_(IntPtr L)
	{
		try
		{
			Profiler.EndThreadProfiling();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BeginSample_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				Lua.lua_tostring(L, 1);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UnityEngine.Object>(L, 2))
			{
				Lua.lua_tostring(L, 1);
				_ = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Profiling.Profiler.BeginSample!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EndSample_xlua_st_(IntPtr L)
	{
		try
		{
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRuntimeMemorySizeLong_xlua_st_(IntPtr L)
	{
		try
		{
			long runtimeMemorySizeLong = Profiler.GetRuntimeMemorySizeLong((UnityEngine.Object)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(UnityEngine.Object)));
			LuaRef.lua_pushint64(L, runtimeMemorySizeLong);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMonoHeapSizeLong_xlua_st_(IntPtr L)
	{
		try
		{
			long monoHeapSizeLong = Profiler.GetMonoHeapSizeLong();
			LuaRef.lua_pushint64(L, monoHeapSizeLong);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMonoUsedSizeLong_xlua_st_(IntPtr L)
	{
		try
		{
			long monoUsedSizeLong = Profiler.GetMonoUsedSizeLong();
			LuaRef.lua_pushint64(L, monoUsedSizeLong);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTempAllocatorRequestedSize_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = Profiler.SetTempAllocatorRequestedSize(LuaRef.xlua_touint(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTempAllocatorSize_xlua_st_(IntPtr L)
	{
		try
		{
			uint tempAllocatorSize = Profiler.GetTempAllocatorSize();
			LuaRef.xlua_pushuint(L, tempAllocatorSize);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTotalAllocatedMemoryLong_xlua_st_(IntPtr L)
	{
		try
		{
			long totalAllocatedMemoryLong = Profiler.GetTotalAllocatedMemoryLong();
			LuaRef.lua_pushint64(L, totalAllocatedMemoryLong);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTotalUnusedReservedMemoryLong_xlua_st_(IntPtr L)
	{
		try
		{
			long totalUnusedReservedMemoryLong = Profiler.GetTotalUnusedReservedMemoryLong();
			LuaRef.lua_pushint64(L, totalUnusedReservedMemoryLong);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTotalReservedMemoryLong_xlua_st_(IntPtr L)
	{
		try
		{
			long totalReservedMemoryLong = Profiler.GetTotalReservedMemoryLong();
			LuaRef.lua_pushint64(L, totalReservedMemoryLong);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTotalFragmentationInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out NativeArray<int> v);
			long totalFragmentationInfo = Profiler.GetTotalFragmentationInfo(v);
			LuaRef.lua_pushint64(L, totalFragmentationInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllocatedMemoryForGraphicsDriver_xlua_st_(IntPtr L)
	{
		try
		{
			long allocatedMemoryForGraphicsDriver = Profiler.GetAllocatedMemoryForGraphicsDriver();
			LuaRef.lua_pushint64(L, allocatedMemoryForGraphicsDriver);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EmitFrameMetaData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out Guid _);
			LuaRef.xlua_tointeger(L, 2);
			_ = (Array)objectTranslator.GetObject(L, 3, typeof(Array));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EmitSessionMetaData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out Guid _);
			LuaRef.xlua_tointeger(L, 2);
			_ = (Array)objectTranslator.GetObject(L, 3, typeof(Array));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCategoryEnabled_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ProfilerCategory _);
			LuaRef.lua_toboolean(L, 2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsCategoryEnabled_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ProfilerCategory v);
			bool value = Profiler.IsCategoryEnabled(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCategoriesCount_xlua_st_(IntPtr L)
	{
		try
		{
			uint categoriesCount = Profiler.GetCategoriesCount();
			LuaRef.xlua_pushuint(L, categoriesCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllCategories_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<ProfilerCategory[]>(L, 1))
			{
				_ = (ProfilerCategory[])objectTranslator.GetObject(L, 1, typeof(ProfilerCategory[]));
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<NativeArray<ProfilerCategory>>(L, 1))
			{
				objectTranslator.Get(L, 1, out NativeArray<ProfilerCategory> _);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Profiling.Profiler.GetAllCategories!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_supported(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Profiler.supported);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_logFile(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, Profiler.logFile);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enableBinaryLog(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Profiler.enableBinaryLog);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxUsedMemory(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Profiler.maxUsedMemory);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enabled(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Profiler.enabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enableAllocationCallstacks(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Profiler.enableAllocationCallstacks);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_areaCount(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Profiler.areaCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_usedHeapSizeLong(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushint64(L, Profiler.usedHeapSizeLong);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_logFile(IntPtr L)
	{
		try
		{
			Profiler.logFile = Lua.lua_tostring(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enableBinaryLog(IntPtr L)
	{
		try
		{
			Profiler.enableBinaryLog = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_maxUsedMemory(IntPtr L)
	{
		try
		{
			Profiler.maxUsedMemory = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enabled(IntPtr L)
	{
		try
		{
			Profiler.enabled = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enableAllocationCallstacks(IntPtr L)
	{
		try
		{
			Profiler.enableAllocationCallstacks = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
