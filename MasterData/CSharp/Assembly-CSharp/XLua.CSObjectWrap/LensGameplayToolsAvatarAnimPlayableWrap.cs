using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Playables;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsAvatarAnimPlayableWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AvatarAnimPlayable);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 6, 5);
		Utils.RegisterFunc(L, -3, "GetAniClips", _m_GetAniClips);
		Utils.RegisterFunc(L, -3, "GetNewAniClips", _m_GetNewAniClips);
		Utils.RegisterFunc(L, -3, "CreatePlayable", _m_CreatePlayable);
		Utils.RegisterFunc(L, -2, "aniName", _g_get_aniName);
		Utils.RegisterFunc(L, -2, "animId", _g_get_animId);
		Utils.RegisterFunc(L, -2, "baseClips", _g_get_baseClips);
		Utils.RegisterFunc(L, -2, "faceClips", _g_get_faceClips);
		Utils.RegisterFunc(L, -2, "selectBodyClipName", _g_get_selectBodyClipName);
		Utils.RegisterFunc(L, -2, "selectFaceClipName", _g_get_selectFaceClipName);
		Utils.RegisterFunc(L, -1, "animId", _s_set_animId);
		Utils.RegisterFunc(L, -1, "baseClips", _s_set_baseClips);
		Utils.RegisterFunc(L, -1, "faceClips", _s_set_faceClips);
		Utils.RegisterFunc(L, -1, "selectBodyClipName", _s_set_selectBodyClipName);
		Utils.RegisterFunc(L, -1, "selectFaceClipName", _s_set_selectFaceClipName);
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
				AvatarAnimPlayable o = new AvatarAnimPlayable();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.AvatarAnimPlayable constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAniClips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimPlayable avatarAnimPlayable = (AvatarAnimPlayable)objectTranslator.FastGetCSObj(L, 1);
			AnimatorConfig config = (AnimatorConfig)objectTranslator.GetObject(L, 2, typeof(AnimatorConfig));
			int aniIndex = LuaRef.xlua_tointeger(L, 3);
			AnimationClip[] aniClips = avatarAnimPlayable.GetAniClips(config, aniIndex);
			objectTranslator.Push(L, aniClips);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNewAniClips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimationClip[] newAniClips = ((AvatarAnimPlayable)objectTranslator.FastGetCSObj(L, 1)).GetNewAniClips();
			objectTranslator.Push(L, newAniClips);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePlayable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimPlayable avatarAnimPlayable = (AvatarAnimPlayable)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PlayableGraph v);
			Playable playable = ((PlayableAsset)avatarAnimPlayable).CreatePlayable(owner: (GameObject)objectTranslator.GetObject(L, 3, typeof(GameObject)), graph: v);
			objectTranslator.Push(L, playable);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_aniName(IntPtr L)
	{
		try
		{
			AvatarAnimPlayable avatarAnimPlayable = (AvatarAnimPlayable)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, avatarAnimPlayable.aniName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animId(IntPtr L)
	{
		try
		{
			AvatarAnimPlayable avatarAnimPlayable = (AvatarAnimPlayable)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, avatarAnimPlayable.animId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_baseClips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimPlayable avatarAnimPlayable = (AvatarAnimPlayable)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarAnimPlayable.baseClips);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_faceClips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarAnimPlayable avatarAnimPlayable = (AvatarAnimPlayable)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, avatarAnimPlayable.faceClips);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_selectBodyClipName(IntPtr L)
	{
		try
		{
			AvatarAnimPlayable avatarAnimPlayable = (AvatarAnimPlayable)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, avatarAnimPlayable.selectBodyClipName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_selectFaceClipName(IntPtr L)
	{
		try
		{
			AvatarAnimPlayable avatarAnimPlayable = (AvatarAnimPlayable)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, avatarAnimPlayable.selectFaceClipName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_animId(IntPtr L)
	{
		try
		{
			((AvatarAnimPlayable)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).animId = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_baseClips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AvatarAnimPlayable)objectTranslator.FastGetCSObj(L, 1)).baseClips = (List<AnimationClip>)objectTranslator.GetObject(L, 2, typeof(List<AnimationClip>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_faceClips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AvatarAnimPlayable)objectTranslator.FastGetCSObj(L, 1)).faceClips = (List<AnimationClip>)objectTranslator.GetObject(L, 2, typeof(List<AnimationClip>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_selectBodyClipName(IntPtr L)
	{
		try
		{
			((AvatarAnimPlayable)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).selectBodyClipName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_selectFaceClipName(IntPtr L)
	{
		try
		{
			((AvatarAnimPlayable)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).selectFaceClipName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
