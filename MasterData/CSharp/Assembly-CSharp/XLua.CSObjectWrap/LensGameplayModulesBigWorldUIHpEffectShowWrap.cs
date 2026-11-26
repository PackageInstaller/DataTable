using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldUIHpEffectShowWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HpEffectShow);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 15, 15);
		Utils.RegisterFunc(L, -3, "InitHp", _m_InitHp);
		Utils.RegisterFunc(L, -3, "SetMainColor", _m_SetMainColor);
		Utils.RegisterFunc(L, -3, "SetCatchIconData", _m_SetCatchIconData);
		Utils.RegisterFunc(L, -3, "SetHp", _m_SetHp);
		Utils.RegisterFunc(L, -3, "SetHpData", _m_SetHpData);
		Utils.RegisterFunc(L, -3, "UpdateCatchData", _m_UpdateCatchData);
		Utils.RegisterFunc(L, -2, "useMaterialMode", _g_get_useMaterialMode);
		Utils.RegisterFunc(L, -2, "healthBarImage", _g_get_healthBarImage);
		Utils.RegisterFunc(L, -2, "animLength", _g_get_animLength);
		Utils.RegisterFunc(L, -2, "overrideColor", _g_get_overrideColor);
		Utils.RegisterFunc(L, -2, "IncreaseColor", _g_get_IncreaseColor);
		Utils.RegisterFunc(L, -2, "DecreaseColor", _g_get_DecreaseColor);
		Utils.RegisterFunc(L, -2, "HurtAnim", _g_get_HurtAnim);
		Utils.RegisterFunc(L, -2, "HurtAnimResetName", _g_get_HurtAnimResetName);
		Utils.RegisterFunc(L, -2, "fxTF", _g_get_fxTF);
		Utils.RegisterFunc(L, -2, "cover", _g_get_cover);
		Utils.RegisterFunc(L, -2, "catchIcon", _g_get_catchIcon);
		Utils.RegisterFunc(L, -2, "CatchAnimation", _g_get_CatchAnimation);
		Utils.RegisterFunc(L, -2, "preCatchIcon", _g_get_preCatchIcon);
		Utils.RegisterFunc(L, -1, "useMaterialMode", _s_set_useMaterialMode);
		Utils.RegisterFunc(L, -1, "healthBarImage", _s_set_healthBarImage);
		Utils.RegisterFunc(L, -1, "animLength", _s_set_animLength);
		Utils.RegisterFunc(L, -1, "overrideColor", _s_set_overrideColor);
		Utils.RegisterFunc(L, -1, "IncreaseColor", _s_set_IncreaseColor);
		Utils.RegisterFunc(L, -1, "DecreaseColor", _s_set_DecreaseColor);
		Utils.RegisterFunc(L, -1, "HurtAnim", _s_set_HurtAnim);
		Utils.RegisterFunc(L, -1, "HurtAnimResetName", _s_set_HurtAnimResetName);
		Utils.RegisterFunc(L, -1, "fxTF", _s_set_fxTF);
		Utils.RegisterFunc(L, -1, "cover", _s_set_cover);
		Utils.RegisterFunc(L, -1, "catchIcon", _s_set_catchIcon);
		Utils.RegisterFunc(L, -1, "CatchAnimation", _s_set_CatchAnimation);
		Utils.RegisterFunc(L, -1, "preCatchIcon", _s_set_preCatchIcon);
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
				HpEffectShow o = new HpEffectShow();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.UI.HpEffectShow constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitHp(IntPtr L)
	{
		try
		{
			HpEffectShow hpEffectShow = (HpEffectShow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float hp = (float)LuaRef.lua_tonumber(L, 2);
			hpEffectShow.InitHp(hp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMainColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HpEffectShow hpEffectShow = (HpEffectShow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			hpEffectShow.SetMainColor(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCatchIconData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HpEffectShow hpEffectShow = (HpEffectShow)objectTranslator.FastGetCSObj(L, 1);
			AliveData catchIconData = (AliveData)objectTranslator.GetObject(L, 2, typeof(AliveData));
			hpEffectShow.SetCatchIconData(catchIconData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHp(IntPtr L)
	{
		try
		{
			HpEffectShow hpEffectShow = (HpEffectShow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float hp = (float)LuaRef.lua_tonumber(L, 2);
			hpEffectShow.SetHp(hp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHpData(IntPtr L)
	{
		try
		{
			HpEffectShow hpEffectShow = (HpEffectShow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int hpData = LuaRef.xlua_tointeger(L, 2);
			hpEffectShow.SetHpData(hpData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateCatchData(IntPtr L)
	{
		try
		{
			HpEffectShow hpEffectShow = (HpEffectShow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int curHp = LuaRef.xlua_tointeger(L, 2);
			int catchHp = LuaRef.xlua_tointeger(L, 3);
			hpEffectShow.UpdateCatchData(curHp, catchHp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useMaterialMode(IntPtr L)
	{
		try
		{
			HpEffectShow hpEffectShow = (HpEffectShow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, hpEffectShow.useMaterialMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_healthBarImage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HpEffectShow hpEffectShow = (HpEffectShow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, hpEffectShow.healthBarImage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animLength(IntPtr L)
	{
		try
		{
			HpEffectShow hpEffectShow = (HpEffectShow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, hpEffectShow.animLength);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_overrideColor(IntPtr L)
	{
		try
		{
			HpEffectShow hpEffectShow = (HpEffectShow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, hpEffectShow.overrideColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IncreaseColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HpEffectShow hpEffectShow = (HpEffectShow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, hpEffectShow.IncreaseColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DecreaseColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HpEffectShow hpEffectShow = (HpEffectShow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, hpEffectShow.DecreaseColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HurtAnim(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HpEffectShow hpEffectShow = (HpEffectShow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, hpEffectShow.HurtAnim);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HurtAnimResetName(IntPtr L)
	{
		try
		{
			HpEffectShow hpEffectShow = (HpEffectShow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, hpEffectShow.HurtAnimResetName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fxTF(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HpEffectShow hpEffectShow = (HpEffectShow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, hpEffectShow.fxTF);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cover(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HpEffectShow hpEffectShow = (HpEffectShow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, hpEffectShow.cover);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_catchIcon(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HpEffectShow hpEffectShow = (HpEffectShow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, hpEffectShow.catchIcon);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CatchAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HpEffectShow hpEffectShow = (HpEffectShow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, hpEffectShow.CatchAnimation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_preCatchIcon(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HpEffectShow hpEffectShow = (HpEffectShow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, hpEffectShow.preCatchIcon);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useMaterialMode(IntPtr L)
	{
		try
		{
			((HpEffectShow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useMaterialMode = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_healthBarImage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HpEffectShow)objectTranslator.FastGetCSObj(L, 1)).healthBarImage = (Graphic)objectTranslator.GetObject(L, 2, typeof(Graphic));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_animLength(IntPtr L)
	{
		try
		{
			((HpEffectShow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).animLength = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_overrideColor(IntPtr L)
	{
		try
		{
			((HpEffectShow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).overrideColor = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IncreaseColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HpEffectShow hpEffectShow = (HpEffectShow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			hpEffectShow.IncreaseColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DecreaseColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HpEffectShow hpEffectShow = (HpEffectShow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			hpEffectShow.DecreaseColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_HurtAnim(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HpEffectShow)objectTranslator.FastGetCSObj(L, 1)).HurtAnim = (Animation)objectTranslator.GetObject(L, 2, typeof(Animation));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_HurtAnimResetName(IntPtr L)
	{
		try
		{
			((HpEffectShow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HurtAnimResetName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fxTF(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HpEffectShow)objectTranslator.FastGetCSObj(L, 1)).fxTF = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cover(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HpEffectShow)objectTranslator.FastGetCSObj(L, 1)).cover = (Image)objectTranslator.GetObject(L, 2, typeof(Image));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_catchIcon(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HpEffectShow)objectTranslator.FastGetCSObj(L, 1)).catchIcon = (Image)objectTranslator.GetObject(L, 2, typeof(Image));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CatchAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HpEffectShow)objectTranslator.FastGetCSObj(L, 1)).CatchAnimation = (Animation)objectTranslator.GetObject(L, 2, typeof(Animation));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_preCatchIcon(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HpEffectShow)objectTranslator.FastGetCSObj(L, 1)).preCatchIcon = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
