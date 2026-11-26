using System;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldBattleManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BattleManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 0, 0);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "EnterGame", _m_EnterGame);
		Utils.RegisterFunc(L, -3, "ExitGame", _m_ExitGame);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "LateUpdate", _m_LateUpdate);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 13, 7, 4);
		Utils.RegisterFunc(L, -4, "IsInBattle", _m_IsInBattle_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateKiBoFieldEntity", _m_CreateKiBoFieldEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnKiBoFieldEntityLoadEnd", _m_OnKiBoFieldEntityLoadEnd_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateBattleFieldEntity", _m_CreateBattleFieldEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnBattleFieldEntityLoadEnd", _m_OnBattleFieldEntityLoadEnd_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForceOutBattle", _m_ForceOutBattle_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetFinalKilled", _m_SetFinalKilled_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetFinalKilled", _m_GetFinalKilled_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInFieldBattle", _m_IsInFieldBattle_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInKiBoBattle", _m_IsInKiBoBattle_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveBattleFieldEntity", _m_RemoveBattleFieldEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInBossBattle", _m_IsInBossBattle_xlua_st_);
		Utils.RegisterFunc(L, -2, "battleFieldEntity", _g_get_battleFieldEntity);
		Utils.RegisterFunc(L, -2, "kiBoFieldEntity", _g_get_kiBoFieldEntity);
		Utils.RegisterFunc(L, -2, "combatEffectProcessManager", _g_get_combatEffectProcessManager);
		Utils.RegisterFunc(L, -2, "relationGraph", _g_get_relationGraph);
		Utils.RegisterFunc(L, -2, "rescueCenter", _g_get_rescueCenter);
		Utils.RegisterFunc(L, -2, "battleNormalCenter", _g_get_battleNormalCenter);
		Utils.RegisterFunc(L, -2, "battleAirWallCenter", _g_get_battleAirWallCenter);
		Utils.RegisterFunc(L, -1, "relationGraph", _s_set_relationGraph);
		Utils.RegisterFunc(L, -1, "rescueCenter", _s_set_rescueCenter);
		Utils.RegisterFunc(L, -1, "battleNormalCenter", _s_set_battleNormalCenter);
		Utils.RegisterFunc(L, -1, "battleAirWallCenter", _s_set_battleAirWallCenter);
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
				BattleManager o = new BattleManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BattleManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			((BattleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Ctor();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleManager battleManager = (BattleManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<BattleManager>.Options>(L, 2))
			{
				Singleton<BattleManager>.Options options = (Singleton<BattleManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<BattleManager>.Options));
				battleManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				battleManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BattleManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterGame(IntPtr L)
	{
		try
		{
			((BattleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitGame(IntPtr L)
	{
		try
		{
			((BattleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInBattle_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = BattleManager.IsInBattle((EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle)));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateKiBoFieldEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EntityManager.CreateKiBoFieldData v);
			Action<EntityHandle> callback = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			int value = BattleManager.CreateKiBoFieldEntity(v, callback);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnKiBoFieldEntityLoadEnd_xlua_st_(IntPtr L)
	{
		try
		{
			BattleManager.OnKiBoFieldEntityLoadEnd((EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateBattleFieldEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityManager.CreateBattleFieldData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateBattleFieldData v);
				Action<EntityHandle> callback = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value = BattleManager.CreateBattleFieldEntity(v, callback);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<EntityManager.CreateBattleFieldData>(L, 1))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateBattleFieldData v2);
				int value2 = BattleManager.CreateBattleFieldEntity(v2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BattleManager.CreateBattleFieldEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnBattleFieldEntityLoadEnd_xlua_st_(IntPtr L)
	{
		try
		{
			BattleManager.OnBattleFieldEntityLoadEnd((EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((BattleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceOutBattle_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action<int>>(L, 1))
			{
				BattleManager.ForceOutBattle(objectTranslator.GetDelegate<Action<int>>(L, 1));
				return 0;
			}
			if (num == 0)
			{
				BattleManager.ForceOutBattle();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BattleManager.ForceOutBattle!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFinalKilled_xlua_st_(IntPtr L)
	{
		try
		{
			BattleManager.SetFinalKilled(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFinalKilled_xlua_st_(IntPtr L)
	{
		try
		{
			bool finalKilled = BattleManager.GetFinalKilled();
			LuaRef.lua_pushboolean(L, finalKilled);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInFieldBattle_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = BattleManager.IsInFieldBattle();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInKiBoBattle_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = BattleManager.IsInKiBoBattle();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LateUpdate(IntPtr L)
	{
		try
		{
			((BattleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((BattleManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveBattleFieldEntity_xlua_st_(IntPtr L)
	{
		try
		{
			BattleManager.RemoveBattleFieldEntity(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInBossBattle_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = BattleManager.IsInBossBattle();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battleFieldEntity(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, BattleManager.battleFieldEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kiBoFieldEntity(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, BattleManager.kiBoFieldEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_combatEffectProcessManager(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, BattleManager.combatEffectProcessManager);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_relationGraph(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, BattleManager.relationGraph);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rescueCenter(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, BattleManager.rescueCenter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battleNormalCenter(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, BattleManager.battleNormalCenter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battleAirWallCenter(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, BattleManager.battleAirWallCenter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_relationGraph(IntPtr L)
	{
		try
		{
			BattleManager.relationGraph = (BattleRelationGraph)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(BattleRelationGraph));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rescueCenter(IntPtr L)
	{
		try
		{
			BattleManager.rescueCenter = (RescueDataCenter)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(RescueDataCenter));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_battleNormalCenter(IntPtr L)
	{
		try
		{
			BattleManager.battleNormalCenter = (BattleNormalCenter)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(BattleNormalCenter));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_battleAirWallCenter(IntPtr L)
	{
		try
		{
			BattleManager.battleAirWallCenter = (BattleAirWallCenter)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(BattleAirWallCenter));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
