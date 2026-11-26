using System;
using Lens.Framework.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILGuideFxManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LGuideFxManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 13, 8, 8);
		Utils.RegisterFunc(L, -3, "InitGuide", _m_InitGuide);
		Utils.RegisterFunc(L, -3, "InitLongPressGuide", _m_InitLongPressGuide);
		Utils.RegisterFunc(L, -3, "InitTimedLongPressGuide", _m_InitTimedLongPressGuide);
		Utils.RegisterFunc(L, -3, "IsPressingForGuide", _m_IsPressingForGuide);
		Utils.RegisterFunc(L, -3, "GetPressDurationForGuide", _m_GetPressDurationForGuide);
		Utils.RegisterFunc(L, -3, "ReleasePressForGuide", _m_ReleasePressForGuide);
		Utils.RegisterFunc(L, -3, "ResetMask", _m_ResetMask);
		Utils.RegisterFunc(L, -3, "AddClickCheckHandler", _m_AddClickCheckHandler);
		Utils.RegisterFunc(L, -3, "RemoveClickCheckHandler", _m_RemoveClickCheckHandler);
		Utils.RegisterFunc(L, -3, "IsRaycastLocationValid", _m_IsRaycastLocationValid);
		Utils.RegisterFunc(L, -3, "TriggerSelectGoForGamepad", _m_TriggerSelectGoForGamepad);
		Utils.RegisterFunc(L, -3, "InitSubmitForGamepad", _m_InitSubmitForGamepad);
		Utils.RegisterFunc(L, -3, "SetGuideInputContext", _m_SetGuideInputContext);
		Utils.RegisterFunc(L, -2, "useMask", _g_get_useMask);
		Utils.RegisterFunc(L, -2, "maskNoColor", _g_get_maskNoColor);
		Utils.RegisterFunc(L, -2, "useEventTransfer", _g_get_useEventTransfer);
		Utils.RegisterFunc(L, -2, "guideType", _g_get_guideType);
		Utils.RegisterFunc(L, -2, "targetArea", _g_get_targetArea);
		Utils.RegisterFunc(L, -2, "autoFade", _g_get_autoFade);
		Utils.RegisterFunc(L, -2, "anim", _g_get_anim);
		Utils.RegisterFunc(L, -2, "onClickAnimName", _g_get_onClickAnimName);
		Utils.RegisterFunc(L, -1, "useMask", _s_set_useMask);
		Utils.RegisterFunc(L, -1, "maskNoColor", _s_set_maskNoColor);
		Utils.RegisterFunc(L, -1, "useEventTransfer", _s_set_useEventTransfer);
		Utils.RegisterFunc(L, -1, "guideType", _s_set_guideType);
		Utils.RegisterFunc(L, -1, "targetArea", _s_set_targetArea);
		Utils.RegisterFunc(L, -1, "autoFade", _s_set_autoFade);
		Utils.RegisterFunc(L, -1, "anim", _s_set_anim);
		Utils.RegisterFunc(L, -1, "onClickAnimName", _s_set_onClickAnimName);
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
				LGuideFxManager o = new LGuideFxManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LGuideFxManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGuideInputContext(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGuideFxManager lGuideFxManager = (LGuideFxManager)objectTranslator.FastGetCSObj(L, 1);
			LuaTable guideInputContext = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
			lGuideFxManager.SetGuideInputContext(guideInputContext);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitGuide(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGuideFxManager lGuideFxManager = (LGuideFxManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<GameObject>(L, 2))
			{
				GameObject target = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				lGuideFxManager.InitGuide(target);
				return 0;
			}
			if (num == 1)
			{
				lGuideFxManager.InitGuide();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LGuideFxManager.InitGuide!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitLongPressGuide(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGuideFxManager lGuideFxManager = (LGuideFxManager)objectTranslator.FastGetCSObj(L, 1);
			GameObject target = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			bool value = lGuideFxManager.InitLongPressGuide(target);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitTimedLongPressGuide(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGuideFxManager lGuideFxManager = (LGuideFxManager)objectTranslator.FastGetCSObj(L, 1);
			GameObject target = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			bool value = lGuideFxManager.InitTimedLongPressGuide(target);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPressingForGuide(IntPtr L)
	{
		try
		{
			bool value = ((LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPressingForGuide();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPressDurationForGuide(IntPtr L)
	{
		try
		{
			float pressDurationForGuide = ((LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPressDurationForGuide();
			LuaRef.lua_pushnumber(L, pressDurationForGuide);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReleasePressForGuide(IntPtr L)
	{
		try
		{
			((LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReleasePressForGuide();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetMask(IntPtr L)
	{
		try
		{
			LGuideFxManager lGuideFxManager = (LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isInit = LuaRef.lua_toboolean(L, 2);
				lGuideFxManager.ResetMask(isInit);
				return 0;
			}
			if (num == 1)
			{
				lGuideFxManager.ResetMask();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LGuideFxManager.ResetMask!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddClickCheckHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGuideFxManager lGuideFxManager = (LGuideFxManager)objectTranslator.FastGetCSObj(L, 1);
			LGuideFxManager.CheckHandler action = objectTranslator.GetDelegate<LGuideFxManager.CheckHandler>(L, 2);
			lGuideFxManager.AddClickCheckHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveClickCheckHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGuideFxManager lGuideFxManager = (LGuideFxManager)objectTranslator.FastGetCSObj(L, 1);
			LGuideFxManager.CheckHandler action = objectTranslator.GetDelegate<LGuideFxManager.CheckHandler>(L, 2);
			lGuideFxManager.RemoveClickCheckHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsRaycastLocationValid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGuideFxManager lGuideFxManager = (LGuideFxManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			Camera eventCamera = (Camera)objectTranslator.GetObject(L, 3, typeof(Camera));
			bool value = lGuideFxManager.IsRaycastLocationValid(val, eventCamera);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TriggerSelectGoForGamepad(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGuideFxManager lGuideFxManager = (LGuideFxManager)objectTranslator.FastGetCSObj(L, 1);
			GameObject go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			lGuideFxManager.TriggerSelectGoForGamepad(go);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitSubmitForGamepad(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGuideFxManager lGuideFxManager = (LGuideFxManager)objectTranslator.FastGetCSObj(L, 1);
			GameObject go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			bool isSelect = LuaRef.lua_toboolean(L, 3);
			bool isAutoSubmit = LuaRef.lua_toboolean(L, 4);
			lGuideFxManager.InitSubmitForGamepad(go, isSelect, isAutoSubmit);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useMask(IntPtr L)
	{
		try
		{
			LGuideFxManager lGuideFxManager = (LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lGuideFxManager.useMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maskNoColor(IntPtr L)
	{
		try
		{
			LGuideFxManager lGuideFxManager = (LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lGuideFxManager.maskNoColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useEventTransfer(IntPtr L)
	{
		try
		{
			LGuideFxManager lGuideFxManager = (LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lGuideFxManager.useEventTransfer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_guideType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGuideFxManager lGuideFxManager = (LGuideFxManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lGuideFxManager.guideType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetArea(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGuideFxManager lGuideFxManager = (LGuideFxManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lGuideFxManager.targetArea);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_autoFade(IntPtr L)
	{
		try
		{
			LGuideFxManager lGuideFxManager = (LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lGuideFxManager.autoFade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anim(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGuideFxManager lGuideFxManager = (LGuideFxManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lGuideFxManager.anim);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onClickAnimName(IntPtr L)
	{
		try
		{
			LGuideFxManager lGuideFxManager = (LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lGuideFxManager.onClickAnimName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useMask(IntPtr L)
	{
		try
		{
			((LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useMask = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_maskNoColor(IntPtr L)
	{
		try
		{
			((LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maskNoColor = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useEventTransfer(IntPtr L)
	{
		try
		{
			((LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useEventTransfer = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_guideType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LGuideFxManager lGuideFxManager = (LGuideFxManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LGuideFxManager.GuideType v);
			lGuideFxManager.guideType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetArea(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LGuideFxManager)objectTranslator.FastGetCSObj(L, 1)).targetArea = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_autoFade(IntPtr L)
	{
		try
		{
			((LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoFade = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anim(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LGuideFxManager)objectTranslator.FastGetCSObj(L, 1)).anim = (Animator)objectTranslator.GetObject(L, 2, typeof(Animator));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onClickAnimName(IntPtr L)
	{
		try
		{
			((LGuideFxManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).onClickAnimName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
