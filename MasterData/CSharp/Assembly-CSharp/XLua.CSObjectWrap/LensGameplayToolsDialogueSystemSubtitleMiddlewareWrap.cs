using System;
using Lens.Gameplay.Tools.DialogueSystem;
using UnityEngine.Playables;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsDialogueSystemSubtitleMiddlewareWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(SubtitleMiddleware);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 4, 4);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "ShowSubtitle", _m_ShowSubtitle);
		Utils.RegisterFunc(L, -2, "onChangeShowSubtitle", _g_get_onChangeShowSubtitle);
		Utils.RegisterFunc(L, -2, "onShowSubtitle", _g_get_onShowSubtitle);
		Utils.RegisterFunc(L, -2, "subtitleText", _g_get_subtitleText);
		Utils.RegisterFunc(L, -2, "director", _g_get_director);
		Utils.RegisterFunc(L, -1, "onChangeShowSubtitle", _s_set_onChangeShowSubtitle);
		Utils.RegisterFunc(L, -1, "onShowSubtitle", _s_set_onShowSubtitle);
		Utils.RegisterFunc(L, -1, "subtitleText", _s_set_subtitleText);
		Utils.RegisterFunc(L, -1, "director", _s_set_director);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 1, 1);
		Utils.RegisterFunc(L, -2, "getDialogueText", _g_get_getDialogueText);
		Utils.RegisterFunc(L, -1, "getDialogueText", _s_set_getDialogueText);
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
				SubtitleMiddleware o = new SubtitleMiddleware();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.DialogueSystem.SubtitleMiddleware constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((SubtitleMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowSubtitle(IntPtr L)
	{
		try
		{
			SubtitleMiddleware subtitleMiddleware = (SubtitleMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string text = Lua.lua_tostring(L, 2);
			subtitleMiddleware.ShowSubtitle(text);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onChangeShowSubtitle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SubtitleMiddleware subtitleMiddleware = (SubtitleMiddleware)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, subtitleMiddleware.onChangeShowSubtitle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onShowSubtitle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SubtitleMiddleware subtitleMiddleware = (SubtitleMiddleware)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, subtitleMiddleware.onShowSubtitle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_getDialogueText(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, SubtitleMiddleware.getDialogueText);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_subtitleText(IntPtr L)
	{
		try
		{
			SubtitleMiddleware subtitleMiddleware = (SubtitleMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, subtitleMiddleware.subtitleText);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_director(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SubtitleMiddleware subtitleMiddleware = (SubtitleMiddleware)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, subtitleMiddleware.director);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onChangeShowSubtitle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SubtitleMiddleware)objectTranslator.FastGetCSObj(L, 1)).onChangeShowSubtitle = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onShowSubtitle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SubtitleMiddleware)objectTranslator.FastGetCSObj(L, 1)).onShowSubtitle = objectTranslator.GetDelegate<Action<string>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_getDialogueText(IntPtr L)
	{
		try
		{
			SubtitleMiddleware.getDialogueText = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Func<string, string>>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_subtitleText(IntPtr L)
	{
		try
		{
			((SubtitleMiddleware)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).subtitleText = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_director(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SubtitleMiddleware)objectTranslator.FastGetCSObj(L, 1)).director = (PlayableDirector)objectTranslator.GetObject(L, 2, typeof(PlayableDirector));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
