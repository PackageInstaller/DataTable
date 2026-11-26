using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersWorldSceneOcclusionManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(OcclusionManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 12, 0, 0);
		Utils.RegisterFunc(L, -4, "InitializeCamera", _m_InitializeCamera_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterOccluder", _m_RegisterOccluder_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnRegisterOccluder", _m_UnRegisterOccluder_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterOccludee", _m_RegisterOccludee_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnRegisterOccludee", _m_UnRegisterOccludee_xlua_st_);
		Utils.RegisterFunc(L, -4, "Refresh", _m_Refresh_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearOccluder", _m_ClearOccluder_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearOccludee", _m_ClearOccludee_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearOccluderAndOccludee", _m_ClearOccluderAndOccludee_xlua_st_);
		Utils.RegisterFunc(L, -4, "Destroy", _m_Destroy_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLODGroupLocalBounds", _m_GetLODGroupLocalBounds_xlua_st_);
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
				OcclusionManager o = new OcclusionManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.OcclusionManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitializeCamera_xlua_st_(IntPtr L)
	{
		try
		{
			OcclusionManager.InitializeCamera((GameObject)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(GameObject)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterOccluder_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<BoxOccluder>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				BoxOccluder boxOccluder = (BoxOccluder)objectTranslator.GetObject(L, 1, typeof(BoxOccluder));
				bool isStatic = LuaRef.lua_toboolean(L, 2);
				OcclusionManager.RegisterOccluder(boxOccluder, isStatic);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<BoxOccluder>>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				List<BoxOccluder> boxOccluders = (List<BoxOccluder>)objectTranslator.GetObject(L, 1, typeof(List<BoxOccluder>));
				bool isStatic2 = LuaRef.lua_toboolean(L, 2);
				OcclusionManager.RegisterOccluder(boxOccluders, isStatic2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.OcclusionManager.RegisterOccluder!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterOccluder_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<BoxOccluder>(L, 1))
			{
				OcclusionManager.UnRegisterOccluder((BoxOccluder)objectTranslator.GetObject(L, 1, typeof(BoxOccluder)));
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<List<BoxOccluder>>(L, 1))
			{
				OcclusionManager.UnRegisterOccluder((List<BoxOccluder>)objectTranslator.GetObject(L, 1, typeof(List<BoxOccluder>)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.OcclusionManager.UnRegisterOccluder!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterOccludee_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Renderer>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				Renderer renderer = (Renderer)objectTranslator.GetObject(L, 1, typeof(Renderer));
				bool isStatic = LuaRef.lua_toboolean(L, 2);
				OcclusionManager.RegisterOccludee(renderer, isStatic);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<Renderer>>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				List<Renderer> renderers = (List<Renderer>)objectTranslator.GetObject(L, 1, typeof(List<Renderer>));
				bool isStatic2 = LuaRef.lua_toboolean(L, 2);
				OcclusionManager.RegisterOccludee(renderers, isStatic2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<LODGroup>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				LODGroup lodGroup = (LODGroup)objectTranslator.GetObject(L, 1, typeof(LODGroup));
				bool isStatic3 = LuaRef.lua_toboolean(L, 2);
				OcclusionManager.RegisterOccludee(lodGroup, isStatic3);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<LODGroup>>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				List<LODGroup> lodGroups = (List<LODGroup>)objectTranslator.GetObject(L, 1, typeof(List<LODGroup>));
				bool isStatic4 = LuaRef.lua_toboolean(L, 2);
				OcclusionManager.RegisterOccludee(lodGroups, isStatic4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.OcclusionManager.RegisterOccludee!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterOccludee_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Renderer>(L, 1))
			{
				OcclusionManager.UnRegisterOccludee((Renderer)objectTranslator.GetObject(L, 1, typeof(Renderer)));
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<List<Renderer>>(L, 1))
			{
				OcclusionManager.UnRegisterOccludee((List<Renderer>)objectTranslator.GetObject(L, 1, typeof(List<Renderer>)));
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<LODGroup>(L, 1))
			{
				OcclusionManager.UnRegisterOccludee((LODGroup)objectTranslator.GetObject(L, 1, typeof(LODGroup)));
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<List<LODGroup>>(L, 1))
			{
				OcclusionManager.UnRegisterOccludee((List<LODGroup>)objectTranslator.GetObject(L, 1, typeof(List<LODGroup>)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.OcclusionManager.UnRegisterOccludee!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Refresh_xlua_st_(IntPtr L)
	{
		try
		{
			OcclusionManager.Refresh();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearOccluder_xlua_st_(IntPtr L)
	{
		try
		{
			OcclusionManager.ClearOccluder();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearOccludee_xlua_st_(IntPtr L)
	{
		try
		{
			OcclusionManager.ClearOccludee();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearOccluderAndOccludee_xlua_st_(IntPtr L)
	{
		try
		{
			OcclusionManager.ClearOccluderAndOccludee();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Destroy_xlua_st_(IntPtr L)
	{
		try
		{
			OcclusionManager.Destroy();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLODGroupLocalBounds_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Bounds lODGroupLocalBounds = OcclusionManager.GetLODGroupLocalBounds((LODGroup)objectTranslator.GetObject(L, 1, typeof(LODGroup)));
			objectTranslator.PushUnityEngineBounds(L, lODGroupLocalBounds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
