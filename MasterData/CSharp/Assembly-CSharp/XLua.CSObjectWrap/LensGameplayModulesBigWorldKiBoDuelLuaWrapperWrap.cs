using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldKiBoDuelLuaWrapperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(KiBoDuelLuaWrapper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 23, 0, 0);
		Utils.RegisterFunc(L, -4, "SetCurrentLevel", _m_SetCurrentLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInKiBoDuel", _m_IsInKiBoDuel_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsSummonPosValid", _m_IsSummonPosValid_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCurrentLevelBuff", _m_SetCurrentLevelBuff_xlua_st_);
		Utils.RegisterFunc(L, -4, "KiBoSummonStart", _m_KiBoSummonStart_xlua_st_);
		Utils.RegisterFunc(L, -4, "KiBoDragSummonStart", _m_KiBoDragSummonStart_xlua_st_);
		Utils.RegisterFunc(L, -4, "KiBoSummonCancel", _m_KiBoSummonCancel_xlua_st_);
		Utils.RegisterFunc(L, -4, "KiBoSummonConfirm", _m_KiBoSummonConfirm_xlua_st_);
		Utils.RegisterFunc(L, -4, "RingKiboFirstDebugSummon", _m_RingKiboFirstDebugSummon_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDuelData", _m_GetDuelData_xlua_st_);
		Utils.RegisterFunc(L, -4, "RestartDuel", _m_RestartDuel_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllEntityData", _m_GetAllEntityData_xlua_st_);
		Utils.RegisterFunc(L, -4, "EnterKiBoVersusCommonSkill", _m_EnterKiBoVersusCommonSkill_xlua_st_);
		Utils.RegisterFunc(L, -4, "OutKiBoVersusCommonSkill", _m_OutKiBoVersusCommonSkill_xlua_st_);
		Utils.RegisterFunc(L, -4, "DoKiBoVersusCommonSkill1", _m_DoKiBoVersusCommonSkill1_xlua_st_);
		Utils.RegisterFunc(L, -4, "DoKiBoVersusCommonSkill2", _m_DoKiBoVersusCommonSkill2_xlua_st_);
		Utils.RegisterFunc(L, -4, "CanSummon", _m_CanSummon_xlua_st_);
		Utils.RegisterFunc(L, -4, "CanSkill", _m_CanSkill_xlua_st_);
		Utils.RegisterFunc(L, -4, "EndKiboDuel", _m_EndKiboDuel_xlua_st_);
		Utils.RegisterFunc(L, -4, "SwitchBirdView", _m_SwitchBirdView_xlua_st_);
		Utils.RegisterFunc(L, -4, "ResumeKiboDuel", _m_ResumeKiboDuel_xlua_st_);
		Utils.RegisterFunc(L, -4, "ToNextAreaLevelUp", _m_ToNextAreaLevelUp_xlua_st_);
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
				KiBoDuelLuaWrapper o = new KiBoDuelLuaWrapper();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.KiBoDuelLuaWrapper constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurrentLevel_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.SetCurrentLevel(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInKiBoDuel_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = KiBoDuelLuaWrapper.IsInKiBoDuel();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSummonPosValid_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = KiBoDuelLuaWrapper.IsSummonPosValid();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurrentLevelBuff_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.SetCurrentLevelBuff((List<int>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<int>)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_KiBoSummonStart_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.KiBoSummonStart(LuaRef.lua_touint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_KiBoDragSummonStart_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				ulong guid = LuaRef.lua_touint64(L, 1);
				int pointerId = LuaRef.xlua_tointeger(L, 2);
				KiBoDuelLuaWrapper.KiBoDragSummonStart(guid, pointerId);
				return 0;
			}
			if (num == 1 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)))
			{
				KiBoDuelLuaWrapper.KiBoDragSummonStart(LuaRef.lua_touint64(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.KiBoDuelLuaWrapper.KiBoDragSummonStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_KiBoSummonCancel_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.KiBoSummonCancel();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_KiBoSummonConfirm_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.KiBoSummonConfirm();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RingKiboFirstDebugSummon_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.RingKiboFirstDebugSummon();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDuelData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			KiBoDuelData duelData = KiBoDuelLuaWrapper.GetDuelData();
			objectTranslator.Push(L, duelData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RestartDuel_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.RestartDuel();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllEntityData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<KiBoDuelLuaWrapper.KiBoEntityData> allEntityData = KiBoDuelLuaWrapper.GetAllEntityData();
			objectTranslator.Push(L, allEntityData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterKiBoVersusCommonSkill_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.EnterKiBoVersusCommonSkill(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OutKiBoVersusCommonSkill_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.OutKiBoVersusCommonSkill();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoKiBoVersusCommonSkill1_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.DoKiBoVersusCommonSkill1();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoKiBoVersusCommonSkill2_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.DoKiBoVersusCommonSkill2();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanSummon_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = KiBoDuelLuaWrapper.CanSummon();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanSkill_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = KiBoDuelLuaWrapper.CanSkill();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EndKiboDuel_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.EndKiboDuel(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchBirdView_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.SwitchBirdView();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResumeKiboDuel_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.ResumeKiboDuel(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToNextAreaLevelUp_xlua_st_(IntPtr L)
	{
		try
		{
			KiBoDuelLuaWrapper.ToNextAreaLevelUp();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
