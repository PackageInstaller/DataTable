using System;
using Azur.Gameplay.Flows;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayFlowsLoadingAdapterWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LoadingAdapter);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 6, 0, 0);
		Utils.RegisterFunc(L, -4, "SetLuaMediator", _m_SetLuaMediator_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLoadingUIVisible", _m_SetLoadingUIVisible_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddLoadingProgressEvent", _m_AddLoadingProgressEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveLoadingProgressEvent", _m_RemoveLoadingProgressEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "SyncLoadingProgress", _m_SyncLoadingProgress_xlua_st_);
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
				LoadingAdapter o = new LoadingAdapter();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Flows.LoadingAdapter constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLuaMediator_xlua_st_(IntPtr L)
	{
		try
		{
			LoadingAdapter.SetLuaMediator((LuaTable)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LuaTable)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLoadingUIVisible_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				bool visible = LuaRef.lua_toboolean(L, 1);
				int type = LuaRef.xlua_tointeger(L, 2);
				LoadingAdapter.SetLoadingUIVisible(visible, type);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				LoadingAdapter.SetLoadingUIVisible(LuaRef.lua_toboolean(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Flows.LoadingAdapter.SetLoadingUIVisible!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddLoadingProgressEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string name = Lua.lua_tostring(L, 1);
			Action<float> action = objectTranslator.GetDelegate<Action<float>>(L, 2);
			LoadingAdapter.AddLoadingProgressEvent(name, action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveLoadingProgressEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string name = Lua.lua_tostring(L, 1);
			Action<float> action = objectTranslator.GetDelegate<Action<float>>(L, 2);
			LoadingAdapter.RemoveLoadingProgressEvent(name, action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncLoadingProgress_xlua_st_(IntPtr L)
	{
		try
		{
			LoadingAdapter.SyncLoadingProgress((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
