using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIUIRestoreLuaWrapperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIRestoreLuaWrapper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 7, 0, 0);
		Utils.RegisterFunc(L, -4, "TagUIRestoreData", _m_TagUIRestoreData_xlua_st_);
		Utils.RegisterFunc(L, -4, "HasRestoreUI", _m_HasRestoreUI_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddTagCount", _m_AddTagCount_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsRestoring", _m_IsRestoring_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearOriginByWordId", _m_ClearOriginByWordId_xlua_st_);
		Utils.RegisterFunc(L, -4, "TagUIRestoreDataByWorldId", _m_TagUIRestoreDataByWorldId_xlua_st_);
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
				UIRestoreLuaWrapper o = new UIRestoreLuaWrapper();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIRestoreLuaWrapper constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TagUIRestoreData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				UIRestoreLuaWrapper.TagUIRestoreData(Lua.lua_tostring(L, 1));
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string uiName = Lua.lua_tostring(L, 1);
				int worldId = LuaRef.xlua_tointeger(L, 2);
				UIRestoreLuaWrapper.TagUIRestoreData(uiName, worldId);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<UIOptions>(L, 2))
			{
				string uiName2 = Lua.lua_tostring(L, 1);
				UIOptions uiData = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
				UIRestoreLuaWrapper.TagUIRestoreData(uiName2, uiData);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.UIRestoreLuaWrapper.TagUIRestoreData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasRestoreUI_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = UIRestoreLuaWrapper.HasRestoreUI();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddTagCount_xlua_st_(IntPtr L)
	{
		try
		{
			UIRestoreLuaWrapper.AddTagCount();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsRestoring_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = UIRestoreLuaWrapper.IsRestoring();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearOriginByWordId_xlua_st_(IntPtr L)
	{
		try
		{
			UIRestoreLuaWrapper.ClearOriginByWordId(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TagUIRestoreDataByWorldId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string uiName = Lua.lua_tostring(L, 1);
			int worldId = LuaRef.xlua_tointeger(L, 2);
			UIOptions uiOptions = (UIOptions)objectTranslator.GetObject(L, 3, typeof(UIOptions));
			UIRestoreLuaWrapper.TagUIRestoreDataByWorldId(uiName, worldId, uiOptions);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
