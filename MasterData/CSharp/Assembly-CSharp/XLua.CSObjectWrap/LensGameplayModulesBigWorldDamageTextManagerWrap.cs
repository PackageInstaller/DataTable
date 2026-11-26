using System;
using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldDamageTextManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DamageTextManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "ExitGame", _m_ExitGame);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 11, 5, 5);
		Utils.RegisterFunc(L, -4, "GetTextColorType", _m_GetTextColorType_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnReceiveDamage", _m_OnReceiveDamage_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnElementEffect", _m_OnElementEffect_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnDodgeTextEffect", _m_OnDodgeTextEffect_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnReceiveHeal", _m_OnReceiveHeal_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnImmue", _m_OnImmue_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetDamageTextScale", _m_SetDamageTextScale_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetDamageTextEnable", _m_SetDamageTextEnable_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBakeConfig", _m_GetBakeConfig_xlua_st_);
		Utils.RegisterFunc(L, -2, "damageTextDatas", _g_get_damageTextDatas);
		Utils.RegisterFunc(L, -2, "spacingCompensations", _g_get_spacingCompensations);
		Utils.RegisterFunc(L, -2, "stackEventHandler", _g_get_stackEventHandler);
		Utils.RegisterFunc(L, -2, "enableDamageText", _g_get_enableDamageText);
		Utils.RegisterFunc(L, -2, "gmBlockDamageText", _g_get_gmBlockDamageText);
		Utils.RegisterFunc(L, -1, "damageTextDatas", _s_set_damageTextDatas);
		Utils.RegisterFunc(L, -1, "spacingCompensations", _s_set_spacingCompensations);
		Utils.RegisterFunc(L, -1, "stackEventHandler", _s_set_stackEventHandler);
		Utils.RegisterFunc(L, -1, "enableDamageText", _s_set_enableDamageText);
		Utils.RegisterFunc(L, -1, "gmBlockDamageText", _s_set_gmBlockDamageText);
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
				DamageTextManager o = new DamageTextManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.DamageTextManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DamageTextManager damageTextManager = (DamageTextManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<DamageTextManager>.Options>(L, 2))
			{
				Singleton<DamageTextManager>.Options options = (Singleton<DamageTextManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<DamageTextManager>.Options));
				damageTextManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				damageTextManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.DamageTextManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitGame(IntPtr L)
	{
		try
		{
			((DamageTextManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTextColorType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out DamageTextData v);
			ETextColorType eTextColorType = DamageTextManager.GetTextColorType(isweak_: LuaRef.lua_toboolean(L, 2), data: v);
			objectTranslator.Push(L, eTextColorType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReceiveDamage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData attacker = (AliveData)objectTranslator.GetObject(L, 1, typeof(AliveData));
			AliveData unitData = (AliveData)objectTranslator.GetObject(L, 2, typeof(AliveData));
			float damage = (float)LuaRef.lua_tonumber(L, 3);
			objectTranslator.Get(L, 4, out Vector3 val);
			int elementId = LuaRef.xlua_tointeger(L, 5);
			bool isCritical = LuaRef.lua_toboolean(L, 6);
			float restraintValue = (float)LuaRef.lua_tonumber(L, 7);
			DamageTextManager.OnReceiveDamage(attacker, unitData, damage, val, elementId, isCritical, restraintValue);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnElementEffect_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<AliveData>(L, 1) && objectTranslator.Assignable<List<int>>(L, 2))
			{
				AliveData execute = (AliveData)objectTranslator.GetObject(L, 1, typeof(AliveData));
				List<int> tags = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
				DamageTextManager.OnElementEffect(execute, tags);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<AliveData>(L, 1) && objectTranslator.Assignable<ElementEffectType>(L, 2))
			{
				AliveData execute2 = (AliveData)objectTranslator.GetObject(L, 1, typeof(AliveData));
				objectTranslator.Get(L, 2, out ElementEffectType v);
				DamageTextManager.OnElementEffect(execute2, v);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.DamageTextManager.OnElementEffect!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDodgeTextEffect_xlua_st_(IntPtr L)
	{
		try
		{
			DamageTextManager.OnDodgeTextEffect((AliveData)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(AliveData)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReceiveHeal_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData source = (AliveData)objectTranslator.GetObject(L, 1, typeof(AliveData));
			EntityHandle unit = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			objectTranslator.Get(L, 3, out MyFloat v);
			DamageTextManager.OnReceiveHeal(source, unit, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnImmue_xlua_st_(IntPtr L)
	{
		try
		{
			DamageTextManager.OnImmue((EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDamageTextScale_xlua_st_(IntPtr L)
	{
		try
		{
			DamageTextManager.SetDamageTextScale(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDamageTextEnable_xlua_st_(IntPtr L)
	{
		try
		{
			DamageTextManager.SetDamageTextEnable(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBakeConfig_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DamageTextAnimationRuntimeBakedConfig bakeConfig = DamageTextManager.GetBakeConfig(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, bakeConfig);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_damageTextDatas(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, DamageTextManager.damageTextDatas);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_spacingCompensations(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, DamageTextManager.spacingCompensations);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stackEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, DamageTextManager.stackEventHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enableDamageText(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, DamageTextManager.enableDamageText);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gmBlockDamageText(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, DamageTextManager.gmBlockDamageText);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_damageTextDatas(IntPtr L)
	{
		try
		{
			DamageTextManager.damageTextDatas = (List<DamageTextData>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<DamageTextData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_spacingCompensations(IntPtr L)
	{
		try
		{
			DamageTextManager.spacingCompensations = (List<SpacingCompensation>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<SpacingCompensation>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stackEventHandler(IntPtr L)
	{
		try
		{
			DamageTextManager.stackEventHandler = (EventListHandler<EntityHandle, int, int, bool>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EventListHandler<EntityHandle, int, int, bool>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enableDamageText(IntPtr L)
	{
		try
		{
			DamageTextManager.enableDamageText = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_gmBlockDamageText(IntPtr L)
	{
		try
		{
			DamageTextManager.gmBlockDamageText = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
