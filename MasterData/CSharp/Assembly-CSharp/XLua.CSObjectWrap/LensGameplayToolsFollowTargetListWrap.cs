using System;
using Lens.Gameplay.Tools;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsFollowTargetListWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(FollowTargetList);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 13, 12);
		Utils.RegisterFunc(L, -3, "ReTarget", _m_ReTarget);
		Utils.RegisterFunc(L, -3, "GetCharacterRoot", _m_GetCharacterRoot);
		Utils.RegisterFunc(L, -2, "IsTimelineMainCharacter", _g_get_IsTimelineMainCharacter);
		Utils.RegisterFunc(L, -2, "characterRoot", _g_get_characterRoot);
		Utils.RegisterFunc(L, -2, "positionFollow", _g_get_positionFollow);
		Utils.RegisterFunc(L, -2, "xFollow", _g_get_xFollow);
		Utils.RegisterFunc(L, -2, "yFollow", _g_get_yFollow);
		Utils.RegisterFunc(L, -2, "zFollow", _g_get_zFollow);
		Utils.RegisterFunc(L, -2, "positionOffset", _g_get_positionOffset);
		Utils.RegisterFunc(L, -2, "rotationFollow", _g_get_rotationFollow);
		Utils.RegisterFunc(L, -2, "rotationOffset", _g_get_rotationOffset);
		Utils.RegisterFunc(L, -2, "index", _g_get_index);
		Utils.RegisterFunc(L, -2, "targets", _g_get_targets);
		Utils.RegisterFunc(L, -2, "targetsPathToRoot", _g_get_targetsPathToRoot);
		Utils.RegisterFunc(L, -2, "targetsRootIdentify", _g_get_targetsRootIdentify);
		Utils.RegisterFunc(L, -1, "characterRoot", _s_set_characterRoot);
		Utils.RegisterFunc(L, -1, "positionFollow", _s_set_positionFollow);
		Utils.RegisterFunc(L, -1, "xFollow", _s_set_xFollow);
		Utils.RegisterFunc(L, -1, "yFollow", _s_set_yFollow);
		Utils.RegisterFunc(L, -1, "zFollow", _s_set_zFollow);
		Utils.RegisterFunc(L, -1, "positionOffset", _s_set_positionOffset);
		Utils.RegisterFunc(L, -1, "rotationFollow", _s_set_rotationFollow);
		Utils.RegisterFunc(L, -1, "rotationOffset", _s_set_rotationOffset);
		Utils.RegisterFunc(L, -1, "index", _s_set_index);
		Utils.RegisterFunc(L, -1, "targets", _s_set_targets);
		Utils.RegisterFunc(L, -1, "targetsPathToRoot", _s_set_targetsPathToRoot);
		Utils.RegisterFunc(L, -1, "targetsRootIdentify", _s_set_targetsRootIdentify);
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
				FollowTargetList o = new FollowTargetList();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.FollowTargetList constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTargetList followTargetList = (FollowTargetList)objectTranslator.FastGetCSObj(L, 1);
			GameObject newTarget = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			followTargetList.ReTarget(newTarget);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCharacterRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameObject characterRoot = ((FollowTargetList)objectTranslator.FastGetCSObj(L, 1)).GetCharacterRoot();
			objectTranslator.Push(L, characterRoot);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsTimelineMainCharacter(IntPtr L)
	{
		try
		{
			FollowTargetList followTargetList = (FollowTargetList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, followTargetList.IsTimelineMainCharacter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_characterRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTargetList followTargetList = (FollowTargetList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, followTargetList.characterRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_positionFollow(IntPtr L)
	{
		try
		{
			FollowTargetList followTargetList = (FollowTargetList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, followTargetList.positionFollow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_xFollow(IntPtr L)
	{
		try
		{
			FollowTargetList followTargetList = (FollowTargetList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, followTargetList.xFollow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_yFollow(IntPtr L)
	{
		try
		{
			FollowTargetList followTargetList = (FollowTargetList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, followTargetList.yFollow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_zFollow(IntPtr L)
	{
		try
		{
			FollowTargetList followTargetList = (FollowTargetList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, followTargetList.zFollow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_positionOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTargetList followTargetList = (FollowTargetList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, followTargetList.positionOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotationFollow(IntPtr L)
	{
		try
		{
			FollowTargetList followTargetList = (FollowTargetList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, followTargetList.rotationFollow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotationOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTargetList followTargetList = (FollowTargetList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, followTargetList.rotationOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_index(IntPtr L)
	{
		try
		{
			FollowTargetList followTargetList = (FollowTargetList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, followTargetList.index);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targets(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTargetList followTargetList = (FollowTargetList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, followTargetList.targets);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetsPathToRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTargetList followTargetList = (FollowTargetList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, followTargetList.targetsPathToRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetsRootIdentify(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTargetList followTargetList = (FollowTargetList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, followTargetList.targetsRootIdentify);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_characterRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((FollowTargetList)objectTranslator.FastGetCSObj(L, 1)).characterRoot = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_positionFollow(IntPtr L)
	{
		try
		{
			((FollowTargetList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).positionFollow = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_xFollow(IntPtr L)
	{
		try
		{
			((FollowTargetList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).xFollow = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_yFollow(IntPtr L)
	{
		try
		{
			((FollowTargetList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).yFollow = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_zFollow(IntPtr L)
	{
		try
		{
			((FollowTargetList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).zFollow = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_positionOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTargetList followTargetList = (FollowTargetList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			followTargetList.positionOffset = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rotationFollow(IntPtr L)
	{
		try
		{
			((FollowTargetList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rotationFollow = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rotationOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FollowTargetList followTargetList = (FollowTargetList)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			followTargetList.rotationOffset = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_index(IntPtr L)
	{
		try
		{
			((FollowTargetList)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).index = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targets(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((FollowTargetList)objectTranslator.FastGetCSObj(L, 1)).targets = (Transform[])objectTranslator.GetObject(L, 2, typeof(Transform[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetsPathToRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((FollowTargetList)objectTranslator.FastGetCSObj(L, 1)).targetsPathToRoot = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetsRootIdentify(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((FollowTargetList)objectTranslator.FastGetCSObj(L, 1)).targetsRootIdentify = (string[])objectTranslator.GetObject(L, 2, typeof(string[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
