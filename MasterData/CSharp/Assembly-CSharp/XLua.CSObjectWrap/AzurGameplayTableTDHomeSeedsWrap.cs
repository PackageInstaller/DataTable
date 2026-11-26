using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI.Home;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableTDHomeSeedsWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TDHomeSeeds);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 4, 34, 1);
		Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
		Utils.RegisterFunc(L, -3, "GetObjId", _m_GetObjId);
		Utils.RegisterFunc(L, -3, "OnGetGrowData", _m_OnGetGrowData);
		Utils.RegisterFunc(L, -3, "OnGetGrow2ObjId", _m_OnGetGrow2ObjId);
		Utils.RegisterFunc(L, -3, "OnGetGrow2Time", _m_OnGetGrow2Time);
		Utils.RegisterFunc(L, -2, "dropPathList", _g_get_dropPathList);
		Utils.RegisterFunc(L, -2, "dropOffsetPathList", _g_get_dropOffsetPathList);
		Utils.RegisterFunc(L, -2, "id", _g_get_id);
		Utils.RegisterFunc(L, -2, "fieldType", _g_get_fieldType);
		Utils.RegisterFunc(L, -2, "cropType", _g_get_cropType);
		Utils.RegisterFunc(L, -2, "cropName", _g_get_cropName);
		Utils.RegisterFunc(L, -2, "cropStar", _g_get_cropStar);
		Utils.RegisterFunc(L, -2, "nextLevelSeedId", _g_get_nextLevelSeedId);
		Utils.RegisterFunc(L, -2, "cropUnlockCondition", _g_get_cropUnlockCondition);
		Utils.RegisterFunc(L, -2, "cropUnlockConditionVStr", _g_get_cropUnlockConditionVStr);
		Utils.RegisterFunc(L, -2, "harvestType", _g_get_harvestType);
		Utils.RegisterFunc(L, -2, "numShow", _g_get_numShow);
		Utils.RegisterFunc(L, -2, "dropType", _g_get_dropType);
		Utils.RegisterFunc(L, -2, "homeDropId", _g_get_homeDropId);
		Utils.RegisterFunc(L, -2, "upgrade", _g_get_upgrade);
		Utils.RegisterFunc(L, -2, "harvestUpgrade", _g_get_harvestUpgrade);
		Utils.RegisterFunc(L, -2, "harvestSurprise", _g_get_harvestSurprise);
		Utils.RegisterFunc(L, -2, "cancelWithdraw", _g_get_cancelWithdraw);
		Utils.RegisterFunc(L, -2, "cancelWithdrawVStr", _g_get_cancelWithdrawVStr);
		Utils.RegisterFunc(L, -2, "homeDropSeedId", _g_get_homeDropSeedId);
		Utils.RegisterFunc(L, -2, "homeDropNextSeedId", _g_get_homeDropNextSeedId);
		Utils.RegisterFunc(L, -2, "needWater", _g_get_needWater);
		Utils.RegisterFunc(L, -2, "needWaterCycle", _g_get_needWaterCycle);
		Utils.RegisterFunc(L, -2, "technologyExpSow", _g_get_technologyExpSow);
		Utils.RegisterFunc(L, -2, "technologyExp", _g_get_technologyExp);
		Utils.RegisterFunc(L, -2, "dropPath", _g_get_dropPath);
		Utils.RegisterFunc(L, -2, "dropOffset", _g_get_dropOffset);
		Utils.RegisterFunc(L, -2, "dropOffsetVStr", _g_get_dropOffsetVStr);
		Utils.RegisterFunc(L, -2, "homeItemSize", _g_get_homeItemSize);
		Utils.RegisterFunc(L, -2, "seedParam", _g_get_seedParam);
		Utils.RegisterFunc(L, -2, "growParam", _g_get_growParam);
		Utils.RegisterFunc(L, -2, "preHarvestParam", _g_get_preHarvestParam);
		Utils.RegisterFunc(L, -2, "harvestParam", _g_get_harvestParam);
		Utils.RegisterFunc(L, -2, "rowOffset", _g_get_rowOffset);
		Utils.RegisterFunc(L, -1, "rowOffset", _s_set_rowOffset);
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
				objectTranslator.Push(L, default(TDHomeSeeds));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDHomeSeeds constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __EqMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<TDHomeSeeds>(L, 1) && objectTranslator.Assignable<TDHomeSeeds>(L, 2))
			{
				objectTranslator.Get(L, 1, out TDHomeSeeds v);
				objectTranslator.Get(L, 2, out TDHomeSeeds v2);
				LuaRef.lua_pushboolean(L, v == v2);
				return 1;
			}
			if (objectTranslator.Assignable<TDHomeSeeds?>(L, 1) && objectTranslator.Assignable<TDHomeSeeds?>(L, 2))
			{
				objectTranslator.Get(L, 1, out TDHomeSeeds? v3);
				objectTranslator.Get(L, 2, out TDHomeSeeds? v4);
				LuaRef.lua_pushboolean(L, v3 == v4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need Azur.Gameplay.Table.TDHomeSeeds!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetObjId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Get(L, 2, out HomeCropState v2);
			int objId = v.GetObjId(v2);
			LuaRef.xlua_pushinteger(L, objId);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetGrowData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			List<int> growObjId = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			List<int> growTime = (List<int>)objectTranslator.GetObject(L, 3, typeof(List<int>));
			v.OnGetGrowData(ref growObjId, ref growTime);
			objectTranslator.Push(L, growObjId);
			objectTranslator.Push(L, growTime);
			objectTranslator.Update(L, 1, v);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetGrow2ObjId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			int value = v.OnGetGrow2ObjId();
			LuaRef.xlua_pushinteger(L, value);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetGrow2Time(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			int value = v.OnGetGrow2Time();
			LuaRef.xlua_pushinteger(L, value);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dropPathList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.dropPathList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dropOffsetPathList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.dropOffsetPathList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_id(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDHomeSeeds v);
			LuaRef.xlua_pushinteger(L, v.id);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fieldType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.fieldType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cropType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDHomeSeeds v);
			LuaRef.xlua_pushinteger(L, v.cropType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cropName(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.cropName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cropStar(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDHomeSeeds v);
			LuaRef.xlua_pushinteger(L, v.cropStar);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nextLevelSeedId(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDHomeSeeds v);
			LuaRef.xlua_pushinteger(L, v.nextLevelSeedId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cropUnlockCondition(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDHomeSeeds v);
			Lua.lua_pushstring(L, v.cropUnlockCondition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cropUnlockConditionVStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.cropUnlockConditionVStr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_harvestType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDHomeSeeds v);
			LuaRef.xlua_pushinteger(L, v.harvestType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_numShow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.numShow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dropType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDHomeSeeds v);
			LuaRef.xlua_pushinteger(L, v.dropType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_homeDropId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.homeDropId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_upgrade(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.upgrade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_harvestUpgrade(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.harvestUpgrade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_harvestSurprise(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.harvestSurprise);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cancelWithdraw(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDHomeSeeds v);
			Lua.lua_pushstring(L, v.cancelWithdraw);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cancelWithdrawVStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.cancelWithdrawVStr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_homeDropSeedId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.homeDropSeedId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_homeDropNextSeedId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.homeDropNextSeedId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_needWater(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDHomeSeeds v);
			LuaRef.xlua_pushinteger(L, v.needWater);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_needWaterCycle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.needWaterCycle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_technologyExpSow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.technologyExpSow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_technologyExp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.technologyExp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dropPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.dropPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dropOffset(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDHomeSeeds v);
			Lua.lua_pushstring(L, v.dropOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dropOffsetVStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.dropOffsetVStr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_homeItemSize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.homeItemSize);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_seedParam(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDHomeSeeds v);
			LuaRef.xlua_pushinteger(L, v.seedParam);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_growParam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.growParam);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_preHarvestParam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			objectTranslator.Push(L, v.preHarvestParam);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_harvestParam(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDHomeSeeds v);
			LuaRef.xlua_pushinteger(L, v.harvestParam);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rowOffset(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDHomeSeeds v);
			LuaRef.xlua_pushinteger(L, v.rowOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rowOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDHomeSeeds v);
			v.rowOffset = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
