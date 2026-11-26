using System;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUITypewriterEffectWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TypewriterEffect);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 9, 0, 0);
		Utils.RegisterFunc(L, -3, "StartTyping", _m_StartTyping);
		Utils.RegisterFunc(L, -3, "SkipTyping", _m_SkipTyping);
		Utils.RegisterFunc(L, -3, "ResetMaxCharacter", _m_ResetMaxCharacter);
		Utils.RegisterFunc(L, -3, "SetTypingSpeed", _m_SetTypingSpeed);
		Utils.RegisterFunc(L, -3, "SetCompletedCallback", _m_SetCompletedCallback);
		Utils.RegisterFunc(L, -3, "RemoveCompletedCallback", _m_RemoveCompletedCallback);
		Utils.RegisterFunc(L, -3, "OnTypingComplete", _m_OnTypingComplete);
		Utils.RegisterFunc(L, -3, "OnDestroy", _m_OnDestroy);
		Utils.RegisterFunc(L, -3, "OnTypingCompleted", _e_OnTypingCompleted);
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
				TypewriterEffect o = new TypewriterEffect();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.TypewriterEffect constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartTyping(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TypewriterEffect typewriterEffect = (TypewriterEffect)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string content = Lua.lua_tostring(L, 2);
				typewriterEffect.StartTyping(content);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<RectTransform>(L, 3) && objectTranslator.Assignable<RectTransform>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string content2 = Lua.lua_tostring(L, 2);
				RectTransform targetRectTransform = (RectTransform)objectTranslator.GetObject(L, 3, typeof(RectTransform));
				RectTransform contentRecRectTransform = (RectTransform)objectTranslator.GetObject(L, 4, typeof(RectTransform));
				float normal = (float)LuaRef.lua_tonumber(L, 5);
				typewriterEffect.StartTyping(content2, targetRectTransform, contentRecRectTransform, normal);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<RectTransform>(L, 3) && objectTranslator.Assignable<RectTransform>(L, 4))
			{
				string content3 = Lua.lua_tostring(L, 2);
				RectTransform targetRectTransform2 = (RectTransform)objectTranslator.GetObject(L, 3, typeof(RectTransform));
				RectTransform contentRecRectTransform2 = (RectTransform)objectTranslator.GetObject(L, 4, typeof(RectTransform));
				typewriterEffect.StartTyping(content3, targetRectTransform2, contentRecRectTransform2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<RectTransform>(L, 3))
			{
				string content4 = Lua.lua_tostring(L, 2);
				RectTransform targetRectTransform3 = (RectTransform)objectTranslator.GetObject(L, 3, typeof(RectTransform));
				typewriterEffect.StartTyping(content4, targetRectTransform3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.TypewriterEffect.StartTyping!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SkipTyping(IntPtr L)
	{
		try
		{
			((TypewriterEffect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SkipTyping();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetMaxCharacter(IntPtr L)
	{
		try
		{
			((TypewriterEffect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetMaxCharacter();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTypingSpeed(IntPtr L)
	{
		try
		{
			TypewriterEffect typewriterEffect = (TypewriterEffect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float typingSpeed = (float)LuaRef.lua_tonumber(L, 2);
			typewriterEffect.SetTypingSpeed(typingSpeed);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCompletedCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TypewriterEffect typewriterEffect = (TypewriterEffect)objectTranslator.FastGetCSObj(L, 1);
			Action completedCallback = objectTranslator.GetDelegate<Action>(L, 2);
			typewriterEffect.SetCompletedCallback(completedCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveCompletedCallback(IntPtr L)
	{
		try
		{
			((TypewriterEffect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveCompletedCallback();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnTypingComplete(IntPtr L)
	{
		try
		{
			TypewriterEffect typewriterEffect = (TypewriterEffect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool whetherFinish = LuaRef.lua_toboolean(L, 2);
			typewriterEffect.OnTypingComplete(whetherFinish);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDestroy(IntPtr L)
	{
		try
		{
			((TypewriterEffect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDestroy();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnTypingCompleted(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			TypewriterEffect typewriterEffect = (TypewriterEffect)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					typewriterEffect.OnTypingCompleted += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					typewriterEffect.OnTypingCompleted -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.TypewriterEffect.OnTypingCompleted!");
		return 0;
	}
}
