using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using XLua.LuaDLL;
using YooAsset;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurWorldHudWorldHudManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WorldHudManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 21, 10, 10);
		Utils.RegisterFunc(L, -3, "RegisterHud", _m_RegisterHud);
		Utils.RegisterFunc(L, -3, "UnregisterHud", _m_UnregisterHud);
		Utils.RegisterFunc(L, -3, "RefreshHUD", _m_RefreshHUD);
		Utils.RegisterFunc(L, -3, "SetTokenAndRefresh", _m_SetTokenAndRefresh);
		Utils.RegisterFunc(L, -3, "SetVisible", _m_SetVisible);
		Utils.RegisterFunc(L, -3, "IsVisible", _m_IsVisible);
		Utils.RegisterFunc(L, -3, "SetAllVisible", _m_SetAllVisible);
		Utils.RegisterFunc(L, -3, "GetHudConfig", _m_GetHudConfig);
		Utils.RegisterFunc(L, -3, "GetFovCompensation", _m_GetFovCompensation);
		Utils.RegisterFunc(L, -3, "RegisterHudVisibleChangedCallback", _m_RegisterHudVisibleChangedCallback);
		Utils.RegisterFunc(L, -3, "UnregisterHudVisibleChangedCallback", _m_UnregisterHudVisibleChangedCallback);
		Utils.RegisterFunc(L, -3, "AttachToHudComponent", _m_AttachToHudComponent);
		Utils.RegisterFunc(L, -3, "DetachFromHudComponent", _m_DetachFromHudComponent);
		Utils.RegisterFunc(L, -3, "GetSiblingIndex", _m_GetSiblingIndex);
		Utils.RegisterFunc(L, -3, "SetStaticHUDAlpha", _m_SetStaticHUDAlpha);
		Utils.RegisterFunc(L, -3, "GetDefaultRoot", _m_GetDefaultRoot);
		Utils.RegisterFunc(L, -3, "DoGc", _m_DoGc);
		Utils.RegisterFunc(L, -3, "GetMonsterHubCol", _m_GetMonsterHubCol);
		Utils.RegisterFunc(L, -3, "GetUsedHud", _m_GetUsedHud);
		Utils.RegisterFunc(L, -3, "ChangeUpdateInterval", _m_ChangeUpdateInterval);
		Utils.RegisterFunc(L, -3, "RegisterHudTemplate", _m_RegisterHudTemplate);
		Utils.RegisterFunc(L, -2, "zoomInDis", _g_get_zoomInDis);
		Utils.RegisterFunc(L, -2, "zoomOutDis", _g_get_zoomOutDis);
		Utils.RegisterFunc(L, -2, "zoomInScale", _g_get_zoomInScale);
		Utils.RegisterFunc(L, -2, "zoomOutScale", _g_get_zoomOutScale);
		Utils.RegisterFunc(L, -2, "platformScale", _g_get_platformScale);
		Utils.RegisterFunc(L, -2, "fovComposention", _g_get_fovComposention);
		Utils.RegisterFunc(L, -2, "zoomInFixedEffecient", _g_get_zoomInFixedEffecient);
		Utils.RegisterFunc(L, -2, "zoomOutFixedEffecient", _g_get_zoomOutFixedEffecient);
		Utils.RegisterFunc(L, -2, "_updateInterval", _g_get__updateInterval);
		Utils.RegisterFunc(L, -2, "_isUpdate", _g_get__isUpdate);
		Utils.RegisterFunc(L, -1, "zoomInDis", _s_set_zoomInDis);
		Utils.RegisterFunc(L, -1, "zoomOutDis", _s_set_zoomOutDis);
		Utils.RegisterFunc(L, -1, "zoomInScale", _s_set_zoomInScale);
		Utils.RegisterFunc(L, -1, "zoomOutScale", _s_set_zoomOutScale);
		Utils.RegisterFunc(L, -1, "platformScale", _s_set_platformScale);
		Utils.RegisterFunc(L, -1, "fovComposention", _s_set_fovComposention);
		Utils.RegisterFunc(L, -1, "zoomInFixedEffecient", _s_set_zoomInFixedEffecient);
		Utils.RegisterFunc(L, -1, "zoomOutFixedEffecient", _s_set_zoomOutFixedEffecient);
		Utils.RegisterFunc(L, -1, "_updateInterval", _s_set__updateInterval);
		Utils.RegisterFunc(L, -1, "_isUpdate", _s_set__isUpdate);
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
				WorldHudManager o = new WorldHudManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHud.WorldHudManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterHud(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldHudManager worldHudManager = (WorldHudManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<WorldHudDefine.EWorldHudType>(L, 2) && objectTranslator.Assignable<AttachInfo>(L, 3) && objectTranslator.Assignable<WorldHudDefine.IUserTokenData>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<LoadPriority>(L, 6))
			{
				objectTranslator.Get(L, 2, out WorldHudDefine.EWorldHudType v);
				objectTranslator.Get(L, 3, out AttachInfo v2);
				WorldHudDefine.IUserTokenData userToken = (WorldHudDefine.IUserTokenData)objectTranslator.GetObject(L, 4, typeof(WorldHudDefine.IUserTokenData));
				int configId = LuaRef.xlua_tointeger(L, 5);
				objectTranslator.Get(L, 6, out LoadPriority v3);
				int value = worldHudManager.RegisterHud(v, v2, userToken, configId, v3);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<WorldHudDefine.EWorldHudType>(L, 2) && objectTranslator.Assignable<AttachInfo>(L, 3) && objectTranslator.Assignable<WorldHudDefine.IUserTokenData>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out WorldHudDefine.EWorldHudType v4);
				objectTranslator.Get(L, 3, out AttachInfo v5);
				WorldHudDefine.IUserTokenData userToken2 = (WorldHudDefine.IUserTokenData)objectTranslator.GetObject(L, 4, typeof(WorldHudDefine.IUserTokenData));
				int configId2 = LuaRef.xlua_tointeger(L, 5);
				int value2 = worldHudManager.RegisterHud(v4, v5, userToken2, configId2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<WorldHudDefine.EWorldHudType>(L, 2) && objectTranslator.Assignable<AttachInfo>(L, 3) && objectTranslator.Assignable<WorldHudDefine.IUserTokenData>(L, 4))
			{
				objectTranslator.Get(L, 2, out WorldHudDefine.EWorldHudType v6);
				objectTranslator.Get(L, 3, out AttachInfo v7);
				WorldHudDefine.IUserTokenData userToken3 = (WorldHudDefine.IUserTokenData)objectTranslator.GetObject(L, 4, typeof(WorldHudDefine.IUserTokenData));
				int value3 = worldHudManager.RegisterHud(v6, v7, userToken3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<WorldHudDefine.EWorldHudType>(L, 2) && objectTranslator.Assignable<AttachInfo>(L, 3))
			{
				objectTranslator.Get(L, 2, out WorldHudDefine.EWorldHudType v8);
				objectTranslator.Get(L, 3, out AttachInfo v9);
				int value4 = worldHudManager.RegisterHud(v8, v9);
				LuaRef.xlua_pushinteger(L, value4);
				return 1;
			}
			if (num == 8 && objectTranslator.Assignable<WorldHudDefine.EWorldHudType>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<WorldHudDefine.IUserTokenData>(L, 5) && objectTranslator.Assignable<Transform>(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 8))
			{
				objectTranslator.Get(L, 2, out WorldHudDefine.EWorldHudType v10);
				objectTranslator.Get(L, 3, out Vector3 val);
				objectTranslator.Get(L, 4, out Quaternion val2);
				WorldHudDefine.IUserTokenData userToken4 = (WorldHudDefine.IUserTokenData)objectTranslator.GetObject(L, 5, typeof(WorldHudDefine.IUserTokenData));
				Transform attachedTarget = (Transform)objectTranslator.GetObject(L, 6, typeof(Transform));
				int configId3 = LuaRef.xlua_tointeger(L, 7);
				bool lookAtCamera = LuaRef.lua_toboolean(L, 8);
				int value5 = worldHudManager.RegisterHud(v10, val, val2, userToken4, attachedTarget, configId3, lookAtCamera);
				LuaRef.xlua_pushinteger(L, value5);
				return 1;
			}
			if (num == 7 && objectTranslator.Assignable<WorldHudDefine.EWorldHudType>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<WorldHudDefine.IUserTokenData>(L, 5) && objectTranslator.Assignable<Transform>(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				objectTranslator.Get(L, 2, out WorldHudDefine.EWorldHudType v11);
				objectTranslator.Get(L, 3, out Vector3 val3);
				objectTranslator.Get(L, 4, out Quaternion val4);
				WorldHudDefine.IUserTokenData userToken5 = (WorldHudDefine.IUserTokenData)objectTranslator.GetObject(L, 5, typeof(WorldHudDefine.IUserTokenData));
				Transform attachedTarget2 = (Transform)objectTranslator.GetObject(L, 6, typeof(Transform));
				int configId4 = LuaRef.xlua_tointeger(L, 7);
				int value6 = worldHudManager.RegisterHud(v11, val3, val4, userToken5, attachedTarget2, configId4);
				LuaRef.xlua_pushinteger(L, value6);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<WorldHudDefine.EWorldHudType>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<WorldHudDefine.IUserTokenData>(L, 5) && objectTranslator.Assignable<Transform>(L, 6))
			{
				objectTranslator.Get(L, 2, out WorldHudDefine.EWorldHudType v12);
				objectTranslator.Get(L, 3, out Vector3 val5);
				objectTranslator.Get(L, 4, out Quaternion val6);
				WorldHudDefine.IUserTokenData userToken6 = (WorldHudDefine.IUserTokenData)objectTranslator.GetObject(L, 5, typeof(WorldHudDefine.IUserTokenData));
				Transform attachedTarget3 = (Transform)objectTranslator.GetObject(L, 6, typeof(Transform));
				int value7 = worldHudManager.RegisterHud(v12, val5, val6, userToken6, attachedTarget3);
				LuaRef.xlua_pushinteger(L, value7);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<WorldHudDefine.EWorldHudType>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<WorldHudDefine.IUserTokenData>(L, 5))
			{
				objectTranslator.Get(L, 2, out WorldHudDefine.EWorldHudType v13);
				objectTranslator.Get(L, 3, out Vector3 val7);
				objectTranslator.Get(L, 4, out Quaternion val8);
				WorldHudDefine.IUserTokenData userToken7 = (WorldHudDefine.IUserTokenData)objectTranslator.GetObject(L, 5, typeof(WorldHudDefine.IUserTokenData));
				int value8 = worldHudManager.RegisterHud(v13, val7, val8, userToken7);
				LuaRef.xlua_pushinteger(L, value8);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<WorldHudDefine.EWorldHudType>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4))
			{
				objectTranslator.Get(L, 2, out WorldHudDefine.EWorldHudType v14);
				objectTranslator.Get(L, 3, out Vector3 val9);
				objectTranslator.Get(L, 4, out Quaternion val10);
				int value9 = worldHudManager.RegisterHud(v14, val9, val10);
				LuaRef.xlua_pushinteger(L, value9);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHud.WorldHudManager.RegisterHud!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterHud(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int uuid = LuaRef.xlua_tointeger(L, 2);
				bool usePool = LuaRef.lua_toboolean(L, 3);
				bool value = worldHudManager.UnregisterHud(uuid, usePool);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int uuid2 = LuaRef.xlua_tointeger(L, 2);
				bool value2 = worldHudManager.UnregisterHud(uuid2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHud.WorldHudManager.UnregisterHud!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshHUD(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int uuid = LuaRef.xlua_tointeger(L, 2);
			worldHudManager.RefreshHUD(uuid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTokenAndRefresh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldHudManager worldHudManager = (WorldHudManager)objectTranslator.FastGetCSObj(L, 1);
			int uuid = LuaRef.xlua_tointeger(L, 2);
			WorldHudDefine.IUserTokenData userToken = (WorldHudDefine.IUserTokenData)objectTranslator.GetObject(L, 3, typeof(WorldHudDefine.IUserTokenData));
			worldHudManager.SetTokenAndRefresh(uuid, userToken);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVisible(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldHudManager worldHudManager = (WorldHudManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<WorldHudDefine.EHudHideReason>(L, 4))
			{
				int uuid = LuaRef.xlua_tointeger(L, 2);
				bool isShow = LuaRef.lua_toboolean(L, 3);
				objectTranslator.Get(L, 4, out WorldHudDefine.EHudHideReason v);
				worldHudManager.SetVisible(uuid, isShow, v);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int uuid2 = LuaRef.xlua_tointeger(L, 2);
				bool isShow2 = LuaRef.lua_toboolean(L, 3);
				worldHudManager.SetVisible(uuid2, isShow2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHud.WorldHudManager.SetVisible!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsVisible(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int uuid = LuaRef.xlua_tointeger(L, 2);
				bool exceptAoi = LuaRef.lua_toboolean(L, 3);
				bool value = worldHudManager.IsVisible(uuid, exceptAoi);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int uuid2 = LuaRef.xlua_tointeger(L, 2);
				bool value2 = worldHudManager.IsVisible(uuid2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHud.WorldHudManager.IsVisible!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAllVisible(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				bool visible = LuaRef.lua_toboolean(L, 2);
				string key = Lua.lua_tostring(L, 3);
				worldHudManager.SetAllVisible(visible, key);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool visible2 = LuaRef.lua_toboolean(L, 2);
				worldHudManager.SetAllVisible(visible2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHud.WorldHudManager.SetAllVisible!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHudConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldHudManager worldHudManager = (WorldHudManager)objectTranslator.FastGetCSObj(L, 1);
			int uuid = LuaRef.xlua_tointeger(L, 2);
			TDWorldHud hudConfig = worldHudManager.GetHudConfig(uuid);
			objectTranslator.Push(L, hudConfig);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFovCompensation(IntPtr L)
	{
		try
		{
			float fovCompensation = ((WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetFovCompensation();
			LuaRef.lua_pushnumber(L, fovCompensation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterHudVisibleChangedCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldHudManager worldHudManager = (WorldHudManager)objectTranslator.FastGetCSObj(L, 1);
			int uuid = LuaRef.xlua_tointeger(L, 2);
			Action<bool, int> callback = objectTranslator.GetDelegate<Action<bool, int>>(L, 3);
			worldHudManager.RegisterHudVisibleChangedCallback(uuid, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterHudVisibleChangedCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldHudManager worldHudManager = (WorldHudManager)objectTranslator.FastGetCSObj(L, 1);
			int uuid = LuaRef.xlua_tointeger(L, 2);
			Action<bool, int> callback = objectTranslator.GetDelegate<Action<bool, int>>(L, 3);
			worldHudManager.UnregisterHudVisibleChangedCallback(uuid, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AttachToHudComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldHudManager worldHudManager = (WorldHudManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<HudComponent>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int uuid = LuaRef.xlua_tointeger(L, 2);
				HudComponent root = (HudComponent)objectTranslator.GetObject(L, 3, typeof(HudComponent));
				int index = LuaRef.xlua_tointeger(L, 4);
				worldHudManager.AttachToHudComponent(uuid, root, index);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<HudComponent>(L, 3))
			{
				int uuid2 = LuaRef.xlua_tointeger(L, 2);
				HudComponent root2 = (HudComponent)objectTranslator.GetObject(L, 3, typeof(HudComponent));
				worldHudManager.AttachToHudComponent(uuid2, root2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHud.WorldHudManager.AttachToHudComponent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DetachFromHudComponent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldHudManager worldHudManager = (WorldHudManager)objectTranslator.FastGetCSObj(L, 1);
			int uuid = LuaRef.xlua_tointeger(L, 2);
			HudComponent root = (HudComponent)objectTranslator.GetObject(L, 3, typeof(HudComponent));
			worldHudManager.DetachFromHudComponent(uuid, root);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSiblingIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldHudManager worldHudManager = (WorldHudManager)objectTranslator.FastGetCSObj(L, 1);
			int uuid = LuaRef.xlua_tointeger(L, 2);
			HudComponent root = (HudComponent)objectTranslator.GetObject(L, 3, typeof(HudComponent));
			int siblingIndex = worldHudManager.GetSiblingIndex(uuid, root);
			LuaRef.xlua_pushinteger(L, siblingIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStaticHUDAlpha(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int uuid = LuaRef.xlua_tointeger(L, 2);
			float alphaValue = (float)LuaRef.lua_tonumber(L, 3);
			worldHudManager.SetStaticHUDAlpha(uuid, alphaValue);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDefaultRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameObject defaultRoot = ((WorldHudManager)objectTranslator.FastGetCSObj(L, 1)).GetDefaultRoot();
			objectTranslator.Push(L, defaultRoot);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoGc(IntPtr L)
	{
		try
		{
			((WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DoGc();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMonsterHubCol(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int monsterLv = LuaRef.xlua_tointeger(L, 2);
			bool monsterHubCol = worldHudManager.GetMonsterHubCol(monsterLv, out var nameCol, out var lvCol, out var isRedLv);
			LuaRef.lua_pushboolean(L, monsterHubCol);
			Lua.lua_pushstring(L, nameCol);
			Lua.lua_pushstring(L, lvCol);
			LuaRef.lua_pushboolean(L, isRedLv);
			return 4;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUsedHud(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldHudManager worldHudManager = (WorldHudManager)objectTranslator.FastGetCSObj(L, 1);
			List<HudEntityBase> list = (List<HudEntityBase>)objectTranslator.GetObject(L, 2, typeof(List<HudEntityBase>));
			worldHudManager.GetUsedHud(list);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeUpdateInterval(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int updateInterval = LuaRef.xlua_tointeger(L, 2);
			worldHudManager.ChangeUpdateInterval(updateInterval);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterHudTemplate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldHudManager worldHudManager = (WorldHudManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<AttachInfo>(L, 3) && objectTranslator.Assignable<WorldHudDefine.IUserTokenData>(L, 4) && objectTranslator.Assignable<LoadPriority>(L, 5))
			{
				int configId = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out AttachInfo v);
				WorldHudDefine.IUserTokenData token = (WorldHudDefine.IUserTokenData)objectTranslator.GetObject(L, 4, typeof(WorldHudDefine.IUserTokenData));
				objectTranslator.Get(L, 5, out LoadPriority v2);
				int value = worldHudManager.RegisterHudTemplate(configId, v, token, v2);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<AttachInfo>(L, 3) && objectTranslator.Assignable<WorldHudDefine.IUserTokenData>(L, 4))
			{
				int configId2 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out AttachInfo v3);
				WorldHudDefine.IUserTokenData token2 = (WorldHudDefine.IUserTokenData)objectTranslator.GetObject(L, 4, typeof(WorldHudDefine.IUserTokenData));
				int value2 = worldHudManager.RegisterHudTemplate(configId2, v3, token2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<AttachInfo>(L, 3))
			{
				int configId3 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out AttachInfo v4);
				int value3 = worldHudManager.RegisterHudTemplate(configId3, v4);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldHud.WorldHudManager.RegisterHudTemplate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_zoomInDis(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, worldHudManager.zoomInDis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_zoomOutDis(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, worldHudManager.zoomOutDis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_zoomInScale(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, worldHudManager.zoomInScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_zoomOutScale(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, worldHudManager.zoomOutScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_platformScale(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, worldHudManager.platformScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fovComposention(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, worldHudManager.fovComposention);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_zoomInFixedEffecient(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, worldHudManager.zoomInFixedEffecient);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_zoomOutFixedEffecient(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, worldHudManager.zoomOutFixedEffecient);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get__updateInterval(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, worldHudManager._updateInterval);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get__isUpdate(IntPtr L)
	{
		try
		{
			WorldHudManager worldHudManager = (WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, worldHudManager._isUpdate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_zoomInDis(IntPtr L)
	{
		try
		{
			((WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).zoomInDis = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_zoomOutDis(IntPtr L)
	{
		try
		{
			((WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).zoomOutDis = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_zoomInScale(IntPtr L)
	{
		try
		{
			((WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).zoomInScale = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_zoomOutScale(IntPtr L)
	{
		try
		{
			((WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).zoomOutScale = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_platformScale(IntPtr L)
	{
		try
		{
			((WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).platformScale = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fovComposention(IntPtr L)
	{
		try
		{
			((WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fovComposention = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_zoomInFixedEffecient(IntPtr L)
	{
		try
		{
			((WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).zoomInFixedEffecient = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_zoomOutFixedEffecient(IntPtr L)
	{
		try
		{
			((WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).zoomOutFixedEffecient = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set__updateInterval(IntPtr L)
	{
		try
		{
			((WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1))._updateInterval = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set__isUpdate(IntPtr L)
	{
		try
		{
			((WorldHudManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1))._isUpdate = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
