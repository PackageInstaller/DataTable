using System;
using Lens.Framework.Manager;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagerTextureHandleWrapperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TextureHandleWrapper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 6, 0);
		Utils.RegisterFunc(L, -2, "path", _g_get_path);
		Utils.RegisterFunc(L, -2, "sprite", _g_get_sprite);
		Utils.RegisterFunc(L, -2, "textureReadType", _g_get_textureReadType);
		Utils.RegisterFunc(L, -2, "isValid", _g_get_isValid);
		Utils.RegisterFunc(L, -2, "Task", _g_get_Task);
		Utils.RegisterFunc(L, -2, "IsLoading", _g_get_IsLoading);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Framework.Manager.TextureHandleWrapper does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_path(IntPtr L)
	{
		try
		{
			TextureHandleWrapper textureHandleWrapper = (TextureHandleWrapper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, textureHandleWrapper.path);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_sprite(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TextureHandleWrapper textureHandleWrapper = (TextureHandleWrapper)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, textureHandleWrapper.sprite);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_textureReadType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TextureHandleWrapper textureHandleWrapper = (TextureHandleWrapper)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, textureHandleWrapper.textureReadType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isValid(IntPtr L)
	{
		try
		{
			TextureHandleWrapper textureHandleWrapper = (TextureHandleWrapper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, textureHandleWrapper.isValid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Task(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TextureHandleWrapper textureHandleWrapper = (TextureHandleWrapper)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, textureHandleWrapper.Task);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsLoading(IntPtr L)
	{
		try
		{
			TextureHandleWrapper textureHandleWrapper = (TextureHandleWrapper)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, textureHandleWrapper.IsLoading);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
