using System;
using Lens.Gameplay.Managers;
using MJUnionSDK;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersShareManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Lens.Gameplay.Managers.ShareManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "Share", _m_Share_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShareActivity", _m_ShareActivity_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShareGacha", _m_ShareGacha_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.Managers.ShareManager does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Share_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int shareChannelId = LuaRef.xlua_tointeger(L, 1);
			objectTranslator.Get(L, 2, out MJSDKManager.ShareEnum v);
			string shareTitle = Lua.lua_tostring(L, 3);
			string shareDesc = Lua.lua_tostring(L, 4);
			string resourcePath = Lua.lua_tostring(L, 5);
			int isPlayerInfo = LuaRef.xlua_tointeger(L, 6);
			Lens.Gameplay.Managers.ShareManager.Share(shareChannelId, v, shareTitle, shareDesc, resourcePath, isPlayerInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShareActivity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int activityId = LuaRef.xlua_tointeger(L, 1);
			int shareChannelId = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out MJSDKManager.ShareEnum v);
			string shareTitle = Lua.lua_tostring(L, 4);
			string shareDesc = Lua.lua_tostring(L, 5);
			string resourcePath = Lua.lua_tostring(L, 6);
			int isPlayerInfo = LuaRef.xlua_tointeger(L, 7);
			Lens.Gameplay.Managers.ShareManager.ShareActivity(activityId, shareChannelId, v, shareTitle, shareDesc, resourcePath, isPlayerInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShareGacha_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int gacha_id = LuaRef.xlua_tointeger(L, 1);
			int shareChannelId = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out MJSDKManager.ShareEnum v);
			string shareTitle = Lua.lua_tostring(L, 4);
			string shareDesc = Lua.lua_tostring(L, 5);
			string resourcePath = Lua.lua_tostring(L, 6);
			int isPlayerInfo = LuaRef.xlua_tointeger(L, 7);
			Lens.Gameplay.Managers.ShareManager.ShareGacha(gacha_id, shareChannelId, v, shareTitle, shareDesc, resourcePath, isPlayerInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
