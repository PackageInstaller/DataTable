using System;
using Lens.Gameplay.Managers.WorldScene.Plant;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersWorldScenePlantPlantStreamingWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlantStreaming);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 9, 1, 0);
		Utils.RegisterFunc(L, -3, "RegisterCullingBounds", _m_RegisterCullingBounds);
		Utils.RegisterFunc(L, -3, "UnRegisterCullingBounds", _m_UnRegisterCullingBounds);
		Utils.RegisterFunc(L, -3, "IsPositionInCullingBounds", _m_IsPositionInCullingBounds);
		Utils.RegisterFunc(L, -3, "RegisterAdditionalCell", _m_RegisterAdditionalCell);
		Utils.RegisterFunc(L, -3, "UnRegisterAdditionalCell", _m_UnRegisterAdditionalCell);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "SetLayer", _m_SetLayer);
		Utils.RegisterFunc(L, -3, "ResetLayer", _m_ResetLayer);
		Utils.RegisterFunc(L, -2, "Manager", _g_get_Manager);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 1, 1);
		Utils.RegisterFunc(L, -4, "ShowAdditionalGrass", _m_ShowAdditionalGrass_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetUseSmooth", _m_SetUseSmooth_xlua_st_);
		Utils.RegisterFunc(L, -2, "drawAdditionalGrass", _g_get_drawAdditionalGrass);
		Utils.RegisterFunc(L, -1, "drawAdditionalGrass", _s_set_drawAdditionalGrass);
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
				PlantStreaming o = new PlantStreaming();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.Plant.PlantStreaming constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowAdditionalGrass_xlua_st_(IntPtr L)
	{
		try
		{
			PlantStreaming.ShowAdditionalGrass();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUseSmooth_xlua_st_(IntPtr L)
	{
		try
		{
			PlantStreaming.SetUseSmooth(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterCullingBounds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlantStreaming plantStreaming = (PlantStreaming)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Bounds val);
			int value = plantStreaming.RegisterCullingBounds(val);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterCullingBounds(IntPtr L)
	{
		try
		{
			PlantStreaming plantStreaming = (PlantStreaming)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			plantStreaming.UnRegisterCullingBounds(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPositionInCullingBounds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlantStreaming plantStreaming = (PlantStreaming)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			bool value = plantStreaming.IsPositionInCullingBounds(val);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterAdditionalCell(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlantStreaming plantStreaming = (PlantStreaming)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			PlantPrefabData prefabData = (PlantPrefabData)objectTranslator.GetObject(L, 3, typeof(PlantPrefabData));
			plantStreaming.RegisterAdditionalCell(id, prefabData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterAdditionalCell(IntPtr L)
	{
		try
		{
			PlantStreaming plantStreaming = (PlantStreaming)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int uniqueId = LuaRef.xlua_tointeger(L, 2);
			plantStreaming.UnRegisterAdditionalCell(uniqueId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			PlantStreaming plantStreaming = (PlantStreaming)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string sceneName = Lua.lua_tostring(L, 2);
			string platformName = Lua.lua_tostring(L, 3);
			plantStreaming.Initialize(sceneName, platformName);
			return 0;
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
			((PlantStreaming)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLayer(IntPtr L)
	{
		try
		{
			PlantStreaming plantStreaming = (PlantStreaming)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layer = LuaRef.xlua_tointeger(L, 2);
			plantStreaming.SetLayer(layer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetLayer(IntPtr L)
	{
		try
		{
			((PlantStreaming)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetLayer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Manager(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlantStreaming plantStreaming = (PlantStreaming)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, plantStreaming.Manager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_drawAdditionalGrass(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, PlantStreaming.drawAdditionalGrass);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_drawAdditionalGrass(IntPtr L)
	{
		try
		{
			PlantStreaming.drawAdditionalGrass = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
