using System;
using System.Collections.Generic;
using Lens.Gameplay.World.Tools;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayWorldToolsBattleFieldInfoWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BattleFieldInfo);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 3, 3);
		Utils.RegisterFunc(L, -2, "slotInfos", _g_get_slotInfos);
		Utils.RegisterFunc(L, -2, "itemInfos", _g_get_itemInfos);
		Utils.RegisterFunc(L, -2, "enemyInfos", _g_get_enemyInfos);
		Utils.RegisterFunc(L, -1, "slotInfos", _s_set_slotInfos);
		Utils.RegisterFunc(L, -1, "itemInfos", _s_set_itemInfos);
		Utils.RegisterFunc(L, -1, "enemyInfos", _s_set_enemyInfos);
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
				BattleFieldInfo o = new BattleFieldInfo();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.Tools.BattleFieldInfo constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_slotInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleFieldInfo battleFieldInfo = (BattleFieldInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, battleFieldInfo.slotInfos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_itemInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleFieldInfo battleFieldInfo = (BattleFieldInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, battleFieldInfo.itemInfos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enemyInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleFieldInfo battleFieldInfo = (BattleFieldInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, battleFieldInfo.enemyInfos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_slotInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BattleFieldInfo)objectTranslator.FastGetCSObj(L, 1)).slotInfos = (List<BattleSlotInfo>)objectTranslator.GetObject(L, 2, typeof(List<BattleSlotInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_itemInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BattleFieldInfo)objectTranslator.FastGetCSObj(L, 1)).itemInfos = (List<BattleItemInfo>)objectTranslator.GetObject(L, 2, typeof(List<BattleItemInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enemyInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BattleFieldInfo)objectTranslator.FastGetCSObj(L, 1)).enemyInfos = (List<BattleEnemyInfo>)objectTranslator.GetObject(L, 2, typeof(List<BattleEnemyInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
