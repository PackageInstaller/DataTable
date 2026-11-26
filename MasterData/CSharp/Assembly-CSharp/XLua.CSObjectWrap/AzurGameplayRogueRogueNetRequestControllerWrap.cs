using System;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Rogue;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayRogueRogueNetRequestControllerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(RogueNetRequestController);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 20, 0, 0);
		Utils.RegisterFunc(L, -3, "OnCreate", _m_OnCreate);
		Utils.RegisterFunc(L, -3, "OnDispose", _m_OnDispose);
		Utils.RegisterFunc(L, -3, "ReqEnterRoom", _m_ReqEnterRoom);
		Utils.RegisterFunc(L, -3, "ReqSelectCarpDragon", _m_ReqSelectCarpDragon);
		Utils.RegisterFunc(L, -3, "ReqLikeEventSelect", _m_ReqLikeEventSelect);
		Utils.RegisterFunc(L, -3, "ReqLikeEventTriggerNext", _m_ReqLikeEventTriggerNext);
		Utils.RegisterFunc(L, -3, "ReqRogueLikeShopInfo", _m_ReqRogueLikeShopInfo);
		Utils.RegisterFunc(L, -3, "ReqRogueLikeBuy", _m_ReqRogueLikeBuy);
		Utils.RegisterFunc(L, -3, "ReqRogueChallengeAgain", _m_ReqRogueChallengeAgain);
		Utils.RegisterFunc(L, -3, "ReqRogueLikeRoomRestart", _m_ReqRogueLikeRoomRestart);
		Utils.RegisterFunc(L, -3, "ReqRogueQuit", _m_ReqRogueQuit);
		Utils.RegisterFunc(L, -3, "ReqRogueBoxGet", _m_ReqRogueBoxGet);
		Utils.RegisterFunc(L, -3, "ReqRogueRefreshSelection", _m_ReqRogueRefreshSelection);
		Utils.RegisterFunc(L, -3, "ReqCreateRogue", _m_ReqCreateRogue);
		Utils.RegisterFunc(L, -3, "OneClickToClaimRogueRewards", _m_OneClickToClaimRogueRewards);
		Utils.RegisterFunc(L, -3, "OnClaimSingleReward", _m_OnClaimSingleReward);
		Utils.RegisterFunc(L, -3, "ReqTeamInfo", _m_ReqTeamInfo);
		Utils.RegisterFunc(L, -3, "ReqSaveTeamInfo", _m_ReqSaveTeamInfo);
		Utils.RegisterFunc(L, -3, "ReqActiveRogueSkill", _m_ReqActiveRogueSkill);
		Utils.RegisterFunc(L, -3, "ReqResetRogueSkill", _m_ReqResetRogueSkill);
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
				RogueNetRequestController o = new RogueNetRequestController();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Rogue.RogueNetRequestController constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCreate(IntPtr L)
	{
		try
		{
			((RogueNetRequestController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnCreate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDispose(IntPtr L)
	{
		try
		{
			((RogueNetRequestController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqEnterRoom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<OnNetMsgCallback>(L, 3))
			{
				uint roomGuid = LuaRef.xlua_touint(L, 2);
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
				rogueNetRequestController.ReqEnterRoom(roomGuid, callback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint roomGuid2 = LuaRef.xlua_touint(L, 2);
				rogueNetRequestController.ReqEnterRoom(roomGuid2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Rogue.RogueNetRequestController.ReqEnterRoom!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqSelectCarpDragon(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<OnNetMsgCallback>(L, 4))
			{
				uint id = LuaRef.xlua_touint(L, 2);
				uint type = LuaRef.xlua_touint(L, 3);
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
				rogueNetRequestController.ReqSelectCarpDragon(id, type, callback);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint id2 = LuaRef.xlua_touint(L, 2);
				uint type2 = LuaRef.xlua_touint(L, 3);
				rogueNetRequestController.ReqSelectCarpDragon(id2, type2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Rogue.RogueNetRequestController.ReqSelectCarpDragon!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqLikeEventSelect(IntPtr L)
	{
		try
		{
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint gatherId = LuaRef.xlua_touint(L, 2);
			uint eventId = LuaRef.xlua_touint(L, 3);
			rogueNetRequestController.ReqLikeEventSelect(gatherId, eventId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqLikeEventTriggerNext(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<OnNetMsgCallback>(L, 3))
			{
				int eventId = LuaRef.xlua_tointeger(L, 2);
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
				rogueNetRequestController.ReqLikeEventTriggerNext(eventId, callback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int eventId2 = LuaRef.xlua_tointeger(L, 2);
				rogueNetRequestController.ReqLikeEventTriggerNext(eventId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Rogue.RogueNetRequestController.ReqLikeEventTriggerNext!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRogueLikeShopInfo(IntPtr L)
	{
		try
		{
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint npcid = LuaRef.xlua_touint(L, 2);
			uint npcGuid = LuaRef.xlua_touint(L, 3);
			rogueNetRequestController.ReqRogueLikeShopInfo(npcid, npcGuid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRogueLikeBuy(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)objectTranslator.FastGetCSObj(L, 1);
			uint id = LuaRef.xlua_touint(L, 2);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			rogueNetRequestController.ReqRogueLikeBuy(id, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRogueChallengeAgain(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<OnNetMsgCallback>(L, 2))
			{
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
				rogueNetRequestController.ReqRogueChallengeAgain(callback);
				return 0;
			}
			if (num == 1)
			{
				rogueNetRequestController.ReqRogueChallengeAgain();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Rogue.RogueNetRequestController.ReqRogueChallengeAgain!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRogueLikeRoomRestart(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<OnNetMsgCallback>(L, 2))
			{
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
				rogueNetRequestController.ReqRogueLikeRoomRestart(callback);
				return 0;
			}
			if (num == 1)
			{
				rogueNetRequestController.ReqRogueLikeRoomRestart();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Rogue.RogueNetRequestController.ReqRogueLikeRoomRestart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRogueQuit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<OnNetMsgCallback>(L, 2))
			{
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
				rogueNetRequestController.ReqRogueQuit(callback);
				return 0;
			}
			if (num == 1)
			{
				rogueNetRequestController.ReqRogueQuit();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Rogue.RogueNetRequestController.ReqRogueQuit!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRogueBoxGet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<OnNetMsgCallback>(L, 3))
			{
				uint chestId = LuaRef.xlua_touint(L, 2);
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
				rogueNetRequestController.ReqRogueBoxGet(chestId, callback);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint chestId2 = LuaRef.xlua_touint(L, 2);
				rogueNetRequestController.ReqRogueBoxGet(chestId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Rogue.RogueNetRequestController.ReqRogueBoxGet!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqRogueRefreshSelection(IntPtr L)
	{
		try
		{
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				uint type = LuaRef.xlua_touint(L, 2);
				uint npcId = LuaRef.xlua_touint(L, 3);
				uint npcGuid = LuaRef.xlua_touint(L, 4);
				rogueNetRequestController.ReqRogueRefreshSelection(type, npcId, npcGuid);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint type2 = LuaRef.xlua_touint(L, 2);
				uint npcId2 = LuaRef.xlua_touint(L, 3);
				rogueNetRequestController.ReqRogueRefreshSelection(type2, npcId2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				uint type3 = LuaRef.xlua_touint(L, 2);
				rogueNetRequestController.ReqRogueRefreshSelection(type3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Rogue.RogueNetRequestController.ReqRogueRefreshSelection!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqCreateRogue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)objectTranslator.FastGetCSObj(L, 1);
			uint levelID = LuaRef.xlua_touint(L, 2);
			LuaTable format = (LuaTable)objectTranslator.GetObject(L, 3, typeof(LuaTable));
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
			rogueNetRequestController.ReqCreateRogue(levelID, format, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OneClickToClaimRogueRewards(IntPtr L)
	{
		try
		{
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint type = LuaRef.xlua_touint(L, 2);
			rogueNetRequestController.OneClickToClaimRogueRewards(type);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnClaimSingleReward(IntPtr L)
	{
		try
		{
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint id = LuaRef.xlua_touint(L, 2);
			rogueNetRequestController.OnClaimSingleReward(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqTeamInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)objectTranslator.FastGetCSObj(L, 1);
			Action<LuaTable> callback = objectTranslator.GetDelegate<Action<LuaTable>>(L, 2);
			rogueNetRequestController.ReqTeamInfo(callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqSaveTeamInfo(IntPtr L)
	{
		try
		{
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong mainControl = LuaRef.lua_touint64(L, 2);
			ulong heroId_ = LuaRef.lua_touint64(L, 3);
			ulong petId_ = LuaRef.lua_touint64(L, 4);
			ulong heroId_2 = LuaRef.lua_touint64(L, 5);
			ulong petId_2 = LuaRef.lua_touint64(L, 6);
			ulong heroId_3 = LuaRef.lua_touint64(L, 7);
			ulong petId_3 = LuaRef.lua_touint64(L, 8);
			rogueNetRequestController.ReqSaveTeamInfo(mainControl, heroId_, petId_, heroId_2, petId_2, heroId_3, petId_3);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqActiveRogueSkill(IntPtr L)
	{
		try
		{
			RogueNetRequestController rogueNetRequestController = (RogueNetRequestController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int skillId = LuaRef.xlua_tointeger(L, 2);
			rogueNetRequestController.ReqActiveRogueSkill(skillId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqResetRogueSkill(IntPtr L)
	{
		try
		{
			((RogueNetRequestController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReqResetRogueSkill();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
