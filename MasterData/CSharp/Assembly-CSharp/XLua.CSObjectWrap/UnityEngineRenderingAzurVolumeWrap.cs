using System;
using UnityEngine.Rendering.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineRenderingAzurVolumeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Volume);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 18, 15);
		Utils.RegisterFunc(L, -3, "HasInstantiatedProfile", _m_HasInstantiatedProfile);
		Utils.RegisterFunc(L, -2, "isGlobal", _g_get_isGlobal);
		Utils.RegisterFunc(L, -2, "target", _g_get_target);
		Utils.RegisterFunc(L, -2, "Priority", _g_get_Priority);
		Utils.RegisterFunc(L, -2, "ProfileRef", _g_get_ProfileRef);
		Utils.RegisterFunc(L, -2, "IsEnabled", _g_get_IsEnabled);
		Utils.RegisterFunc(L, -2, "Layer", _g_get_Layer);
		Utils.RegisterFunc(L, -2, "Weight", _g_get_Weight);
		Utils.RegisterFunc(L, -2, "IsGlobal", _g_get_IsGlobal);
		Utils.RegisterFunc(L, -2, "BlendDistance", _g_get_BlendDistance);
		Utils.RegisterFunc(L, -2, "Profile", _g_get_Profile);
		Utils.RegisterFunc(L, -2, "profile", _g_get_profile);
		Utils.RegisterFunc(L, -2, "colliders", _g_get_colliders);
		Utils.RegisterFunc(L, -2, "renderPassEvent", _g_get_renderPassEvent);
		Utils.RegisterFunc(L, -2, "renderPassEventOffset", _g_get_renderPassEventOffset);
		Utils.RegisterFunc(L, -2, "priority", _g_get_priority);
		Utils.RegisterFunc(L, -2, "blendDistance", _g_get_blendDistance);
		Utils.RegisterFunc(L, -2, "weight", _g_get_weight);
		Utils.RegisterFunc(L, -2, "sharedProfile", _g_get_sharedProfile);
		Utils.RegisterFunc(L, -1, "isGlobal", _s_set_isGlobal);
		Utils.RegisterFunc(L, -1, "Priority", _s_set_Priority);
		Utils.RegisterFunc(L, -1, "IsEnabled", _s_set_IsEnabled);
		Utils.RegisterFunc(L, -1, "Layer", _s_set_Layer);
		Utils.RegisterFunc(L, -1, "Weight", _s_set_Weight);
		Utils.RegisterFunc(L, -1, "IsGlobal", _s_set_IsGlobal);
		Utils.RegisterFunc(L, -1, "BlendDistance", _s_set_BlendDistance);
		Utils.RegisterFunc(L, -1, "Profile", _s_set_Profile);
		Utils.RegisterFunc(L, -1, "profile", _s_set_profile);
		Utils.RegisterFunc(L, -1, "renderPassEvent", _s_set_renderPassEvent);
		Utils.RegisterFunc(L, -1, "renderPassEventOffset", _s_set_renderPassEventOffset);
		Utils.RegisterFunc(L, -1, "priority", _s_set_priority);
		Utils.RegisterFunc(L, -1, "blendDistance", _s_set_blendDistance);
		Utils.RegisterFunc(L, -1, "weight", _s_set_weight);
		Utils.RegisterFunc(L, -1, "sharedProfile", _s_set_sharedProfile);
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
				Volume o = new Volume();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Rendering.Azur.Volume constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasInstantiatedProfile(IntPtr L)
	{
		try
		{
			bool value = ((Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasInstantiatedProfile();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isGlobal(IntPtr L)
	{
		try
		{
			Volume volume = (Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, volume.isGlobal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_target(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Volume volume = (Volume)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, volume.target);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Priority(IntPtr L)
	{
		try
		{
			Volume volume = (Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, volume.Priority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ProfileRef(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Volume volume = (Volume)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, volume.ProfileRef);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsEnabled(IntPtr L)
	{
		try
		{
			Volume volume = (Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, volume.IsEnabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Layer(IntPtr L)
	{
		try
		{
			Volume volume = (Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, volume.Layer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Weight(IntPtr L)
	{
		try
		{
			Volume volume = (Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, volume.Weight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsGlobal(IntPtr L)
	{
		try
		{
			Volume volume = (Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, volume.IsGlobal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BlendDistance(IntPtr L)
	{
		try
		{
			Volume volume = (Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, volume.BlendDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Profile(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Volume volume = (Volume)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, volume.Profile);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_profile(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Volume volume = (Volume)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, volume.profile);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_colliders(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Volume volume = (Volume)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, volume.colliders);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_renderPassEvent(IntPtr L)
	{
		try
		{
			Volume volume = (Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, volume.renderPassEvent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_renderPassEventOffset(IntPtr L)
	{
		try
		{
			Volume volume = (Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, volume.renderPassEventOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_priority(IntPtr L)
	{
		try
		{
			Volume volume = (Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, volume.priority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blendDistance(IntPtr L)
	{
		try
		{
			Volume volume = (Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, volume.blendDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_weight(IntPtr L)
	{
		try
		{
			Volume volume = (Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, volume.weight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sharedProfile(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Volume volume = (Volume)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, volume.sharedProfile);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isGlobal(IntPtr L)
	{
		try
		{
			((Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isGlobal = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Priority(IntPtr L)
	{
		try
		{
			((Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Priority = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsEnabled(IntPtr L)
	{
		try
		{
			((Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsEnabled = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Layer(IntPtr L)
	{
		try
		{
			((Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Layer = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Weight(IntPtr L)
	{
		try
		{
			((Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Weight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsGlobal(IntPtr L)
	{
		try
		{
			((Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsGlobal = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_BlendDistance(IntPtr L)
	{
		try
		{
			((Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BlendDistance = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Profile(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Volume)objectTranslator.FastGetCSObj(L, 1)).Profile = (VolumeProfile)objectTranslator.GetObject(L, 2, typeof(VolumeProfile));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_profile(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Volume)objectTranslator.FastGetCSObj(L, 1)).profile = (VolumeProfile)objectTranslator.GetObject(L, 2, typeof(VolumeProfile));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_renderPassEvent(IntPtr L)
	{
		try
		{
			((Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).renderPassEvent = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_renderPassEventOffset(IntPtr L)
	{
		try
		{
			((Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).renderPassEventOffset = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_priority(IntPtr L)
	{
		try
		{
			((Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).priority = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blendDistance(IntPtr L)
	{
		try
		{
			((Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).blendDistance = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_weight(IntPtr L)
	{
		try
		{
			((Volume)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).weight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_sharedProfile(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Volume)objectTranslator.FastGetCSObj(L, 1)).sharedProfile = (VolumeProfile)objectTranslator.GetObject(L, 2, typeof(VolumeProfile));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
