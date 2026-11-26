using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersCostumeChangeManagerOffsetAniIndexerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(OffsetAniIndexer);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 1, 1);
		Utils.RegisterFunc(L, -3, "HasOffsetByName", _m_HasOffsetByName);
		Utils.RegisterFunc(L, -3, "GetOffsetByName", _m_GetOffsetByName);
		Utils.RegisterFunc(L, -3, "AddOffset", _m_AddOffset);
		Utils.RegisterFunc(L, -3, "RemoveOffsetByName", _m_RemoveOffsetByName);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -2, "offsetAniItems", _g_get_offsetAniItems);
		Utils.RegisterFunc(L, -1, "offsetAniItems", _s_set_offsetAniItems);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 2, 1);
		Utils.RegisterFunc(L, -2, "Instance", _g_get_Instance);
		Utils.RegisterFunc(L, -2, "assetPath", _g_get_assetPath);
		Utils.RegisterFunc(L, -1, "assetPath", _s_set_assetPath);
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
				OffsetAniIndexer o = new OffsetAniIndexer();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.CostumeChangeManager.OffsetAniIndexer constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasOffsetByName(IntPtr L)
	{
		try
		{
			OffsetAniIndexer offsetAniIndexer = (OffsetAniIndexer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string wardrobeName = Lua.lua_tostring(L, 2);
			bool value = offsetAniIndexer.HasOffsetByName(wardrobeName);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOffsetByName(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OffsetAniIndexer offsetAniIndexer = (OffsetAniIndexer)objectTranslator.FastGetCSObj(L, 1);
			string wardrobeName = Lua.lua_tostring(L, 2);
			OffsetAniItem offsetByName = offsetAniIndexer.GetOffsetByName(wardrobeName);
			objectTranslator.Push(L, offsetByName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OffsetAniIndexer offsetAniIndexer = (OffsetAniIndexer)objectTranslator.FastGetCSObj(L, 1);
			string wardrobeName = Lua.lua_tostring(L, 2);
			float offset = (float)LuaRef.lua_tonumber(L, 3);
			AnimationClip clip = (AnimationClip)objectTranslator.GetObject(L, 4, typeof(AnimationClip));
			offsetAniIndexer.AddOffset(wardrobeName, offset, clip);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOffsetByName(IntPtr L)
	{
		try
		{
			OffsetAniIndexer offsetAniIndexer = (OffsetAniIndexer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string wardrobeName = Lua.lua_tostring(L, 2);
			offsetAniIndexer.RemoveOffsetByName(wardrobeName);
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
			((OffsetAniIndexer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Instance(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, OffsetAniIndexer.Instance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_assetPath(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, OffsetAniIndexer.assetPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_offsetAniItems(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			OffsetAniIndexer offsetAniIndexer = (OffsetAniIndexer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, offsetAniIndexer.offsetAniItems);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_assetPath(IntPtr L)
	{
		try
		{
			OffsetAniIndexer.assetPath = Lua.lua_tostring(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_offsetAniItems(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((OffsetAniIndexer)objectTranslator.FastGetCSObj(L, 1)).offsetAniItems = (List<OffsetAniItem>)objectTranslator.GetObject(L, 2, typeof(List<OffsetAniItem>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
