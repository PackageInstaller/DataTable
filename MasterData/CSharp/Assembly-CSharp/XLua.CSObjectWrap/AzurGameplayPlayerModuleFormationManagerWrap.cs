using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleFormationManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(FormationManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 46, 1, 0);
		Utils.RegisterFunc(L, -3, "GetCurrentControlHeroLv", _m_GetCurrentControlHeroLv);
		Utils.RegisterFunc(L, -3, "GetFormationMaxLv", _m_GetFormationMaxLv);
		Utils.RegisterFunc(L, -3, "GetCurFormationType", _m_GetCurFormationType);
		Utils.RegisterFunc(L, -3, "GetFormationIsTemporary", _m_GetFormationIsTemporary);
		Utils.RegisterFunc(L, -3, "TempDispatchSwitchToFormation", _m_TempDispatchSwitchToFormation);
		Utils.RegisterFunc(L, -3, "ReqChangeFormationPosData", _m_ReqChangeFormationPosData);
		Utils.RegisterFunc(L, -3, "ReqChangeCurFormation", _m_ReqChangeCurFormation);
		Utils.RegisterFunc(L, -3, "ReqQuickFormation", _m_ReqQuickFormation);
		Utils.RegisterFunc(L, -3, "ReqChangeFormationMainControl", _m_ReqChangeFormationMainControl);
		Utils.RegisterFunc(L, -3, "ReqChangeFormationName", _m_ReqChangeFormationName);
		Utils.RegisterFunc(L, -3, "SyncMyPlayerFormationData", _m_SyncMyPlayerFormationData);
		Utils.RegisterFunc(L, -3, "GetFormationGroupByType", _m_GetFormationGroupByType);
		Utils.RegisterFunc(L, -3, "GetFormation", _m_GetFormation);
		Utils.RegisterFunc(L, -3, "GetFormationHeroCount", _m_GetFormationHeroCount);
		Utils.RegisterFunc(L, -3, "GetHeroPlaceInFormation", _m_GetHeroPlaceInFormation);
		Utils.RegisterFunc(L, -3, "GetPetPlaceInFormation", _m_GetPetPlaceInFormation);
		Utils.RegisterFunc(L, -3, "GetPetByFormationPosIndex", _m_GetPetByFormationPosIndex);
		Utils.RegisterFunc(L, -3, "GetHeroByFormationPosIndex", _m_GetHeroByFormationPosIndex);
		Utils.RegisterFunc(L, -3, "GetHeroIndexByConfigIdx", _m_GetHeroIndexByConfigIdx);
		Utils.RegisterFunc(L, -3, "GetUsingTeamIndex", _m_GetUsingTeamIndex);
		Utils.RegisterFunc(L, -3, "GetFormationPosData", _m_GetFormationPosData);
		Utils.RegisterFunc(L, -3, "GetIsTrailFormation", _m_GetIsTrailFormation);
		Utils.RegisterFunc(L, -3, "CheckIsFullFormation", _m_CheckIsFullFormation);
		Utils.RegisterFunc(L, -3, "GetCurTeamValidHeroes", _m_GetCurTeamValidHeroes);
		Utils.RegisterFunc(L, -3, "GetAllPosData", _m_GetAllPosData);
		Utils.RegisterFunc(L, -3, "GetFormationName", _m_GetFormationName);
		Utils.RegisterFunc(L, -3, "GetHeroPlaceInTeamLua", _m_GetHeroPlaceInTeamLua);
		Utils.RegisterFunc(L, -3, "GetPetPlaceInTeamLua", _m_GetPetPlaceInTeamLua);
		Utils.RegisterFunc(L, -3, "GetAverageHeroLevelOfCurFormation", _m_GetAverageHeroLevelOfCurFormation);
		Utils.RegisterFunc(L, -3, "GetFormationHeroHp", _m_GetFormationHeroHp);
		Utils.RegisterFunc(L, -3, "DoAutoQuickFormation", _m_DoAutoQuickFormation);
		Utils.RegisterFunc(L, -3, "RegisterFormationEvent", _m_RegisterFormationEvent);
		Utils.RegisterFunc(L, -3, "UnregisterFormationEvent", _m_UnregisterFormationEvent);
		Utils.RegisterFunc(L, -3, "InsertTemporaryFormation", _m_InsertTemporaryFormation);
		Utils.RegisterFunc(L, -3, "ChangeTemporaryFormation", _m_ChangeTemporaryFormation);
		Utils.RegisterFunc(L, -3, "ClearAllTemporaryFormations", _m_ClearAllTemporaryFormations);
		Utils.RegisterFunc(L, -3, "RemoveCurrentTemporaryFormation", _m_RemoveCurrentTemporaryFormation);
		Utils.RegisterFunc(L, -3, "RemoveTemporaryFormation", _m_RemoveTemporaryFormation);
		Utils.RegisterFunc(L, -3, "RefreshCurrentFormation", _m_RefreshCurrentFormation);
		Utils.RegisterFunc(L, -3, "GetCurrentFormation", _m_GetCurrentFormation);
		Utils.RegisterFunc(L, -3, "AddNewFormation", _m_AddNewFormation);
		Utils.RegisterFunc(L, -2, "nowExecuteId", _g_get_nowExecuteId);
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
				FormationManager o = new FormationManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentControlHeroLv(IntPtr L)
	{
		try
		{
			int currentControlHeroLv = ((FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentControlHeroLv();
			LuaRef.xlua_pushinteger(L, currentControlHeroLv);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFormationMaxLv(IntPtr L)
	{
		try
		{
			int formationMaxLv = ((FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetFormationMaxLv();
			LuaRef.xlua_pushinteger(L, formationMaxLv);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurFormationType(IntPtr L)
	{
		try
		{
			uint curFormationType = ((FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurFormationType();
			LuaRef.xlua_pushuint(L, curFormationType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFormationIsTemporary(IntPtr L)
	{
		try
		{
			bool formationIsTemporary = ((FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetFormationIsTemporary();
			LuaRef.lua_pushboolean(L, formationIsTemporary);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TempDispatchSwitchToFormation(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isForce = LuaRef.lua_toboolean(L, 2);
				formationManager.TempDispatchSwitchToFormation(isForce);
				return 0;
			}
			if (num == 1)
			{
				formationManager.TempDispatchSwitchToFormation();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationManager.TempDispatchSwitchToFormation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangeFormationPosData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			uint formationType = LuaRef.xlua_touint(L, 2);
			uint formationIndex = LuaRef.xlua_touint(L, 3);
			LuaTable posData = (LuaTable)objectTranslator.GetObject(L, 4, typeof(LuaTable));
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 5);
			formationManager.ReqChangeFormationPosData(formationType, formationIndex, posData, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangeCurFormation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			uint formationType = LuaRef.xlua_touint(L, 2);
			uint formationIndex = LuaRef.xlua_touint(L, 3);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
			formationManager.ReqChangeCurFormation(formationType, formationIndex, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqQuickFormation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			uint formationType = LuaRef.xlua_touint(L, 2);
			uint formationIndex = LuaRef.xlua_touint(L, 3);
			LuaTable wearPets = (LuaTable)objectTranslator.GetObject(L, 4, typeof(LuaTable));
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 5);
			formationManager.ReqQuickFormation(formationType, formationIndex, wearPets, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangeFormationMainControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isuint64(L, 3)) && objectTranslator.Assignable<OnNetMsgCallback>(L, 4))
			{
				uint formationType = LuaRef.xlua_touint(L, 2);
				ulong mainControlGuid = LuaRef.lua_touint64(L, 3);
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
				formationManager.ReqChangeFormationMainControl(formationType, mainControlGuid, callback);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isuint64(L, 3)))
			{
				uint formationType2 = LuaRef.xlua_touint(L, 2);
				ulong mainControlGuid2 = LuaRef.lua_touint64(L, 3);
				formationManager.ReqChangeFormationMainControl(formationType2, mainControlGuid2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationManager.ReqChangeFormationMainControl!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangeFormationName(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			uint formationType = LuaRef.xlua_touint(L, 2);
			uint formationIndex = LuaRef.xlua_touint(L, 3);
			string name = Lua.lua_tostring(L, 4);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 5);
			formationManager.ReqChangeFormationName(formationType, formationIndex, name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncMyPlayerFormationData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			List<GroupManager> data = (List<GroupManager>)objectTranslator.GetObject(L, 2, typeof(List<GroupManager>));
			formationManager.SyncMyPlayerFormationData(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFormationGroupByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			uint formationType = LuaRef.xlua_touint(L, 2);
			FormationGroup formationGroupByType = formationManager.GetFormationGroupByType(formationType);
			objectTranslator.Push(L, formationGroupByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFormation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint formationType = LuaRef.xlua_touint(L, 2);
				Formation formation = formationManager.GetFormation(formationType);
				objectTranslator.Push(L, formation);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint formationType2 = LuaRef.xlua_touint(L, 2);
				uint formationIndex = LuaRef.xlua_touint(L, 3);
				Formation formation2 = formationManager.GetFormation(formationType2, formationIndex);
				objectTranslator.Push(L, formation2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationManager.GetFormation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFormationHeroCount(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint formationType = LuaRef.xlua_touint(L, 2);
				int formationHeroCount = formationManager.GetFormationHeroCount(formationType);
				LuaRef.xlua_pushinteger(L, formationHeroCount);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint formationType2 = LuaRef.xlua_touint(L, 2);
				uint formationIndex = LuaRef.xlua_touint(L, 3);
				int formationHeroCount2 = formationManager.GetFormationHeroCount(formationType2, formationIndex);
				LuaRef.xlua_pushinteger(L, formationHeroCount2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationManager.GetFormationHeroCount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroPlaceInFormation(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong heroGuid = LuaRef.lua_touint64(L, 2);
				int heroPlaceInFormation = formationManager.GetHeroPlaceInFormation(heroGuid);
				LuaRef.xlua_pushinteger(L, heroPlaceInFormation);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) || LuaRef.lua_isuint64(L, 4)))
			{
				uint formationType = LuaRef.xlua_touint(L, 2);
				uint formationIndex = LuaRef.xlua_touint(L, 3);
				ulong heroGuid2 = LuaRef.lua_touint64(L, 4);
				int heroPlaceInFormation2 = formationManager.GetHeroPlaceInFormation(formationType, formationIndex, heroGuid2);
				LuaRef.xlua_pushinteger(L, heroPlaceInFormation2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationManager.GetHeroPlaceInFormation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetPlaceInFormation(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint formationType = LuaRef.xlua_touint(L, 2);
			uint formationIndex = LuaRef.xlua_touint(L, 3);
			ulong petGuid = LuaRef.lua_touint64(L, 4);
			int petPlaceInFormation = formationManager.GetPetPlaceInFormation(formationType, formationIndex, petGuid);
			LuaRef.xlua_pushinteger(L, petPlaceInFormation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetByFormationPosIndex(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint formationType = LuaRef.xlua_touint(L, 2);
			uint formationIndex = LuaRef.xlua_touint(L, 3);
			int posIndex = LuaRef.xlua_tointeger(L, 4);
			ulong petByFormationPosIndex = formationManager.GetPetByFormationPosIndex(formationType, formationIndex, posIndex);
			LuaRef.lua_pushuint64(L, petByFormationPosIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroByFormationPosIndex(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int posIndex = LuaRef.xlua_tointeger(L, 2);
			ulong heroByFormationPosIndex = formationManager.GetHeroByFormationPosIndex(posIndex);
			LuaRef.lua_pushuint64(L, heroByFormationPosIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroIndexByConfigIdx(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int configId = LuaRef.xlua_tointeger(L, 2);
			int heroIndexByConfigIdx = formationManager.GetHeroIndexByConfigIdx(configId);
			LuaRef.xlua_pushinteger(L, heroIndexByConfigIdx);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUsingTeamIndex(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint formationType = LuaRef.xlua_touint(L, 2);
			uint usingTeamIndex = formationManager.GetUsingTeamIndex(formationType);
			LuaRef.xlua_pushuint(L, usingTeamIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFormationPosData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint formationType = LuaRef.xlua_touint(L, 2);
				uint formationIndex = LuaRef.xlua_touint(L, 3);
				List<ulong> formationPosData = formationManager.GetFormationPosData(formationType, formationIndex);
				objectTranslator.Push(L, formationPosData);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint formationType2 = LuaRef.xlua_touint(L, 2);
				List<ulong> formationPosData2 = formationManager.GetFormationPosData(formationType2);
				objectTranslator.Push(L, formationPosData2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationManager.GetFormationPosData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsTrailFormation(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint formationType = LuaRef.xlua_touint(L, 2);
			bool isTrailFormation = formationManager.GetIsTrailFormation(formationType);
			LuaRef.lua_pushboolean(L, isTrailFormation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsFullFormation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<uint?>(L, 2))
			{
				objectTranslator.Get(L, 2, out uint? v);
				bool value = formationManager.CheckIsFullFormation(v);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = formationManager.CheckIsFullFormation();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationManager.CheckIsFullFormation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurTeamValidHeroes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			uint formationType = LuaRef.xlua_touint(L, 2);
			List<ulong> curTeamValidHeroes = formationManager.GetCurTeamValidHeroes(formationType);
			objectTranslator.Push(L, curTeamValidHeroes);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllPosData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint formationType = LuaRef.xlua_touint(L, 2);
				uint formationIndex = LuaRef.xlua_touint(L, 3);
				List<FormationPosData> allPosData = formationManager.GetAllPosData(formationType, formationIndex);
				objectTranslator.Push(L, allPosData);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint formationType2 = LuaRef.xlua_touint(L, 2);
				List<FormationPosData> allPosData2 = formationManager.GetAllPosData(formationType2);
				objectTranslator.Push(L, allPosData2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationManager.GetAllPosData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFormationName(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint formationType = LuaRef.xlua_touint(L, 2);
				uint formationIndex = LuaRef.xlua_touint(L, 3);
				string formationName = formationManager.GetFormationName(formationType, formationIndex);
				Lua.lua_pushstring(L, formationName);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint formationType2 = LuaRef.xlua_touint(L, 2);
				string formationName2 = formationManager.GetFormationName(formationType2);
				Lua.lua_pushstring(L, formationName2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationManager.GetFormationName!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroPlaceInTeamLua(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint formationType = LuaRef.xlua_touint(L, 2);
			uint formationIndex = LuaRef.xlua_touint(L, 3);
			ulong heroGuid = LuaRef.lua_touint64(L, 4);
			int heroPlaceInTeamLua = formationManager.GetHeroPlaceInTeamLua(formationType, formationIndex, heroGuid);
			LuaRef.xlua_pushinteger(L, heroPlaceInTeamLua);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetPlaceInTeamLua(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint formationType = LuaRef.xlua_touint(L, 2);
			uint formationIndex = LuaRef.xlua_touint(L, 3);
			ulong petGuid = LuaRef.lua_touint64(L, 4);
			int petPlaceInTeamLua = formationManager.GetPetPlaceInTeamLua(formationType, formationIndex, petGuid);
			LuaRef.xlua_pushinteger(L, petPlaceInTeamLua);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAverageHeroLevelOfCurFormation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<uint?>(L, 2))
			{
				objectTranslator.Get(L, 2, out uint? v);
				float averageHeroLevelOfCurFormation = formationManager.GetAverageHeroLevelOfCurFormation(v);
				LuaRef.lua_pushnumber(L, averageHeroLevelOfCurFormation);
				return 1;
			}
			if (num == 1)
			{
				float averageHeroLevelOfCurFormation2 = formationManager.GetAverageHeroLevelOfCurFormation();
				LuaRef.lua_pushnumber(L, averageHeroLevelOfCurFormation2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationManager.GetAverageHeroLevelOfCurFormation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFormationHeroHp(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			float formationHeroHp = formationManager.GetFormationHeroHp(heroGuid);
			LuaRef.lua_pushnumber(L, formationHeroHp);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoAutoQuickFormation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			List<FormationPosData> selectPosData = (List<FormationPosData>)objectTranslator.GetObject(L, 2, typeof(List<FormationPosData>));
			formationManager.DoAutoQuickFormation(selectPosData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterFormationEvent(IntPtr L)
	{
		try
		{
			((FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RegisterFormationEvent();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterFormationEvent(IntPtr L)
	{
		try
		{
			((FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnregisterFormationEvent();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InsertTemporaryFormation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<TemporaryFormation>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				TemporaryFormation tempFormation = (TemporaryFormation)objectTranslator.GetObject(L, 2, typeof(TemporaryFormation));
				int value = formationManager.InsertTemporaryFormation(tempFormation);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<TemporaryFormation>(L, 2))
			{
				TemporaryFormation tempFormation2 = (TemporaryFormation)objectTranslator.GetObject(L, 2, typeof(TemporaryFormation));
				int value2 = formationManager.InsertTemporaryFormation(tempFormation2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationManager.InsertTemporaryFormation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeTemporaryFormation(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sId = LuaRef.xlua_tointeger(L, 2);
			formationManager.ChangeTemporaryFormation(sId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllTemporaryFormations(IntPtr L)
	{
		try
		{
			((FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAllTemporaryFormations();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveCurrentTemporaryFormation(IntPtr L)
	{
		try
		{
			((FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveCurrentTemporaryFormation();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveTemporaryFormation(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int sId = LuaRef.xlua_tointeger(L, 2);
			formationManager.RemoveTemporaryFormation(sId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshCurrentFormation(IntPtr L)
	{
		try
		{
			((FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshCurrentFormation();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentFormation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TemporaryFormation currentFormation = ((FormationManager)objectTranslator.FastGetCSObj(L, 1)).GetCurrentFormation();
			objectTranslator.Push(L, currentFormation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddNewFormation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FormationManager formationManager = (FormationManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<OnNetMsgCallback>(L, 3))
			{
				int trialsId = LuaRef.xlua_tointeger(L, 2);
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
				int value = formationManager.AddNewFormation(trialsId, callback);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int trialsId2 = LuaRef.xlua_tointeger(L, 2);
				int value2 = formationManager.AddNewFormation(trialsId2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.FormationManager.AddNewFormation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nowExecuteId(IntPtr L)
	{
		try
		{
			FormationManager formationManager = (FormationManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, formationManager.nowExecuteId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
