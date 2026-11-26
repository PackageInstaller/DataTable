using System;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldUIUIManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "EnterGame", _m_EnterGame);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "MonoUpdate", _m_MonoUpdate);
		Utils.RegisterFunc(L, -3, "ExitGame", _m_ExitGame);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 11, 1, 0);
		Utils.RegisterFunc(L, -4, "WorldInitialize", _m_WorldInitialize_xlua_st_);
		Utils.RegisterFunc(L, -4, "BattleStart", _m_BattleStart_xlua_st_);
		Utils.RegisterFunc(L, -4, "BattleDispose", _m_BattleDispose_xlua_st_);
		Utils.RegisterFunc(L, -4, "DispatchEvent", _m_DispatchEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "Transmit", _m_Transmit_xlua_st_);
		Utils.RegisterFunc(L, -4, "GMSetUIShowState", _m_GMSetUIShowState_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetDamageTextState", _m_SetDamageTextState_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetUIRoot", _m_SetUIRoot_xlua_st_);
		Utils.RegisterFunc(L, -4, "Hide", _m_Hide_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHeroIcon", _m_GetHeroIcon_xlua_st_);
		Utils.RegisterFunc(L, -2, "s_damage_text_show", _g_get_s_damage_text_show);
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
				UIManager o = new UIManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.UI.UIManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIManager uIManager = (UIManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<UIManager>.Options>(L, 2))
			{
				Singleton<UIManager>.Options options = (Singleton<UIManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<UIManager>.Options));
				uIManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				uIManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.UI.UIManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterGame(IntPtr L)
	{
		try
		{
			((UIManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WorldInitialize_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.WorldInitialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BattleStart_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.BattleStart();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BattleDispose_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.BattleDispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((UIManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MonoUpdate(IntPtr L)
	{
		try
		{
			((UIManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MonoUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitGame(IntPtr L)
	{
		try
		{
			((UIManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((UIManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EEventType v);
			BaseEventArgs args = (BaseEventArgs)objectTranslator.GetObject(L, 2, typeof(BaseEventArgs));
			UIManager.DispatchEvent(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Transmit_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out ETransmitType v);
			ITransmitArgs args = (ITransmitArgs)objectTranslator.GetObject(L, 2, typeof(ITransmitArgs));
			UIManager.Transmit(v, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GMSetUIShowState_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.GMSetUIShowState(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDamageTextState_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.SetDamageTextState(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUIRoot_xlua_st_(IntPtr L)
	{
		try
		{
			UIManager.SetUIRoot(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Hide_xlua_st_(IntPtr L)
	{
		try
		{
			Transform transform = (Transform)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Transform));
			bool hide = LuaRef.lua_toboolean(L, 2);
			UIManager.Hide(transform, hide);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroIcon_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D heroIcon = UIManager.GetHeroIcon(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, heroIcon);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_s_damage_text_show(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, UIManager.s_damage_text_show);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
