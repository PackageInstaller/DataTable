using System;
using System.Collections.Generic;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class EffectCommonHelper2Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(EffectCommonHelper2);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 11, 11);
		Utils.RegisterFunc(L, -2, "characterRoot", _g_get_characterRoot);
		Utils.RegisterFunc(L, -2, "material", _g_get_material);
		Utils.RegisterFunc(L, -2, "materials", _g_get_materials);
		Utils.RegisterFunc(L, -2, "onlySkinedMeshRenderer", _g_get_onlySkinedMeshRenderer);
		Utils.RegisterFunc(L, -2, "excludeCharacterMesh", _g_get_excludeCharacterMesh);
		Utils.RegisterFunc(L, -2, "color", _g_get_color);
		Utils.RegisterFunc(L, -2, "depthOffset", _g_get_depthOffset);
		Utils.RegisterFunc(L, -2, "fresnelPower", _g_get_fresnelPower);
		Utils.RegisterFunc(L, -2, "fresnelScale", _g_get_fresnelScale);
		Utils.RegisterFunc(L, -2, "fresnelColor", _g_get_fresnelColor);
		Utils.RegisterFunc(L, -2, "fresnelMode", _g_get_fresnelMode);
		Utils.RegisterFunc(L, -1, "characterRoot", _s_set_characterRoot);
		Utils.RegisterFunc(L, -1, "material", _s_set_material);
		Utils.RegisterFunc(L, -1, "materials", _s_set_materials);
		Utils.RegisterFunc(L, -1, "onlySkinedMeshRenderer", _s_set_onlySkinedMeshRenderer);
		Utils.RegisterFunc(L, -1, "excludeCharacterMesh", _s_set_excludeCharacterMesh);
		Utils.RegisterFunc(L, -1, "color", _s_set_color);
		Utils.RegisterFunc(L, -1, "depthOffset", _s_set_depthOffset);
		Utils.RegisterFunc(L, -1, "fresnelPower", _s_set_fresnelPower);
		Utils.RegisterFunc(L, -1, "fresnelScale", _s_set_fresnelScale);
		Utils.RegisterFunc(L, -1, "fresnelColor", _s_set_fresnelColor);
		Utils.RegisterFunc(L, -1, "fresnelMode", _s_set_fresnelMode);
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
				EffectCommonHelper2 o = new EffectCommonHelper2();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to EffectCommonHelper2 constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_characterRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectCommonHelper2 effectCommonHelper = (EffectCommonHelper2)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectCommonHelper.characterRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_material(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectCommonHelper2 effectCommonHelper = (EffectCommonHelper2)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectCommonHelper.material);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_materials(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectCommonHelper2 effectCommonHelper = (EffectCommonHelper2)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, effectCommonHelper.materials);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onlySkinedMeshRenderer(IntPtr L)
	{
		try
		{
			EffectCommonHelper2 effectCommonHelper = (EffectCommonHelper2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, effectCommonHelper.onlySkinedMeshRenderer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_excludeCharacterMesh(IntPtr L)
	{
		try
		{
			EffectCommonHelper2 effectCommonHelper = (EffectCommonHelper2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, effectCommonHelper.excludeCharacterMesh);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_color(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectCommonHelper2 effectCommonHelper = (EffectCommonHelper2)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, effectCommonHelper.color);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_depthOffset(IntPtr L)
	{
		try
		{
			EffectCommonHelper2 effectCommonHelper = (EffectCommonHelper2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, effectCommonHelper.depthOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fresnelPower(IntPtr L)
	{
		try
		{
			EffectCommonHelper2 effectCommonHelper = (EffectCommonHelper2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, effectCommonHelper.fresnelPower);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fresnelScale(IntPtr L)
	{
		try
		{
			EffectCommonHelper2 effectCommonHelper = (EffectCommonHelper2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, effectCommonHelper.fresnelScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fresnelColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectCommonHelper2 effectCommonHelper = (EffectCommonHelper2)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, effectCommonHelper.fresnelColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fresnelMode(IntPtr L)
	{
		try
		{
			EffectCommonHelper2 effectCommonHelper = (EffectCommonHelper2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, effectCommonHelper.fresnelMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_characterRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((EffectCommonHelper2)objectTranslator.FastGetCSObj(L, 1)).characterRoot = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_material(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((EffectCommonHelper2)objectTranslator.FastGetCSObj(L, 1)).material = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_materials(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((EffectCommonHelper2)objectTranslator.FastGetCSObj(L, 1)).materials = (List<Material>)objectTranslator.GetObject(L, 2, typeof(List<Material>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onlySkinedMeshRenderer(IntPtr L)
	{
		try
		{
			((EffectCommonHelper2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).onlySkinedMeshRenderer = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_excludeCharacterMesh(IntPtr L)
	{
		try
		{
			((EffectCommonHelper2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).excludeCharacterMesh = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_color(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectCommonHelper2 effectCommonHelper = (EffectCommonHelper2)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			effectCommonHelper.color = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_depthOffset(IntPtr L)
	{
		try
		{
			((EffectCommonHelper2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).depthOffset = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fresnelPower(IntPtr L)
	{
		try
		{
			((EffectCommonHelper2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fresnelPower = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fresnelScale(IntPtr L)
	{
		try
		{
			((EffectCommonHelper2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fresnelScale = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fresnelColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EffectCommonHelper2 effectCommonHelper = (EffectCommonHelper2)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			effectCommonHelper.fresnelColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fresnelMode(IntPtr L)
	{
		try
		{
			((EffectCommonHelper2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fresnelMode = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
