using System;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILBlendDefinitionBlendStyleWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LBlendDefinition.BlendStyle);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 11, 11);
		Utils.RegisterFunc(L, -3, "SetIgnoreTimeScale", _m_SetIgnoreTimeScale);
		Utils.RegisterFunc(L, -3, "SetBlendStyle", _m_SetBlendStyle);
		Utils.RegisterFunc(L, -3, "Play", _m_Play);
		Utils.RegisterFunc(L, -3, "GetDuration", _m_GetDuration);
		Utils.RegisterFunc(L, -3, "Complete", _m_Complete);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -3, "SetToAnimationBeginning", _m_SetToAnimationBeginning);
		Utils.RegisterFunc(L, -2, "rewind", _g_get_rewind);
		Utils.RegisterFunc(L, -2, "clipName", _g_get_clipName);
		Utils.RegisterFunc(L, -2, "animation", _g_get_animation);
		Utils.RegisterFunc(L, -2, "blendStyle", _g_get_blendStyle);
		Utils.RegisterFunc(L, -2, "canvasGroup", _g_get_canvasGroup);
		Utils.RegisterFunc(L, -2, "ldoTweenList", _g_get_ldoTweenList);
		Utils.RegisterFunc(L, -2, "useCustomDuration", _g_get_useCustomDuration);
		Utils.RegisterFunc(L, -2, "duration", _g_get_duration);
		Utils.RegisterFunc(L, -2, "startValue", _g_get_startValue);
		Utils.RegisterFunc(L, -2, "endValue", _g_get_endValue);
		Utils.RegisterFunc(L, -2, "go", _g_get_go);
		Utils.RegisterFunc(L, -1, "rewind", _s_set_rewind);
		Utils.RegisterFunc(L, -1, "clipName", _s_set_clipName);
		Utils.RegisterFunc(L, -1, "animation", _s_set_animation);
		Utils.RegisterFunc(L, -1, "blendStyle", _s_set_blendStyle);
		Utils.RegisterFunc(L, -1, "canvasGroup", _s_set_canvasGroup);
		Utils.RegisterFunc(L, -1, "ldoTweenList", _s_set_ldoTweenList);
		Utils.RegisterFunc(L, -1, "useCustomDuration", _s_set_useCustomDuration);
		Utils.RegisterFunc(L, -1, "duration", _s_set_duration);
		Utils.RegisterFunc(L, -1, "startValue", _s_set_startValue);
		Utils.RegisterFunc(L, -1, "endValue", _s_set_endValue);
		Utils.RegisterFunc(L, -1, "go", _s_set_go);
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
				LBlendDefinition.BlendStyle o = new LBlendDefinition.BlendStyle();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LBlendDefinition.BlendStyle constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIgnoreTimeScale(IntPtr L)
	{
		try
		{
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool ignoreTimeScale = LuaRef.lua_toboolean(L, 2);
			blendStyle.SetIgnoreTimeScale(ignoreTimeScale);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBlendStyle(IntPtr L)
	{
		try
		{
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int blendStyle2 = LuaRef.xlua_tointeger(L, 2);
			blendStyle.SetBlendStyle(blendStyle2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Play(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				bool isBack = LuaRef.lua_toboolean(L, 3);
				float modifyDuration = (float)LuaRef.lua_tonumber(L, 4);
				blendStyle.Play(callback, isBack, modifyDuration);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				bool isBack2 = LuaRef.lua_toboolean(L, 3);
				blendStyle.Play(callback2, isBack2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback3 = objectTranslator.GetDelegate<Action>(L, 2);
				blendStyle.Play(callback3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LBlendDefinition.BlendStyle.Play!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDuration(IntPtr L)
	{
		try
		{
			float duration = ((LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetDuration();
			LuaRef.lua_pushnumber(L, duration);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Complete(IntPtr L)
	{
		try
		{
			((LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Complete();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset(IntPtr L)
	{
		try
		{
			((LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetToAnimationBeginning(IntPtr L)
	{
		try
		{
			((LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetToAnimationBeginning();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rewind(IntPtr L)
	{
		try
		{
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, blendStyle.rewind);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clipName(IntPtr L)
	{
		try
		{
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, blendStyle.clipName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, blendStyle.animation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blendStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, blendStyle.blendStyle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canvasGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, blendStyle.canvasGroup);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ldoTweenList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, blendStyle.ldoTweenList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useCustomDuration(IntPtr L)
	{
		try
		{
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, blendStyle.useCustomDuration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_duration(IntPtr L)
	{
		try
		{
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, blendStyle.duration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_startValue(IntPtr L)
	{
		try
		{
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, blendStyle.startValue);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_endValue(IntPtr L)
	{
		try
		{
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, blendStyle.endValue);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_go(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, blendStyle.go);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rewind(IntPtr L)
	{
		try
		{
			((LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rewind = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_clipName(IntPtr L)
	{
		try
		{
			((LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).clipName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_animation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition.BlendStyle)objectTranslator.FastGetCSObj(L, 1)).animation = (Animation)objectTranslator.GetObject(L, 2, typeof(Animation));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blendStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition.BlendStyle blendStyle = (LBlendDefinition.BlendStyle)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LBlendDefinition.BlendStyle.EBlendStyle v);
			blendStyle.blendStyle = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_canvasGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition.BlendStyle)objectTranslator.FastGetCSObj(L, 1)).canvasGroup = (CanvasGroup)objectTranslator.GetObject(L, 2, typeof(CanvasGroup));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ldoTweenList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition.BlendStyle)objectTranslator.FastGetCSObj(L, 1)).ldoTweenList = (LDOTweenList)objectTranslator.GetObject(L, 2, typeof(LDOTweenList));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useCustomDuration(IntPtr L)
	{
		try
		{
			((LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useCustomDuration = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_duration(IntPtr L)
	{
		try
		{
			((LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).duration = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_startValue(IntPtr L)
	{
		try
		{
			((LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).startValue = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_endValue(IntPtr L)
	{
		try
		{
			((LBlendDefinition.BlendStyle)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).endValue = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_go(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition.BlendStyle)objectTranslator.FastGetCSObj(L, 1)).go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
