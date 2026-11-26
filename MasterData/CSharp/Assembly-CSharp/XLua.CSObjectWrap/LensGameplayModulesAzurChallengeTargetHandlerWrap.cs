using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurChallengeTargetHandlerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ChallengeTargetHandler);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 8, 1, 0);
		Utils.RegisterFunc(L, -3, "GetAllItem", _m_GetAllItem);
		Utils.RegisterFunc(L, -3, "IsEmpty", _m_IsEmpty);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "AddItem", _m_AddItem);
		Utils.RegisterFunc(L, -3, "RemoveItem", _m_RemoveItem);
		Utils.RegisterFunc(L, -3, "UpdateItemData", _m_UpdateItemData);
		Utils.RegisterFunc(L, -3, "SetResetAction", _m_SetResetAction);
		Utils.RegisterFunc(L, -3, "GetIdByIndex", _m_GetIdByIndex);
		Utils.RegisterFunc(L, -2, "OnReset", _g_get_OnReset);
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
				ChallengeTargetHandler o = new ChallengeTargetHandler();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.ChallengeTargetHandler constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<ChallengeItem> allItem = ((ChallengeTargetHandler)objectTranslator.FastGetCSObj(L, 1)).GetAllItem();
			objectTranslator.Push(L, allItem);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsEmpty(IntPtr L)
	{
		try
		{
			bool value = ((ChallengeTargetHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsEmpty();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((ChallengeTargetHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChallengeTargetHandler challengeTargetHandler = (ChallengeTargetHandler)objectTranslator.FastGetCSObj(L, 1);
			IChallengeItemInitData initData = (IChallengeItemInitData)objectTranslator.GetObject(L, 2, typeof(IChallengeItemInitData));
			int value = challengeTargetHandler.AddItem(initData);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveItem(IntPtr L)
	{
		try
		{
			ChallengeTargetHandler challengeTargetHandler = (ChallengeTargetHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int itemId = LuaRef.xlua_tointeger(L, 2);
			challengeTargetHandler.RemoveItem(itemId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateItemData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChallengeTargetHandler challengeTargetHandler = (ChallengeTargetHandler)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			IChallengeItemUpdateData data = (IChallengeItemUpdateData)objectTranslator.GetObject(L, 3, typeof(IChallengeItemUpdateData));
			challengeTargetHandler.UpdateItemData(id, data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetResetAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChallengeTargetHandler challengeTargetHandler = (ChallengeTargetHandler)objectTranslator.FastGetCSObj(L, 1);
			Action resetAction = objectTranslator.GetDelegate<Action>(L, 2);
			challengeTargetHandler.SetResetAction(resetAction);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIdByIndex(IntPtr L)
	{
		try
		{
			ChallengeTargetHandler challengeTargetHandler = (ChallengeTargetHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int idx = LuaRef.xlua_tointeger(L, 2);
			int idByIndex = challengeTargetHandler.GetIdByIndex(idx);
			LuaRef.xlua_pushinteger(L, idByIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OnReset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChallengeTargetHandler challengeTargetHandler = (ChallengeTargetHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, challengeTargetHandler.OnReset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
