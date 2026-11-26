using System;
using System.Collections.Generic;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class CharacterFakeLightDirWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CharacterFakeLightDir);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 4, 4);
		Utils.RegisterFunc(L, -3, "SetCharacterList", _m_SetCharacterList);
		Utils.RegisterFunc(L, -2, "isGlobal", _g_get_isGlobal);
		Utils.RegisterFunc(L, -2, "characterList", _g_get_characterList);
		Utils.RegisterFunc(L, -2, "lightColor", _g_get_lightColor);
		Utils.RegisterFunc(L, -2, "fakeLightMode", _g_get_fakeLightMode);
		Utils.RegisterFunc(L, -1, "isGlobal", _s_set_isGlobal);
		Utils.RegisterFunc(L, -1, "characterList", _s_set_characterList);
		Utils.RegisterFunc(L, -1, "lightColor", _s_set_lightColor);
		Utils.RegisterFunc(L, -1, "fakeLightMode", _s_set_fakeLightMode);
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
				CharacterFakeLightDir o = new CharacterFakeLightDir();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to CharacterFakeLightDir constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCharacterList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterFakeLightDir characterFakeLightDir = (CharacterFakeLightDir)objectTranslator.FastGetCSObj(L, 1);
			GameObject[] characterList = objectTranslator.GetParams<GameObject>(L, 2);
			characterFakeLightDir.SetCharacterList(characterList);
			return 0;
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
			CharacterFakeLightDir characterFakeLightDir = (CharacterFakeLightDir)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterFakeLightDir.isGlobal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_characterList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterFakeLightDir characterFakeLightDir = (CharacterFakeLightDir)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterFakeLightDir.characterList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lightColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterFakeLightDir characterFakeLightDir = (CharacterFakeLightDir)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, characterFakeLightDir.lightColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fakeLightMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterFakeLightDir characterFakeLightDir = (CharacterFakeLightDir)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterFakeLightDir.fakeLightMode);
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
			((CharacterFakeLightDir)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isGlobal = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_characterList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterFakeLightDir)objectTranslator.FastGetCSObj(L, 1)).characterList = (List<GameObject>)objectTranslator.GetObject(L, 2, typeof(List<GameObject>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lightColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterFakeLightDir characterFakeLightDir = (CharacterFakeLightDir)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			characterFakeLightDir.lightColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fakeLightMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterFakeLightDir characterFakeLightDir = (CharacterFakeLightDir)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CharacterFakeLightDir.EFakeLightMode v);
			characterFakeLightDir.fakeLightMode = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
