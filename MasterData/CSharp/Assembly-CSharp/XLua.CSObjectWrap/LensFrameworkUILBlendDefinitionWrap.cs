using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILBlendDefinitionWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LBlendDefinition);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 17, 19, 18);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -3, "SetParentBlendDefinition", _m_SetParentBlendDefinition);
		Utils.RegisterFunc(L, -3, "AddChildBlendDefinitionTime", _m_AddChildBlendDefinitionTime);
		Utils.RegisterFunc(L, -3, "AddChildBlendDefinitionNotBind", _m_AddChildBlendDefinitionNotBind);
		Utils.RegisterFunc(L, -3, "PlayChildBlendDefinitionNotBind", _m_PlayChildBlendDefinitionNotBind);
		Utils.RegisterFunc(L, -3, "TrySetToAnimationBeginningWhenStart", _m_TrySetToAnimationBeginningWhenStart);
		Utils.RegisterFunc(L, -3, "CompleteAll", _m_CompleteAll);
		Utils.RegisterFunc(L, -3, "OpenReset", _m_OpenReset);
		Utils.RegisterFunc(L, -3, "CloseReset", _m_CloseReset);
		Utils.RegisterFunc(L, -3, "ShowReset", _m_ShowReset);
		Utils.RegisterFunc(L, -3, "HideReset", _m_HideReset);
		Utils.RegisterFunc(L, -3, "GetLastBlendDefinitionTime", _m_GetLastBlendDefinitionTime);
		Utils.RegisterFunc(L, -3, "GetBlendDefinitionTime", _m_GetBlendDefinitionTime);
		Utils.RegisterFunc(L, -3, "PlayOpen", _m_PlayOpen);
		Utils.RegisterFunc(L, -3, "PlayClose", _m_PlayClose);
		Utils.RegisterFunc(L, -3, "PlayShow", _m_PlayShow);
		Utils.RegisterFunc(L, -3, "PlayHide", _m_PlayHide);
		Utils.RegisterFunc(L, -2, "blurBackground", _g_get_blurBackground);
		Utils.RegisterFunc(L, -2, "ignoreTimeScale", _g_get_ignoreTimeScale);
		Utils.RegisterFunc(L, -2, "overrideParentBlendDefinition", _g_get_overrideParentBlendDefinition);
		Utils.RegisterFunc(L, -2, "includedInParentBlendDefinition", _g_get_includedInParentBlendDefinition);
		Utils.RegisterFunc(L, -2, "m_openStyle", _g_get_m_openStyle);
		Utils.RegisterFunc(L, -2, "m_closeStyle", _g_get_m_closeStyle);
		Utils.RegisterFunc(L, -2, "m_showStyle", _g_get_m_showStyle);
		Utils.RegisterFunc(L, -2, "m_hideStyle", _g_get_m_hideStyle);
		Utils.RegisterFunc(L, -2, "m_curOpenStyle", _g_get_m_curOpenStyle);
		Utils.RegisterFunc(L, -2, "m_curCloseStyle", _g_get_m_curCloseStyle);
		Utils.RegisterFunc(L, -2, "m_curShowStyle", _g_get_m_curShowStyle);
		Utils.RegisterFunc(L, -2, "m_curHideStyle", _g_get_m_curHideStyle);
		Utils.RegisterFunc(L, -2, "m_openStyleList", _g_get_m_openStyleList);
		Utils.RegisterFunc(L, -2, "m_closeStyleList", _g_get_m_closeStyleList);
		Utils.RegisterFunc(L, -2, "m_showStyleList", _g_get_m_showStyleList);
		Utils.RegisterFunc(L, -2, "m_hideStyleList", _g_get_m_hideStyleList);
		Utils.RegisterFunc(L, -2, "m_curPlatform", _g_get_m_curPlatform);
		Utils.RegisterFunc(L, -2, "useBlurBackground", _g_get_useBlurBackground);
		Utils.RegisterFunc(L, -2, "setToAnimationBeginningWhenStart", _g_get_setToAnimationBeginningWhenStart);
		Utils.RegisterFunc(L, -1, "ignoreTimeScale", _s_set_ignoreTimeScale);
		Utils.RegisterFunc(L, -1, "overrideParentBlendDefinition", _s_set_overrideParentBlendDefinition);
		Utils.RegisterFunc(L, -1, "includedInParentBlendDefinition", _s_set_includedInParentBlendDefinition);
		Utils.RegisterFunc(L, -1, "m_openStyle", _s_set_m_openStyle);
		Utils.RegisterFunc(L, -1, "m_closeStyle", _s_set_m_closeStyle);
		Utils.RegisterFunc(L, -1, "m_showStyle", _s_set_m_showStyle);
		Utils.RegisterFunc(L, -1, "m_hideStyle", _s_set_m_hideStyle);
		Utils.RegisterFunc(L, -1, "m_curOpenStyle", _s_set_m_curOpenStyle);
		Utils.RegisterFunc(L, -1, "m_curCloseStyle", _s_set_m_curCloseStyle);
		Utils.RegisterFunc(L, -1, "m_curShowStyle", _s_set_m_curShowStyle);
		Utils.RegisterFunc(L, -1, "m_curHideStyle", _s_set_m_curHideStyle);
		Utils.RegisterFunc(L, -1, "m_openStyleList", _s_set_m_openStyleList);
		Utils.RegisterFunc(L, -1, "m_closeStyleList", _s_set_m_closeStyleList);
		Utils.RegisterFunc(L, -1, "m_showStyleList", _s_set_m_showStyleList);
		Utils.RegisterFunc(L, -1, "m_hideStyleList", _s_set_m_hideStyleList);
		Utils.RegisterFunc(L, -1, "m_curPlatform", _s_set_m_curPlatform);
		Utils.RegisterFunc(L, -1, "useBlurBackground", _s_set_useBlurBackground);
		Utils.RegisterFunc(L, -1, "setToAnimationBeginningWhenStart", _s_set_setToAnimationBeginningWhenStart);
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
				LBlendDefinition o = new LBlendDefinition();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LBlendDefinition constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset(IntPtr L)
	{
		try
		{
			LBlendDefinition lBlendDefinition = (LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool bResetParent = LuaRef.lua_toboolean(L, 2);
				lBlendDefinition.Reset(bResetParent);
				return 0;
			}
			if (num == 1)
			{
				lBlendDefinition.Reset();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LBlendDefinition.Reset!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetParentBlendDefinition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			LBlendDefinition parentBlendDefinition = (LBlendDefinition)objectTranslator.GetObject(L, 2, typeof(LBlendDefinition));
			lBlendDefinition.SetParentBlendDefinition(parentBlendDefinition);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddChildBlendDefinitionTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			int instanceId = LuaRef.xlua_tointeger(L, 2);
			bool bAdd = LuaRef.lua_toboolean(L, 3);
			LBlendDefinition childBlendDefinition = (LBlendDefinition)objectTranslator.GetObject(L, 4, typeof(LBlendDefinition));
			lBlendDefinition.AddChildBlendDefinitionTime(instanceId, bAdd, childBlendDefinition);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddChildBlendDefinitionNotBind(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			int instanceId = LuaRef.xlua_tointeger(L, 2);
			bool bAdd = LuaRef.lua_toboolean(L, 3);
			LBlendDefinition childBlendDefinition = (LBlendDefinition)objectTranslator.GetObject(L, 4, typeof(LBlendDefinition));
			lBlendDefinition.AddChildBlendDefinitionNotBind(instanceId, bAdd, childBlendDefinition);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayChildBlendDefinitionNotBind(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUITransitionType v);
			lBlendDefinition.PlayChildBlendDefinitionNotBind(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrySetToAnimationBeginningWhenStart(IntPtr L)
	{
		try
		{
			((LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TrySetToAnimationBeginningWhenStart();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CompleteAll(IntPtr L)
	{
		try
		{
			((LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CompleteAll();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenReset(IntPtr L)
	{
		try
		{
			((LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OpenReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloseReset(IntPtr L)
	{
		try
		{
			((LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CloseReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowReset(IntPtr L)
	{
		try
		{
			((LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShowReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HideReset(IntPtr L)
	{
		try
		{
			((LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HideReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLastBlendDefinitionTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUITransitionType v);
			float lastBlendDefinitionTime = lBlendDefinition.GetLastBlendDefinitionTime(v);
			LuaRef.lua_pushnumber(L, lastBlendDefinitionTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBlendDefinitionTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUITransitionType v);
			float blendDefinitionTime = lBlendDefinition.GetBlendDefinitionTime(v);
			LuaRef.lua_pushnumber(L, blendDefinitionTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayOpen(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				float modifyDuration = (float)LuaRef.lua_tonumber(L, 3);
				lBlendDefinition.PlayOpen(callback, modifyDuration);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				lBlendDefinition.PlayOpen(callback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LBlendDefinition.PlayOpen!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayClose(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				float modifyDuration = (float)LuaRef.lua_tonumber(L, 3);
				lBlendDefinition.PlayClose(callback, modifyDuration);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				lBlendDefinition.PlayClose(callback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LBlendDefinition.PlayClose!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayShow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				float modifyDuration = (float)LuaRef.lua_tonumber(L, 3);
				lBlendDefinition.PlayShow(callback, modifyDuration);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				lBlendDefinition.PlayShow(callback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LBlendDefinition.PlayShow!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayHide(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				float modifyDuration = (float)LuaRef.lua_tonumber(L, 3);
				lBlendDefinition.PlayHide(callback, modifyDuration);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				lBlendDefinition.PlayHide(callback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LBlendDefinition.PlayHide!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blurBackground(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlendDefinition.blurBackground);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreTimeScale(IntPtr L)
	{
		try
		{
			LBlendDefinition lBlendDefinition = (LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lBlendDefinition.ignoreTimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_overrideParentBlendDefinition(IntPtr L)
	{
		try
		{
			LBlendDefinition lBlendDefinition = (LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lBlendDefinition.overrideParentBlendDefinition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_includedInParentBlendDefinition(IntPtr L)
	{
		try
		{
			LBlendDefinition lBlendDefinition = (LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lBlendDefinition.includedInParentBlendDefinition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_openStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlendDefinition.m_openStyle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_closeStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlendDefinition.m_closeStyle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_showStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlendDefinition.m_showStyle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_hideStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlendDefinition.m_hideStyle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_curOpenStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlendDefinition.m_curOpenStyle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_curCloseStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlendDefinition.m_curCloseStyle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_curShowStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlendDefinition.m_curShowStyle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_curHideStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlendDefinition.m_curHideStyle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_openStyleList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlendDefinition.m_openStyleList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_closeStyleList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlendDefinition.m_closeStyleList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_showStyleList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlendDefinition.m_showStyleList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_hideStyleList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlendDefinition.m_hideStyleList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_curPlatform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushLensFrameworkUtilityEPlatform(L, lBlendDefinition.m_curPlatform);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useBlurBackground(IntPtr L)
	{
		try
		{
			LBlendDefinition lBlendDefinition = (LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lBlendDefinition.useBlurBackground);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_setToAnimationBeginningWhenStart(IntPtr L)
	{
		try
		{
			LBlendDefinition lBlendDefinition = (LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lBlendDefinition.setToAnimationBeginningWhenStart);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ignoreTimeScale(IntPtr L)
	{
		try
		{
			((LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ignoreTimeScale = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_overrideParentBlendDefinition(IntPtr L)
	{
		try
		{
			((LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).overrideParentBlendDefinition = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_includedInParentBlendDefinition(IntPtr L)
	{
		try
		{
			((LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).includedInParentBlendDefinition = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_openStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition)objectTranslator.FastGetCSObj(L, 1)).m_openStyle = (LBlendDefinition.BlendStyle)objectTranslator.GetObject(L, 2, typeof(LBlendDefinition.BlendStyle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_closeStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition)objectTranslator.FastGetCSObj(L, 1)).m_closeStyle = (LBlendDefinition.BlendStyle)objectTranslator.GetObject(L, 2, typeof(LBlendDefinition.BlendStyle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_showStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition)objectTranslator.FastGetCSObj(L, 1)).m_showStyle = (LBlendDefinition.BlendStyle)objectTranslator.GetObject(L, 2, typeof(LBlendDefinition.BlendStyle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_hideStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition)objectTranslator.FastGetCSObj(L, 1)).m_hideStyle = (LBlendDefinition.BlendStyle)objectTranslator.GetObject(L, 2, typeof(LBlendDefinition.BlendStyle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_curOpenStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition)objectTranslator.FastGetCSObj(L, 1)).m_curOpenStyle = (LBlendDefinition.BlendStyle)objectTranslator.GetObject(L, 2, typeof(LBlendDefinition.BlendStyle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_curCloseStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition)objectTranslator.FastGetCSObj(L, 1)).m_curCloseStyle = (LBlendDefinition.BlendStyle)objectTranslator.GetObject(L, 2, typeof(LBlendDefinition.BlendStyle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_curShowStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition)objectTranslator.FastGetCSObj(L, 1)).m_curShowStyle = (LBlendDefinition.BlendStyle)objectTranslator.GetObject(L, 2, typeof(LBlendDefinition.BlendStyle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_curHideStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition)objectTranslator.FastGetCSObj(L, 1)).m_curHideStyle = (LBlendDefinition.BlendStyle)objectTranslator.GetObject(L, 2, typeof(LBlendDefinition.BlendStyle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_openStyleList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition)objectTranslator.FastGetCSObj(L, 1)).m_openStyleList = (List<LBlendDefinition.PlatformStylePair>)objectTranslator.GetObject(L, 2, typeof(List<LBlendDefinition.PlatformStylePair>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_closeStyleList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition)objectTranslator.FastGetCSObj(L, 1)).m_closeStyleList = (List<LBlendDefinition.PlatformStylePair>)objectTranslator.GetObject(L, 2, typeof(List<LBlendDefinition.PlatformStylePair>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_showStyleList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition)objectTranslator.FastGetCSObj(L, 1)).m_showStyleList = (List<LBlendDefinition.PlatformStylePair>)objectTranslator.GetObject(L, 2, typeof(List<LBlendDefinition.PlatformStylePair>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_hideStyleList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlendDefinition)objectTranslator.FastGetCSObj(L, 1)).m_hideStyleList = (List<LBlendDefinition.PlatformStylePair>)objectTranslator.GetObject(L, 2, typeof(List<LBlendDefinition.PlatformStylePair>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_curPlatform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlendDefinition lBlendDefinition = (LBlendDefinition)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlatform val);
			lBlendDefinition.m_curPlatform = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useBlurBackground(IntPtr L)
	{
		try
		{
			((LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useBlurBackground = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_setToAnimationBeginningWhenStart(IntPtr L)
	{
		try
		{
			((LBlendDefinition)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).setToAnimationBeginningWhenStart = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
