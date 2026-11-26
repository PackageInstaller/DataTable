using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldPetCatchManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PetCatchManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 49, 0, 0);
		Utils.RegisterFunc(L, -3, "CacheMonsterSuccessRate", _m_CacheMonsterSuccessRate);
		Utils.RegisterFunc(L, -3, "GetCachedMonsterSuccessRate", _m_GetCachedMonsterSuccessRate);
		Utils.RegisterFunc(L, -3, "RegisterPetCatchEventHandler", _m_RegisterPetCatchEventHandler);
		Utils.RegisterFunc(L, -3, "RemovePetCatchEventHandler", _m_RemovePetCatchEventHandler);
		Utils.RegisterFunc(L, -3, "TriggerPetCatchEventHandler", _m_TriggerPetCatchEventHandler);
		Utils.RegisterFunc(L, -3, "ClearPetCatchEventHandler", _m_ClearPetCatchEventHandler);
		Utils.RegisterFunc(L, -3, "ExitSinglePetCatch", _m_ExitSinglePetCatch);
		Utils.RegisterFunc(L, -3, "SingleSendPetCatch", _m_SingleSendPetCatch);
		Utils.RegisterFunc(L, -3, "ExecutePetCatchResultCallBack", _m_ExecutePetCatchResultCallBack);
		Utils.RegisterFunc(L, -3, "GetCurCatchPetGuid", _m_GetCurCatchPetGuid);
		Utils.RegisterFunc(L, -3, "SetBattleCatchBall", _m_SetBattleCatchBall);
		Utils.RegisterFunc(L, -3, "CheckInCatchPerform", _m_CheckInCatchPerform);
		Utils.RegisterFunc(L, -3, "CheckStartCatchInputValid", _m_CheckStartCatchInputValid);
		Utils.RegisterFunc(L, -3, "CloseCatchResultUI", _m_CloseCatchResultUI);
		Utils.RegisterFunc(L, -3, "IsSinglePetCatch", _m_IsSinglePetCatch);
		Utils.RegisterFunc(L, -3, "IsInPetCatchState", _m_IsInPetCatchState);
		Utils.RegisterFunc(L, -3, "IsNestCoopPetCatch", _m_IsNestCoopPetCatch);
		Utils.RegisterFunc(L, -3, "CheckMultipleMainHeroCatchSucc", _m_CheckMultipleMainHeroCatchSucc);
		Utils.RegisterFunc(L, -3, "RefreshReconnect", _m_RefreshReconnect);
		Utils.RegisterFunc(L, -3, "OnSelectMonsterStart", _m_OnSelectMonsterStart);
		Utils.RegisterFunc(L, -3, "OnSelectMonsterEnd", _m_OnSelectMonsterEnd);
		Utils.RegisterFunc(L, -3, "GetCanCatchMonsterList", _m_GetCanCatchMonsterList);
		Utils.RegisterFunc(L, -3, "GetSelectMonsterList", _m_GetSelectMonsterList);
		Utils.RegisterFunc(L, -3, "GetCanCatchMonstersCount", _m_GetCanCatchMonstersCount);
		Utils.RegisterFunc(L, -3, "GetCatchCurSelectIndex", _m_GetCatchCurSelectIndex);
		Utils.RegisterFunc(L, -3, "ClearCanCatchMonster", _m_ClearCanCatchMonster);
		Utils.RegisterFunc(L, -3, "GetCatchMonsterIndex", _m_GetCatchMonsterIndex);
		Utils.RegisterFunc(L, -3, "SelectMonsterIsRage", _m_SelectMonsterIsRage);
		Utils.RegisterFunc(L, -3, "LevelCanMatch", _m_LevelCanMatch);
		Utils.RegisterFunc(L, -3, "GetSelectedMonsterCatchableType", _m_GetSelectedMonsterCatchableType);
		Utils.RegisterFunc(L, -3, "IsInScreen", _m_IsInScreen);
		Utils.RegisterFunc(L, -3, "SwitchMonsterHud", _m_SwitchMonsterHud);
		Utils.RegisterFunc(L, -3, "LeftSelect", _m_LeftSelect);
		Utils.RegisterFunc(L, -3, "RightSelect", _m_RightSelect);
		Utils.RegisterFunc(L, -3, "GetLeftIndex", _m_GetLeftIndex);
		Utils.RegisterFunc(L, -3, "GetRightIndex", _m_GetRightIndex);
		Utils.RegisterFunc(L, -3, "SelectMonster", _m_SelectMonster);
		Utils.RegisterFunc(L, -3, "SelectMonsterIdx", _m_SelectMonsterIdx);
		Utils.RegisterFunc(L, -3, "SetPetCatchSelectNull", _m_SetPetCatchSelectNull);
		Utils.RegisterFunc(L, -3, "AddCanCatchMonster", _m_AddCanCatchMonster);
		Utils.RegisterFunc(L, -3, "RemoveCanCatchMonster", _m_RemoveCanCatchMonster);
		Utils.RegisterFunc(L, -3, "CanMonsterBeCatch", _m_CanMonsterBeCatch);
		Utils.RegisterFunc(L, -3, "SortLeftAndRight", _m_SortLeftAndRight);
		Utils.RegisterFunc(L, -3, "GetLeftMonsterList", _m_GetLeftMonsterList);
		Utils.RegisterFunc(L, -3, "GetRightMonsterList", _m_GetRightMonsterList);
		Utils.RegisterFunc(L, -3, "SetMonsterBreakCatch", _m_SetMonsterBreakCatch);
		Utils.RegisterFunc(L, -3, "GetPetCatchLevelSuppress", _m_GetPetCatchLevelSuppress);
		Utils.RegisterFunc(L, -3, "GetPetCatchLevelIsSuppressed", _m_GetPetCatchLevelIsSuppressed);
		Utils.RegisterFunc(L, -3, "GetPetCatchAnnoy", _m_GetPetCatchAnnoy);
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
				PetCatchManager o = new PetCatchManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CacheMonsterSuccessRate(IntPtr L)
	{
		try
		{
			PetCatchManager petCatchManager = (PetCatchManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int monsterEntityId = LuaRef.xlua_tointeger(L, 2);
			float successRate = (float)LuaRef.lua_tonumber(L, 3);
			petCatchManager.CacheMonsterSuccessRate(monsterEntityId, successRate);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCachedMonsterSuccessRate(IntPtr L)
	{
		try
		{
			PetCatchManager petCatchManager = (PetCatchManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int monsterEntityId = LuaRef.xlua_tointeger(L, 2);
			float cachedMonsterSuccessRate = petCatchManager.GetCachedMonsterSuccessRate(monsterEntityId);
			LuaRef.lua_pushnumber(L, cachedMonsterSuccessRate);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterPetCatchEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			Action<EntityHandle, EPetCatchEventType, EPetCatchTimelineEventType> action = objectTranslator.GetDelegate<Action<EntityHandle, EPetCatchEventType, EPetCatchTimelineEventType>>(L, 2);
			petCatchManager.RegisterPetCatchEventHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePetCatchEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			Action<EntityHandle, EPetCatchEventType, EPetCatchTimelineEventType> action = objectTranslator.GetDelegate<Action<EntityHandle, EPetCatchEventType, EPetCatchTimelineEventType>>(L, 2);
			petCatchManager.RemovePetCatchEventHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TriggerPetCatchEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			objectTranslator.Get(L, 3, out EPetCatchEventType v);
			objectTranslator.Get(L, 4, out EPetCatchTimelineEventType v2);
			petCatchManager.TriggerPetCatchEventHandler(entity, v, v2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearPetCatchEventHandler(IntPtr L)
	{
		try
		{
			((PetCatchManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearPetCatchEventHandler();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitSinglePetCatch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				petCatchManager.ExitSinglePetCatch(controllingEntity);
				return 0;
			}
			if (num == 1)
			{
				petCatchManager.ExitSinglePetCatch();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.ExitSinglePetCatch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SingleSendPetCatch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<OnNetMsgCallback>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3))
			{
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				petCatchManager.SingleSendPetCatch(callback, controllingEntity);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<OnNetMsgCallback>(L, 2))
			{
				OnNetMsgCallback callback2 = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
				petCatchManager.SingleSendPetCatch(callback2);
				return 0;
			}
			if (num == 1)
			{
				petCatchManager.SingleSendPetCatch();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.SingleSendPetCatch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExecutePetCatchResultCallBack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			petCatchManager.ExecutePetCatchResultCallBack(controllingEntity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurCatchPetGuid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				ulong curCatchPetGuid = petCatchManager.GetCurCatchPetGuid(controllingEntity);
				LuaRef.lua_pushuint64(L, curCatchPetGuid);
				return 1;
			}
			if (num == 1)
			{
				ulong curCatchPetGuid2 = petCatchManager.GetCurCatchPetGuid();
				LuaRef.lua_pushuint64(L, curCatchPetGuid2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.GetCurCatchPetGuid!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBattleCatchBall(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4))
			{
				int ballType = LuaRef.xlua_tointeger(L, 2);
				uint ballId = LuaRef.xlua_touint(L, 3);
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				petCatchManager.SetBattleCatchBall(ballType, ballId, controllingEntity);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int ballType2 = LuaRef.xlua_tointeger(L, 2);
				uint ballId2 = LuaRef.xlua_touint(L, 3);
				petCatchManager.SetBattleCatchBall(ballType2, ballId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.SetBattleCatchBall!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckInCatchPerform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool value = petCatchManager.CheckInCatchPerform(controllingEntity);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = petCatchManager.CheckInCatchPerform();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.CheckInCatchPerform!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckStartCatchInputValid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool value = petCatchManager.CheckStartCatchInputValid(controllingEntity);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = petCatchManager.CheckStartCatchInputValid();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.CheckStartCatchInputValid!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloseCatchResultUI(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				petCatchManager.CloseCatchResultUI(controllingEntity);
				return 0;
			}
			if (num == 1)
			{
				petCatchManager.CloseCatchResultUI();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.CloseCatchResultUI!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSinglePetCatch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool value = petCatchManager.IsSinglePetCatch(controllingEntity);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = petCatchManager.IsSinglePetCatch();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.IsSinglePetCatch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInPetCatchState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool value = petCatchManager.IsInPetCatchState(controllingEntity);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = petCatchManager.IsInPetCatchState();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.IsInPetCatchState!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNestCoopPetCatch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool value = petCatchManager.IsNestCoopPetCatch(controllingEntity);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = petCatchManager.IsNestCoopPetCatch();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.IsNestCoopPetCatch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMultipleMainHeroCatchSucc(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool value = petCatchManager.CheckMultipleMainHeroCatchSucc(controllingEntity);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = petCatchManager.CheckMultipleMainHeroCatchSucc();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.CheckMultipleMainHeroCatchSucc!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshReconnect(IntPtr L)
	{
		try
		{
			((PetCatchManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshReconnect();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSelectMonsterStart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				petCatchManager.OnSelectMonsterStart(controllingEntity);
				return 0;
			}
			if (num == 1)
			{
				petCatchManager.OnSelectMonsterStart();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.OnSelectMonsterStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSelectMonsterEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				petCatchManager.OnSelectMonsterEnd(controllingEntity);
				return 0;
			}
			if (num == 1)
			{
				petCatchManager.OnSelectMonsterEnd();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.OnSelectMonsterEnd!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCanCatchMonsterList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				List<EntityHandle> canCatchMonsterList = petCatchManager.GetCanCatchMonsterList(controllingEntity);
				objectTranslator.Push(L, canCatchMonsterList);
				return 1;
			}
			if (num == 1)
			{
				List<EntityHandle> canCatchMonsterList2 = petCatchManager.GetCanCatchMonsterList();
				objectTranslator.Push(L, canCatchMonsterList2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.GetCanCatchMonsterList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSelectMonsterList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				List<EntityHandle> selectMonsterList = petCatchManager.GetSelectMonsterList(controllingEntity);
				objectTranslator.Push(L, selectMonsterList);
				return 1;
			}
			if (num == 1)
			{
				List<EntityHandle> selectMonsterList2 = petCatchManager.GetSelectMonsterList();
				objectTranslator.Push(L, selectMonsterList2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.GetSelectMonsterList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCanCatchMonstersCount(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				int canCatchMonstersCount = petCatchManager.GetCanCatchMonstersCount(controllingEntity);
				LuaRef.xlua_pushinteger(L, canCatchMonstersCount);
				return 1;
			}
			if (num == 1)
			{
				int canCatchMonstersCount2 = petCatchManager.GetCanCatchMonstersCount();
				LuaRef.xlua_pushinteger(L, canCatchMonstersCount2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.GetCanCatchMonstersCount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCatchCurSelectIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				int catchCurSelectIndex = petCatchManager.GetCatchCurSelectIndex(controllingEntity);
				LuaRef.xlua_pushinteger(L, catchCurSelectIndex);
				return 1;
			}
			if (num == 1)
			{
				int catchCurSelectIndex2 = petCatchManager.GetCatchCurSelectIndex();
				LuaRef.xlua_pushinteger(L, catchCurSelectIndex2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.GetCatchCurSelectIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearCanCatchMonster(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				petCatchManager.ClearCanCatchMonster(controllingEntity);
				return 0;
			}
			if (num == 1)
			{
				petCatchManager.ClearCanCatchMonster();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.ClearCanCatchMonster!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCatchMonsterIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3))
			{
				EntityHandle monsterEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				int catchMonsterIndex = petCatchManager.GetCatchMonsterIndex(monsterEntity, controllingEntity);
				LuaRef.xlua_pushinteger(L, catchMonsterIndex);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle monsterEntity2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				int catchMonsterIndex2 = petCatchManager.GetCatchMonsterIndex(monsterEntity2);
				LuaRef.xlua_pushinteger(L, catchMonsterIndex2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.GetCatchMonsterIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SelectMonsterIsRage(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool value = petCatchManager.SelectMonsterIsRage(controllingEntity);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = petCatchManager.SelectMonsterIsRage();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.SelectMonsterIsRage!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LevelCanMatch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3))
			{
				EntityHandle monsterHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				bool value = petCatchManager.LevelCanMatch(monsterHandle, controllingEntity);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle monsterHandle2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool value2 = petCatchManager.LevelCanMatch(monsterHandle2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.LevelCanMatch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSelectedMonsterCatchableType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				MonsterData.ECatchType selectedMonsterCatchableType = petCatchManager.GetSelectedMonsterCatchableType(controllingEntity);
				objectTranslator.Push(L, selectedMonsterCatchableType);
				return 1;
			}
			if (num == 1)
			{
				MonsterData.ECatchType selectedMonsterCatchableType2 = petCatchManager.GetSelectedMonsterCatchableType();
				objectTranslator.Push(L, selectedMonsterCatchableType2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.GetSelectedMonsterCatchableType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInScreen(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3))
			{
				EntityHandle monsterEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				bool value = petCatchManager.IsInScreen(monsterEntity, controllingEntity);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle monsterEntity2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool value2 = petCatchManager.IsInScreen(monsterEntity2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.IsInScreen!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchMonsterHud(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3))
			{
				bool show = LuaRef.lua_toboolean(L, 2);
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				petCatchManager.SwitchMonsterHud(show, controllingEntity);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool show2 = LuaRef.lua_toboolean(L, 2);
				petCatchManager.SwitchMonsterHud(show2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.SwitchMonsterHud!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LeftSelect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				petCatchManager.LeftSelect(controllingEntity);
				return 0;
			}
			if (num == 1)
			{
				petCatchManager.LeftSelect();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.LeftSelect!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RightSelect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				petCatchManager.RightSelect(controllingEntity);
				return 0;
			}
			if (num == 1)
			{
				petCatchManager.RightSelect();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.RightSelect!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLeftIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				int leftIndex = petCatchManager.GetLeftIndex(controllingEntity);
				LuaRef.xlua_pushinteger(L, leftIndex);
				return 1;
			}
			if (num == 1)
			{
				int leftIndex2 = petCatchManager.GetLeftIndex();
				LuaRef.xlua_pushinteger(L, leftIndex2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.GetLeftIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRightIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				int rightIndex = petCatchManager.GetRightIndex(controllingEntity);
				LuaRef.xlua_pushinteger(L, rightIndex);
				return 1;
			}
			if (num == 1)
			{
				int rightIndex2 = petCatchManager.GetRightIndex();
				LuaRef.xlua_pushinteger(L, rightIndex2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.GetRightIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SelectMonster(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4))
			{
				EntityHandle monsterEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool cameraLock = LuaRef.lua_toboolean(L, 3);
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				petCatchManager.SelectMonster(monsterEntity, cameraLock, controllingEntity);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				EntityHandle monsterEntity2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool cameraLock2 = LuaRef.lua_toboolean(L, 3);
				petCatchManager.SelectMonster(monsterEntity2, cameraLock2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle monsterEntity3 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				petCatchManager.SelectMonster(monsterEntity3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.SelectMonster!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SelectMonsterIdx(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				bool cameraLock = LuaRef.lua_toboolean(L, 3);
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				petCatchManager.SelectMonsterIdx(index, cameraLock, controllingEntity);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int index2 = LuaRef.xlua_tointeger(L, 2);
				bool cameraLock2 = LuaRef.lua_toboolean(L, 3);
				petCatchManager.SelectMonsterIdx(index2, cameraLock2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index3 = LuaRef.xlua_tointeger(L, 2);
				petCatchManager.SelectMonsterIdx(index3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.SelectMonsterIdx!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPetCatchSelectNull(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle petCatchSelectNull = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				petCatchManager.SetPetCatchSelectNull(petCatchSelectNull);
				return 0;
			}
			if (num == 1)
			{
				petCatchManager.SetPetCatchSelectNull();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.SetPetCatchSelectNull!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddCanCatchMonster(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3))
			{
				EntityHandle monsterEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				petCatchManager.AddCanCatchMonster(monsterEntity, controllingEntity);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle monsterEntity2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				petCatchManager.AddCanCatchMonster(monsterEntity2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.AddCanCatchMonster!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveCanCatchMonster(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3))
			{
				EntityHandle monsterEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				petCatchManager.RemoveCanCatchMonster(monsterEntity, controllingEntity);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle monsterEntity2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				petCatchManager.RemoveCanCatchMonster(monsterEntity2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.RemoveCanCatchMonster!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanMonsterBeCatch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3))
			{
				EntityHandle monster = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				bool value = petCatchManager.CanMonsterBeCatch(monster, controllingEntity);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle monster2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool value2 = petCatchManager.CanMonsterBeCatch(monster2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.CanMonsterBeCatch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SortLeftAndRight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				petCatchManager.SortLeftAndRight(controllingEntity);
				return 0;
			}
			if (num == 1)
			{
				petCatchManager.SortLeftAndRight();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.SortLeftAndRight!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLeftMonsterList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				List<EntityHandle> leftMonsterList = petCatchManager.GetLeftMonsterList(controllingEntity);
				objectTranslator.Push(L, leftMonsterList);
				return 1;
			}
			if (num == 1)
			{
				List<EntityHandle> leftMonsterList2 = petCatchManager.GetLeftMonsterList();
				objectTranslator.Push(L, leftMonsterList2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.GetLeftMonsterList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRightMonsterList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				List<EntityHandle> rightMonsterList = petCatchManager.GetRightMonsterList(controllingEntity);
				objectTranslator.Push(L, rightMonsterList);
				return 1;
			}
			if (num == 1)
			{
				List<EntityHandle> rightMonsterList2 = petCatchManager.GetRightMonsterList();
				objectTranslator.Push(L, rightMonsterList2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.GetRightMonsterList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMonsterBreakCatch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3))
			{
				EntityHandle monsterEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				EntityHandle controllingEntity = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				petCatchManager.SetMonsterBreakCatch(monsterEntity, controllingEntity);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle monsterEntity2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				petCatchManager.SetMonsterBreakCatch(monsterEntity2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetCatchManager.SetMonsterBreakCatch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetCatchLevelSuppress(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int monsterLevel = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out EMonsterType v);
			float petCatchLevelSuppress = petCatchManager.GetPetCatchLevelSuppress(monsterLevel, v);
			LuaRef.lua_pushnumber(L, petCatchLevelSuppress);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetCatchLevelIsSuppressed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int monsterLevel = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out EMonsterType v);
			bool petCatchLevelIsSuppressed = petCatchManager.GetPetCatchLevelIsSuppressed(monsterLevel, v);
			LuaRef.lua_pushboolean(L, petCatchLevelIsSuppressed);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetCatchAnnoy(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchManager petCatchManager = (PetCatchManager)objectTranslator.FastGetCSObj(L, 1);
			int monsterLevel = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out EMonsterType v);
			bool petCatchAnnoy = petCatchManager.GetPetCatchAnnoy(monsterLevel, v);
			LuaRef.lua_pushboolean(L, petCatchAnnoy);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
