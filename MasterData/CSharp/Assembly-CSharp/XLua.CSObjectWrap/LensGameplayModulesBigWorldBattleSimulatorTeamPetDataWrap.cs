using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldBattleSimulatorTeamPetDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TeamPetData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 6, 6);
		Utils.RegisterFunc(L, -2, "templateId", _g_get_templateId);
		Utils.RegisterFunc(L, -2, "skillList", _g_get_skillList);
		Utils.RegisterFunc(L, -2, "smallSkill", _g_get_smallSkill);
		Utils.RegisterFunc(L, -2, "fpSkill", _g_get_fpSkill);
		Utils.RegisterFunc(L, -2, "rpSkill", _g_get_rpSkill);
		Utils.RegisterFunc(L, -2, "mountPropertySkill", _g_get_mountPropertySkill);
		Utils.RegisterFunc(L, -1, "templateId", _s_set_templateId);
		Utils.RegisterFunc(L, -1, "skillList", _s_set_skillList);
		Utils.RegisterFunc(L, -1, "smallSkill", _s_set_smallSkill);
		Utils.RegisterFunc(L, -1, "fpSkill", _s_set_fpSkill);
		Utils.RegisterFunc(L, -1, "rpSkill", _s_set_rpSkill);
		Utils.RegisterFunc(L, -1, "mountPropertySkill", _s_set_mountPropertySkill);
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
				TeamPetData o = new TeamPetData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BattleSimulator.TeamPetData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_templateId(IntPtr L)
	{
		try
		{
			TeamPetData teamPetData = (TeamPetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, teamPetData.templateId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TeamPetData teamPetData = (TeamPetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, teamPetData.skillList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_smallSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TeamPetData teamPetData = (TeamPetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, teamPetData.smallSkill);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fpSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TeamPetData teamPetData = (TeamPetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, teamPetData.fpSkill);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rpSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TeamPetData teamPetData = (TeamPetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, teamPetData.rpSkill);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountPropertySkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TeamPetData teamPetData = (TeamPetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, teamPetData.mountPropertySkill);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_templateId(IntPtr L)
	{
		try
		{
			((TeamPetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).templateId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TeamPetData)objectTranslator.FastGetCSObj(L, 1)).skillList = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_smallSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TeamPetData)objectTranslator.FastGetCSObj(L, 1)).smallSkill = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fpSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TeamPetData)objectTranslator.FastGetCSObj(L, 1)).fpSkill = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rpSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TeamPetData)objectTranslator.FastGetCSObj(L, 1)).rpSkill = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountPropertySkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TeamPetData)objectTranslator.FastGetCSObj(L, 1)).mountPropertySkill = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
