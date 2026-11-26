using System;
using Lens.Framework.Manager;
using XLua.LuaDLL;
using YooAsset;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagerTextureManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TextureManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 6, 0, 0);
		Utils.RegisterFunc(L, -4, "LoadAsync", _m_LoadAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "Load", _m_Load_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAssetCheckPath", _m_GetAssetCheckPath_xlua_st_);
		Utils.RegisterFunc(L, -4, "Release", _m_Release_xlua_st_);
		Utils.RegisterFunc(L, -4, "ParseAtlasInfo", _m_ParseAtlasInfo_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Framework.Manager.TextureManager does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ETextureReadType>(L, 2) && objectTranslator.Assignable<LoadPriority>(L, 3))
			{
				string spritePath = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out ETextureReadType v);
				objectTranslator.Get(L, 3, out LoadPriority v2);
				TextureHandleWrapper o = TextureManager.LoadAsync(spritePath, v, v2);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ETextureReadType>(L, 2))
			{
				string spritePath2 = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out ETextureReadType v3);
				TextureHandleWrapper o2 = TextureManager.LoadAsync(spritePath2, v3);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				TextureHandleWrapper o3 = TextureManager.LoadAsync(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Manager.TextureManager.LoadAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Load_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ETextureReadType>(L, 2))
			{
				string spritePath = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out ETextureReadType v);
				TextureHandleWrapper o = TextureManager.Load(spritePath, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				TextureHandleWrapper o2 = TextureManager.Load(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Manager.TextureManager.Load!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAssetCheckPath_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string spritePath = Lua.lua_tostring(L, 1);
			objectTranslator.Get(L, 2, out ETextureReadType v);
			string assetCheckPath = TextureManager.GetAssetCheckPath(spritePath, v);
			Lua.lua_pushstring(L, assetCheckPath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Release_xlua_st_(IntPtr L)
	{
		try
		{
			TextureManager.Release((TextureHandleWrapper)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(TextureHandleWrapper)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParseAtlasInfo_xlua_st_(IntPtr L)
	{
		try
		{
			int value = TextureManager.ParseAtlasInfo(Lua.lua_tostring(L, 1), out var atlasName);
			LuaRef.xlua_pushinteger(L, value);
			Lua.lua_pushstring(L, atlasName);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
