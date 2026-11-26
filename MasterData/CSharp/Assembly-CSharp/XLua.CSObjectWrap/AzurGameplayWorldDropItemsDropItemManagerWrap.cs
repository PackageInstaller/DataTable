using System;
using Azur.Gameplay.World.DropItems;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayWorldDropItemsDropItemManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DropItemManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 8, 0, 0);
		Utils.RegisterFunc(L, -3, "DropReward", _m_DropReward);
		Utils.RegisterFunc(L, -3, "DropElementDustReward", _m_DropElementDustReward);
		Utils.RegisterFunc(L, -3, "TryDropElementDustReward", _m_TryDropElementDustReward);
		Utils.RegisterFunc(L, -3, "RecycleHandle", _m_RecycleHandle);
		Utils.RegisterFunc(L, -3, "GetDropItemAsync", _m_GetDropItemAsync);
		Utils.RegisterFunc(L, -3, "DoOneRewardDropEnd", _m_DoOneRewardDropEnd);
		Utils.RegisterFunc(L, -3, "GetDropItemData", _m_GetDropItemData);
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
				DropItemManager o = new DropItemManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.DropItems.DropItemManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DropReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DropItemManager dropItemManager = (DropItemManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 9 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Rewards>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7) && objectTranslator.Assignable<uint[]>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				Rewards rewards = (Rewards)objectTranslator.GetObject(L, 3, typeof(Rewards));
				int dropSourceType = LuaRef.xlua_tointeger(L, 4);
				int dropSourceToolType = LuaRef.xlua_tointeger(L, 5);
				float height = (float)LuaRef.lua_tonumber(L, 6);
				int src = LuaRef.xlua_tointeger(L, 7);
				uint[] dropIds = (uint[])objectTranslator.GetObject(L, 8, typeof(uint[]));
				bool ignoreRewardUI = LuaRef.lua_toboolean(L, 9);
				dropItemManager.DropReward(val, rewards, dropSourceType, dropSourceToolType, height, src, dropIds, ignoreRewardUI);
				return 0;
			}
			if (num == 8 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Rewards>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7) && objectTranslator.Assignable<uint[]>(L, 8))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				Rewards rewards2 = (Rewards)objectTranslator.GetObject(L, 3, typeof(Rewards));
				int dropSourceType2 = LuaRef.xlua_tointeger(L, 4);
				int dropSourceToolType2 = LuaRef.xlua_tointeger(L, 5);
				float height2 = (float)LuaRef.lua_tonumber(L, 6);
				int src2 = LuaRef.xlua_tointeger(L, 7);
				uint[] dropIds2 = (uint[])objectTranslator.GetObject(L, 8, typeof(uint[]));
				dropItemManager.DropReward(val2, rewards2, dropSourceType2, dropSourceToolType2, height2, src2, dropIds2);
				return 0;
			}
			if (num == 7 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Rewards>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				Rewards rewards3 = (Rewards)objectTranslator.GetObject(L, 3, typeof(Rewards));
				int dropSourceType3 = LuaRef.xlua_tointeger(L, 4);
				int dropSourceToolType3 = LuaRef.xlua_tointeger(L, 5);
				float height3 = (float)LuaRef.lua_tonumber(L, 6);
				int src3 = LuaRef.xlua_tointeger(L, 7);
				dropItemManager.DropReward(val3, rewards3, dropSourceType3, dropSourceToolType3, height3, src3);
				return 0;
			}
			if (num == 6 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Rewards>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				objectTranslator.Get(L, 2, out Vector3 val4);
				Rewards rewards4 = (Rewards)objectTranslator.GetObject(L, 3, typeof(Rewards));
				int dropSourceType4 = LuaRef.xlua_tointeger(L, 4);
				int dropSourceToolType4 = LuaRef.xlua_tointeger(L, 5);
				float height4 = (float)LuaRef.lua_tonumber(L, 6);
				dropItemManager.DropReward(val4, rewards4, dropSourceType4, dropSourceToolType4, height4);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Rewards>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val5);
				Rewards rewards5 = (Rewards)objectTranslator.GetObject(L, 3, typeof(Rewards));
				int dropSourceType5 = LuaRef.xlua_tointeger(L, 4);
				int dropSourceToolType5 = LuaRef.xlua_tointeger(L, 5);
				dropItemManager.DropReward(val5, rewards5, dropSourceType5, dropSourceToolType5);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Rewards>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val6);
				Rewards rewards6 = (Rewards)objectTranslator.GetObject(L, 3, typeof(Rewards));
				int dropSourceType6 = LuaRef.xlua_tointeger(L, 4);
				dropItemManager.DropReward(val6, rewards6, dropSourceType6);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Rewards>(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val7);
				Rewards rewards7 = (Rewards)objectTranslator.GetObject(L, 3, typeof(Rewards));
				dropItemManager.DropReward(val7, rewards7);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.DropItems.DropItemManager.DropReward!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DropElementDustReward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DropItemManager dropItemManager = (DropItemManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Rewards>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				Rewards rewards = (Rewards)objectTranslator.GetObject(L, 3, typeof(Rewards));
				int level = LuaRef.xlua_tointeger(L, 4);
				dropItemManager.DropElementDustReward(val, rewards, level);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Rewards>(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				Rewards rewards2 = (Rewards)objectTranslator.GetObject(L, 3, typeof(Rewards));
				dropItemManager.DropElementDustReward(val2, rewards2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.DropItems.DropItemManager.DropElementDustReward!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryDropElementDustReward(IntPtr L)
	{
		try
		{
			((DropItemManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TryDropElementDustReward();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecycleHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DropItemManager dropItemManager = (DropItemManager)objectTranslator.FastGetCSObj(L, 1);
			DropItemHandler handler = (DropItemHandler)objectTranslator.GetObject(L, 2, typeof(DropItemHandler));
			dropItemManager.RecycleHandle(handler);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDropItemAsync(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DropItemManager dropItemManager = (DropItemManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<DropItemData>(L, 3) && objectTranslator.Assignable<Action<uint, GameObject>>(L, 4) && objectTranslator.Assignable<Action<DropItemData>>(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				DropItemData data = (DropItemData)objectTranslator.GetObject(L, 3, typeof(DropItemData));
				Action<uint, GameObject> spawnCallback = objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 4);
				Action<DropItemData> collectCallback = objectTranslator.GetDelegate<Action<DropItemData>>(L, 5);
				dropItemManager.GetDropItemAsync(val, data, spawnCallback, collectCallback);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<DropItemData>(L, 3) && objectTranslator.Assignable<Action<uint, GameObject>>(L, 4))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				DropItemData data2 = (DropItemData)objectTranslator.GetObject(L, 3, typeof(DropItemData));
				Action<uint, GameObject> spawnCallback2 = objectTranslator.GetDelegate<Action<uint, GameObject>>(L, 4);
				dropItemManager.GetDropItemAsync(val2, data2, spawnCallback2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<DropItemData>(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val3);
				DropItemData data3 = (DropItemData)objectTranslator.GetObject(L, 3, typeof(DropItemData));
				dropItemManager.GetDropItemAsync(val3, data3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.DropItems.DropItemManager.GetDropItemAsync!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoOneRewardDropEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DropItemManager dropItemManager = (DropItemManager)objectTranslator.FastGetCSObj(L, 1);
			DropItemData data = (DropItemData)objectTranslator.GetObject(L, 2, typeof(DropItemData));
			dropItemManager.DoOneRewardDropEnd(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDropItemData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DropItemManager dropItemManager = (DropItemManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<CommonItem>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<uint[]>(L, 4))
			{
				CommonItem reward = (CommonItem)objectTranslator.GetObject(L, 2, typeof(CommonItem));
				float height = (float)LuaRef.lua_tonumber(L, 3);
				uint[] dropIds = (uint[])objectTranslator.GetObject(L, 4, typeof(uint[]));
				DropItemData dropItemData = dropItemManager.GetDropItemData(reward, height, dropIds);
				objectTranslator.Push(L, dropItemData);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<CommonItem>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				CommonItem reward2 = (CommonItem)objectTranslator.GetObject(L, 2, typeof(CommonItem));
				float height2 = (float)LuaRef.lua_tonumber(L, 3);
				DropItemData dropItemData2 = dropItemManager.GetDropItemData(reward2, height2);
				objectTranslator.Push(L, dropItemData2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<CommonItem>(L, 2))
			{
				CommonItem reward3 = (CommonItem)objectTranslator.GetObject(L, 2, typeof(CommonItem));
				DropItemData dropItemData3 = dropItemManager.GetDropItemData(reward3);
				objectTranslator.Push(L, dropItemData3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.DropItems.DropItemManager.GetDropItemData!");
	}
}
