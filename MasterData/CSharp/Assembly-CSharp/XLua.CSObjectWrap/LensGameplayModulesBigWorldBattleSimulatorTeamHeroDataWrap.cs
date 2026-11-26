using System;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldBattleSimulatorTeamHeroDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TeamHeroData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 3, 3);
		Utils.RegisterFunc(L, -2, "templateId", _g_get_templateId);
		Utils.RegisterFunc(L, -2, "grade", _g_get_grade);
		Utils.RegisterFunc(L, -2, "teamPetData", _g_get_teamPetData);
		Utils.RegisterFunc(L, -1, "templateId", _s_set_templateId);
		Utils.RegisterFunc(L, -1, "grade", _s_set_grade);
		Utils.RegisterFunc(L, -1, "teamPetData", _s_set_teamPetData);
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
				TeamHeroData o = new TeamHeroData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BattleSimulator.TeamHeroData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_templateId(IntPtr L)
	{
		try
		{
			TeamHeroData teamHeroData = (TeamHeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, teamHeroData.templateId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_grade(IntPtr L)
	{
		try
		{
			TeamHeroData teamHeroData = (TeamHeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, teamHeroData.grade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_teamPetData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TeamHeroData teamHeroData = (TeamHeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, teamHeroData.teamPetData);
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
			((TeamHeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).templateId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_grade(IntPtr L)
	{
		try
		{
			((TeamHeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).grade = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_teamPetData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TeamHeroData)objectTranslator.FastGetCSObj(L, 1)).teamPetData = (TeamPetData)objectTranslator.GetObject(L, 2, typeof(TeamPetData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
