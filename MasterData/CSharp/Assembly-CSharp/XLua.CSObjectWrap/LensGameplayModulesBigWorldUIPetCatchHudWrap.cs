using System;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldUIPetCatchHudWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PetCatchHud);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 39, 39);
		Utils.RegisterFunc(L, -3, "OnSwitchState", _m_OnSwitchState);
		Utils.RegisterFunc(L, -3, "SetTargetMonster", _m_SetTargetMonster);
		Utils.RegisterFunc(L, -2, "anim_hud_open", _g_get_anim_hud_open);
		Utils.RegisterFunc(L, -2, "anim_hud_hide", _g_get_anim_hud_hide);
		Utils.RegisterFunc(L, -2, "anim_hud_show", _g_get_anim_hud_show);
		Utils.RegisterFunc(L, -2, "hudAnimation", _g_get_hudAnimation);
		Utils.RegisterFunc(L, -2, "greenbg1", _g_get_greenbg1);
		Utils.RegisterFunc(L, -2, "greenbg2", _g_get_greenbg2);
		Utils.RegisterFunc(L, -2, "yellowbg1", _g_get_yellowbg1);
		Utils.RegisterFunc(L, -2, "yellowbg2", _g_get_yellowbg2);
		Utils.RegisterFunc(L, -2, "redbg1", _g_get_redbg1);
		Utils.RegisterFunc(L, -2, "redbg2", _g_get_redbg2);
		Utils.RegisterFunc(L, -2, "bg1", _g_get_bg1);
		Utils.RegisterFunc(L, -2, "bg2", _g_get_bg2);
		Utils.RegisterFunc(L, -2, "switchA", _g_get_switchA);
		Utils.RegisterFunc(L, -2, "switchB", _g_get_switchB);
		Utils.RegisterFunc(L, -2, "switchRoot", _g_get_switchRoot);
		Utils.RegisterFunc(L, -2, "effectGreen", _g_get_effectGreen);
		Utils.RegisterFunc(L, -2, "effectYellow", _g_get_effectYellow);
		Utils.RegisterFunc(L, -2, "effectRed", _g_get_effectRed);
		Utils.RegisterFunc(L, -2, "kuangbao", _g_get_kuangbao);
		Utils.RegisterFunc(L, -2, "xiongshou", _g_get_xiongshou);
		Utils.RegisterFunc(L, -2, "juqing", _g_get_juqing);
		Utils.RegisterFunc(L, -2, "highLevel", _g_get_highLevel);
		Utils.RegisterFunc(L, -2, "special", _g_get_special);
		Utils.RegisterFunc(L, -2, "newObj", _g_get_newObj);
		Utils.RegisterFunc(L, -2, "newObjNor", _g_get_newObjNor);
		Utils.RegisterFunc(L, -2, "newObjReddot", _g_get_newObjReddot);
		Utils.RegisterFunc(L, -2, "hudRoot", _g_get_hudRoot);
		Utils.RegisterFunc(L, -2, "switchAnimation", _g_get_switchAnimation);
		Utils.RegisterFunc(L, -2, "newAnimation", _g_get_newAnimation);
		Utils.RegisterFunc(L, -2, "specialAnimation", _g_get_specialAnimation);
		Utils.RegisterFunc(L, -2, "anim_switch_show", _g_get_anim_switch_show);
		Utils.RegisterFunc(L, -2, "anim_switch_hide", _g_get_anim_switch_hide);
		Utils.RegisterFunc(L, -2, "anim_switch_click", _g_get_anim_switch_click);
		Utils.RegisterFunc(L, -2, "anim_tag_kibo_new_show", _g_get_anim_tag_kibo_new_show);
		Utils.RegisterFunc(L, -2, "anim_tag_kibo_new_fade", _g_get_anim_tag_kibo_new_fade);
		Utils.RegisterFunc(L, -2, "anim_tag_kibo_new_hide", _g_get_anim_tag_kibo_new_hide);
		Utils.RegisterFunc(L, -2, "anim_tag_kibo_special_show", _g_get_anim_tag_kibo_special_show);
		Utils.RegisterFunc(L, -2, "anim_tag_kibo_special_fade", _g_get_anim_tag_kibo_special_fade);
		Utils.RegisterFunc(L, -2, "anim_tag_kibo_special_hide", _g_get_anim_tag_kibo_special_hide);
		Utils.RegisterFunc(L, -1, "anim_hud_open", _s_set_anim_hud_open);
		Utils.RegisterFunc(L, -1, "anim_hud_hide", _s_set_anim_hud_hide);
		Utils.RegisterFunc(L, -1, "anim_hud_show", _s_set_anim_hud_show);
		Utils.RegisterFunc(L, -1, "hudAnimation", _s_set_hudAnimation);
		Utils.RegisterFunc(L, -1, "greenbg1", _s_set_greenbg1);
		Utils.RegisterFunc(L, -1, "greenbg2", _s_set_greenbg2);
		Utils.RegisterFunc(L, -1, "yellowbg1", _s_set_yellowbg1);
		Utils.RegisterFunc(L, -1, "yellowbg2", _s_set_yellowbg2);
		Utils.RegisterFunc(L, -1, "redbg1", _s_set_redbg1);
		Utils.RegisterFunc(L, -1, "redbg2", _s_set_redbg2);
		Utils.RegisterFunc(L, -1, "bg1", _s_set_bg1);
		Utils.RegisterFunc(L, -1, "bg2", _s_set_bg2);
		Utils.RegisterFunc(L, -1, "switchA", _s_set_switchA);
		Utils.RegisterFunc(L, -1, "switchB", _s_set_switchB);
		Utils.RegisterFunc(L, -1, "switchRoot", _s_set_switchRoot);
		Utils.RegisterFunc(L, -1, "effectGreen", _s_set_effectGreen);
		Utils.RegisterFunc(L, -1, "effectYellow", _s_set_effectYellow);
		Utils.RegisterFunc(L, -1, "effectRed", _s_set_effectRed);
		Utils.RegisterFunc(L, -1, "kuangbao", _s_set_kuangbao);
		Utils.RegisterFunc(L, -1, "xiongshou", _s_set_xiongshou);
		Utils.RegisterFunc(L, -1, "juqing", _s_set_juqing);
		Utils.RegisterFunc(L, -1, "highLevel", _s_set_highLevel);
		Utils.RegisterFunc(L, -1, "special", _s_set_special);
		Utils.RegisterFunc(L, -1, "newObj", _s_set_newObj);
		Utils.RegisterFunc(L, -1, "newObjNor", _s_set_newObjNor);
		Utils.RegisterFunc(L, -1, "newObjReddot", _s_set_newObjReddot);
		Utils.RegisterFunc(L, -1, "hudRoot", _s_set_hudRoot);
		Utils.RegisterFunc(L, -1, "switchAnimation", _s_set_switchAnimation);
		Utils.RegisterFunc(L, -1, "newAnimation", _s_set_newAnimation);
		Utils.RegisterFunc(L, -1, "specialAnimation", _s_set_specialAnimation);
		Utils.RegisterFunc(L, -1, "anim_switch_show", _s_set_anim_switch_show);
		Utils.RegisterFunc(L, -1, "anim_switch_hide", _s_set_anim_switch_hide);
		Utils.RegisterFunc(L, -1, "anim_switch_click", _s_set_anim_switch_click);
		Utils.RegisterFunc(L, -1, "anim_tag_kibo_new_show", _s_set_anim_tag_kibo_new_show);
		Utils.RegisterFunc(L, -1, "anim_tag_kibo_new_fade", _s_set_anim_tag_kibo_new_fade);
		Utils.RegisterFunc(L, -1, "anim_tag_kibo_new_hide", _s_set_anim_tag_kibo_new_hide);
		Utils.RegisterFunc(L, -1, "anim_tag_kibo_special_show", _s_set_anim_tag_kibo_special_show);
		Utils.RegisterFunc(L, -1, "anim_tag_kibo_special_fade", _s_set_anim_tag_kibo_special_fade);
		Utils.RegisterFunc(L, -1, "anim_tag_kibo_special_hide", _s_set_anim_tag_kibo_special_hide);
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
				PetCatchHud o = new PetCatchHud();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.UI.PetCatchHud constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSwitchState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PetCatchHud.ESwitchState v);
			petCatchHud.OnSwitchState(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTargetMonster(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle targetMonster = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			petCatchHud.SetTargetMonster(targetMonster);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anim_hud_open(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.anim_hud_open);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anim_hud_hide(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.anim_hud_hide);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anim_hud_show(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.anim_hud_show);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hudAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.hudAnimation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_greenbg1(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.greenbg1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_greenbg2(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.greenbg2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_yellowbg1(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.yellowbg1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_yellowbg2(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.yellowbg2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_redbg1(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.redbg1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_redbg2(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.redbg2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bg1(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.bg1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bg2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.bg2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_switchA(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.switchA);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_switchB(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.switchB);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_switchRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.switchRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_effectGreen(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.effectGreen);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_effectYellow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.effectYellow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_effectRed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.effectRed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kuangbao(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.kuangbao);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_xiongshou(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.xiongshou);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_juqing(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.juqing);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_highLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.highLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_special(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.special);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_newObj(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.newObj);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_newObjNor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.newObjNor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_newObjReddot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.newObjReddot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hudRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.hudRoot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_switchAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.switchAnimation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_newAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.newAnimation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_specialAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchHud petCatchHud = (PetCatchHud)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petCatchHud.specialAnimation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anim_switch_show(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.anim_switch_show);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anim_switch_hide(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.anim_switch_hide);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anim_switch_click(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.anim_switch_click);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anim_tag_kibo_new_show(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.anim_tag_kibo_new_show);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anim_tag_kibo_new_fade(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.anim_tag_kibo_new_fade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anim_tag_kibo_new_hide(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.anim_tag_kibo_new_hide);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anim_tag_kibo_special_show(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.anim_tag_kibo_special_show);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anim_tag_kibo_special_fade(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.anim_tag_kibo_special_fade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_anim_tag_kibo_special_hide(IntPtr L)
	{
		try
		{
			PetCatchHud petCatchHud = (PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petCatchHud.anim_tag_kibo_special_hide);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anim_hud_open(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).anim_hud_open = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anim_hud_hide(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).anim_hud_hide = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anim_hud_show(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).anim_hud_show = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hudAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).hudAnimation = (Animation)objectTranslator.GetObject(L, 2, typeof(Animation));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_greenbg1(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).greenbg1 = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_greenbg2(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).greenbg2 = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_yellowbg1(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).yellowbg1 = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_yellowbg2(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).yellowbg2 = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_redbg1(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).redbg1 = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_redbg2(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).redbg2 = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bg1(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).bg1 = (LImage)objectTranslator.GetObject(L, 2, typeof(LImage));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bg2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).bg2 = (LImage)objectTranslator.GetObject(L, 2, typeof(LImage));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_switchA(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).switchA = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_switchB(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).switchB = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_switchRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).switchRoot = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_effectGreen(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).effectGreen = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_effectYellow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).effectYellow = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_effectRed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).effectRed = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_kuangbao(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).kuangbao = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_xiongshou(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).xiongshou = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_juqing(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).juqing = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_highLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).highLevel = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_special(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).special = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_newObj(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).newObj = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_newObjNor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).newObjNor = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_newObjReddot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).newObjReddot = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hudRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).hudRoot = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_switchAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).switchAnimation = (Animation)objectTranslator.GetObject(L, 2, typeof(Animation));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_newAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).newAnimation = (Animation)objectTranslator.GetObject(L, 2, typeof(Animation));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_specialAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetCatchHud)objectTranslator.FastGetCSObj(L, 1)).specialAnimation = (Animation)objectTranslator.GetObject(L, 2, typeof(Animation));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anim_switch_show(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).anim_switch_show = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anim_switch_hide(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).anim_switch_hide = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anim_switch_click(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).anim_switch_click = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anim_tag_kibo_new_show(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).anim_tag_kibo_new_show = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anim_tag_kibo_new_fade(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).anim_tag_kibo_new_fade = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anim_tag_kibo_new_hide(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).anim_tag_kibo_new_hide = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anim_tag_kibo_special_show(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).anim_tag_kibo_special_show = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anim_tag_kibo_special_fade(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).anim_tag_kibo_special_fade = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_anim_tag_kibo_special_hide(IntPtr L)
	{
		try
		{
			((PetCatchHud)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).anim_tag_kibo_special_hide = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
