using System;
using System.Collections.Generic;
using Lens.Gameplay.World;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayWorldLAnimationEffectShowWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LAnimationEffectShow);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 1, 1);
		Utils.RegisterFunc(L, -3, "Open", _m_Open);
		Utils.RegisterFunc(L, -3, "Close", _m_Close);
		Utils.RegisterFunc(L, -2, "animEffectList", _g_get_animEffectList);
		Utils.RegisterFunc(L, -1, "animEffectList", _s_set_animEffectList);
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
				LAnimationEffectShow o = new LAnimationEffectShow();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.LAnimationEffectShow constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Open(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LAnimationEffectShow lAnimationEffectShow = (LAnimationEffectShow)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				lAnimationEffectShow.Open(callback);
				return 0;
			}
			if (num == 1)
			{
				lAnimationEffectShow.Open();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.LAnimationEffectShow.Open!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Close(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LAnimationEffectShow lAnimationEffectShow = (LAnimationEffectShow)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				lAnimationEffectShow.Close(callback);
				return 0;
			}
			if (num == 1)
			{
				lAnimationEffectShow.Close();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.LAnimationEffectShow.Close!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animEffectList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LAnimationEffectShow lAnimationEffectShow = (LAnimationEffectShow)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lAnimationEffectShow.animEffectList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_animEffectList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LAnimationEffectShow)objectTranslator.FastGetCSObj(L, 1)).animEffectList = (List<StaticEffectAnimation>)objectTranslator.GetObject(L, 2, typeof(List<StaticEffectAnimation>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
