using System;
using Azur.Gameplay.PlayerModule;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModulePlayerUnitAdapterWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlayerUnitAdapter);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 19, 2, 1);
		Utils.RegisterFunc(L, -3, "Create", _m_Create);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "DisposePlayerUnit", _m_DisposePlayerUnit);
		Utils.RegisterFunc(L, -3, "ResumePlayerUnit", _m_ResumePlayerUnit);
		Utils.RegisterFunc(L, -3, "ResumePlayerUnitInheritCurrentPos", _m_ResumePlayerUnitInheritCurrentPos);
		Utils.RegisterFunc(L, -3, "SwitchToFormationMainControl", _m_SwitchToFormationMainControl);
		Utils.RegisterFunc(L, -3, "PreloadMount", _m_PreloadMount);
		Utils.RegisterFunc(L, -3, "RefreshFormation", _m_RefreshFormation);
		Utils.RegisterFunc(L, -3, "SwitchFormationMainControlIndex", _m_SwitchFormationMainControlIndex);
		Utils.RegisterFunc(L, -3, "SwitchToMountMainControl", _m_SwitchToMountMainControl);
		Utils.RegisterFunc(L, -3, "SwitchOutMountMainControl", _m_SwitchOutMountMainControl);
		Utils.RegisterFunc(L, -3, "SwitchMountMainControlStatus", _m_SwitchMountMainControlStatus);
		Utils.RegisterFunc(L, -3, "HandleMountAfterSkillLeave", _m_HandleMountAfterSkillLeave);
		Utils.RegisterFunc(L, -3, "PreloadAllMounts", _m_PreloadAllMounts);
		Utils.RegisterFunc(L, -3, "RefreshKiBoTransformData", _m_RefreshKiBoTransformData);
		Utils.RegisterFunc(L, -3, "SwitchToKiBoTransformMainControl", _m_SwitchToKiBoTransformMainControl);
		Utils.RegisterFunc(L, -3, "SwitchOutKiBoTransformMainControl", _m_SwitchOutKiBoTransformMainControl);
		Utils.RegisterFunc(L, -3, "RecreateFormationEntity", _m_RecreateFormationEntity);
		Utils.RegisterFunc(L, -3, "RevivePlayerUnit", _m_RevivePlayerUnit);
		Utils.RegisterFunc(L, -2, "pause", _g_get_pause);
		Utils.RegisterFunc(L, -2, "playerId", _g_get_playerId);
		Utils.RegisterFunc(L, -1, "pause", _s_set_pause);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Azur.Gameplay.PlayerModule.PlayerUnitAdapter does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Create(IntPtr L)
	{
		try
		{
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long pId = LuaRef.lua_toint64(L, 2);
			playerUnitAdapter.Create(pId);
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
			((PlayerUnitAdapter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposePlayerUnit(IntPtr L)
	{
		try
		{
			((PlayerUnitAdapter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisposePlayerUnit();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResumePlayerUnit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				bool isSyncLoad = LuaRef.lua_toboolean(L, 4);
				playerUnitAdapter.ResumePlayerUnit(callback, isForce, isSyncLoad);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				bool isForce2 = LuaRef.lua_toboolean(L, 3);
				playerUnitAdapter.ResumePlayerUnit(callback2, isForce2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback3 = objectTranslator.GetDelegate<Action>(L, 2);
				playerUnitAdapter.ResumePlayerUnit(callback3);
				return 0;
			}
			if (num == 1)
			{
				playerUnitAdapter.ResumePlayerUnit();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitAdapter.ResumePlayerUnit!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResumePlayerUnitInheritCurrentPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				bool isSyncLoad = LuaRef.lua_toboolean(L, 4);
				playerUnitAdapter.ResumePlayerUnitInheritCurrentPos(callback, isForce, isSyncLoad);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				bool isForce2 = LuaRef.lua_toboolean(L, 3);
				playerUnitAdapter.ResumePlayerUnitInheritCurrentPos(callback2, isForce2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback3 = objectTranslator.GetDelegate<Action>(L, 2);
				playerUnitAdapter.ResumePlayerUnitInheritCurrentPos(callback3);
				return 0;
			}
			if (num == 1)
			{
				playerUnitAdapter.ResumePlayerUnitInheritCurrentPos();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitAdapter.ResumePlayerUnitInheritCurrentPos!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchToFormationMainControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				bool isSyncLoad = LuaRef.lua_toboolean(L, 4);
				playerUnitAdapter.SwitchToFormationMainControl(callback, isForce, isSyncLoad);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				bool isForce2 = LuaRef.lua_toboolean(L, 3);
				playerUnitAdapter.SwitchToFormationMainControl(callback2, isForce2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback3 = objectTranslator.GetDelegate<Action>(L, 2);
				playerUnitAdapter.SwitchToFormationMainControl(callback3);
				return 0;
			}
			if (num == 1)
			{
				playerUnitAdapter.SwitchToFormationMainControl();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitAdapter.SwitchToFormationMainControl!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PreloadMount(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Action<bool>>(L, 3) && objectTranslator.Assignable<EMountPreloadSlot>(L, 4))
			{
				ulong equipGuid = LuaRef.lua_touint64(L, 2);
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				objectTranslator.Get(L, 4, out EMountPreloadSlot v);
				playerUnitAdapter.PreloadMount(equipGuid, callback, v);
				return 0;
			}
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Action<bool>>(L, 3))
			{
				ulong equipGuid2 = LuaRef.lua_touint64(L, 2);
				Action<bool> callback2 = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				playerUnitAdapter.PreloadMount(equipGuid2, callback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitAdapter.PreloadMount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshFormation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				playerUnitAdapter.RefreshFormation(callback, isForce);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				playerUnitAdapter.RefreshFormation(callback2);
				return 0;
			}
			if (num == 1)
			{
				playerUnitAdapter.RefreshFormation();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitAdapter.RefreshFormation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchFormationMainControlIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<ESwitchSource>(L, 6))
			{
				int posIndex = LuaRef.xlua_tointeger(L, 2);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				bool freezeEnterSkill = LuaRef.lua_toboolean(L, 4);
				bool freezeExitSkill = LuaRef.lua_toboolean(L, 5);
				objectTranslator.Get(L, 6, out ESwitchSource v);
				playerUnitAdapter.SwitchFormationMainControlIndex(posIndex, isForce, freezeEnterSkill, freezeExitSkill, v);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int posIndex2 = LuaRef.xlua_tointeger(L, 2);
				bool isForce2 = LuaRef.lua_toboolean(L, 3);
				bool freezeEnterSkill2 = LuaRef.lua_toboolean(L, 4);
				bool freezeExitSkill2 = LuaRef.lua_toboolean(L, 5);
				playerUnitAdapter.SwitchFormationMainControlIndex(posIndex2, isForce2, freezeEnterSkill2, freezeExitSkill2);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int posIndex3 = LuaRef.xlua_tointeger(L, 2);
				bool isForce3 = LuaRef.lua_toboolean(L, 3);
				bool freezeEnterSkill3 = LuaRef.lua_toboolean(L, 4);
				playerUnitAdapter.SwitchFormationMainControlIndex(posIndex3, isForce3, freezeEnterSkill3);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int posIndex4 = LuaRef.xlua_tointeger(L, 2);
				bool isForce4 = LuaRef.lua_toboolean(L, 3);
				playerUnitAdapter.SwitchFormationMainControlIndex(posIndex4, isForce4);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int posIndex5 = LuaRef.xlua_tointeger(L, 2);
				playerUnitAdapter.SwitchFormationMainControlIndex(posIndex5);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitAdapter.SwitchFormationMainControlIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchToMountMainControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				playerUnitAdapter.SwitchToMountMainControl(callback, isForce);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				playerUnitAdapter.SwitchToMountMainControl(callback2);
				return 0;
			}
			if (num == 1)
			{
				playerUnitAdapter.SwitchToMountMainControl();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitAdapter.SwitchToMountMainControl!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchOutMountMainControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				bool castSkill = LuaRef.lua_toboolean(L, 4);
				playerUnitAdapter.SwitchOutMountMainControl(callback, isForce, castSkill);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				bool isForce2 = LuaRef.lua_toboolean(L, 3);
				playerUnitAdapter.SwitchOutMountMainControl(callback2, isForce2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback3 = objectTranslator.GetDelegate<Action>(L, 2);
				playerUnitAdapter.SwitchOutMountMainControl(callback3);
				return 0;
			}
			if (num == 1)
			{
				playerUnitAdapter.SwitchOutMountMainControl();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitAdapter.SwitchOutMountMainControl!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchMountMainControlStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				playerUnitAdapter.SwitchMountMainControlStatus(callback, isForce);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				playerUnitAdapter.SwitchMountMainControlStatus(callback2);
				return 0;
			}
			if (num == 1)
			{
				playerUnitAdapter.SwitchMountMainControlStatus();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitAdapter.SwitchMountMainControlStatus!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HandleMountAfterSkillLeave(IntPtr L)
	{
		try
		{
			((PlayerUnitAdapter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HandleMountAfterSkillLeave();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PreloadAllMounts(IntPtr L)
	{
		try
		{
			((PlayerUnitAdapter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PreloadAllMounts();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshKiBoTransformData(IntPtr L)
	{
		try
		{
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			int configId = LuaRef.xlua_tointeger(L, 3);
			int level = LuaRef.xlua_tointeger(L, 4);
			playerUnitAdapter.RefreshKiBoTransformData(guid, configId, level);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchToKiBoTransformMainControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				playerUnitAdapter.SwitchToKiBoTransformMainControl(callback, isForce);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				playerUnitAdapter.SwitchToKiBoTransformMainControl(callback2);
				return 0;
			}
			if (num == 1)
			{
				playerUnitAdapter.SwitchToKiBoTransformMainControl();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitAdapter.SwitchToKiBoTransformMainControl!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchOutKiBoTransformMainControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Action>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Action callback = objectTranslator.GetDelegate<Action>(L, 2);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				playerUnitAdapter.SwitchOutKiBoTransformMainControl(callback, isForce);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Action>(L, 2))
			{
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 2);
				playerUnitAdapter.SwitchOutKiBoTransformMainControl(callback2);
				return 0;
			}
			if (num == 1)
			{
				playerUnitAdapter.SwitchOutKiBoTransformMainControl();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitAdapter.SwitchOutKiBoTransformMainControl!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RecreateFormationEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isuint64(L, 3)) && objectTranslator.Assignable<Action>(L, 4))
			{
				ulong heroGuid = LuaRef.lua_touint64(L, 2);
				ulong petGuid = LuaRef.lua_touint64(L, 3);
				Action callback = objectTranslator.GetDelegate<Action>(L, 4);
				playerUnitAdapter.RecreateFormationEntity(heroGuid, petGuid, callback);
				return 0;
			}
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isuint64(L, 3)))
			{
				ulong heroGuid2 = LuaRef.lua_touint64(L, 2);
				ulong petGuid2 = LuaRef.lua_touint64(L, 3);
				playerUnitAdapter.RecreateFormationEntity(heroGuid2, petGuid2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitAdapter.RecreateFormationEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RevivePlayerUnit(IntPtr L)
	{
		try
		{
			((PlayerUnitAdapter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RevivePlayerUnit();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pause(IntPtr L)
	{
		try
		{
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, playerUnitAdapter.pause);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerId(IntPtr L)
	{
		try
		{
			PlayerUnitAdapter playerUnitAdapter = (PlayerUnitAdapter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushint64(L, playerUnitAdapter.playerId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pause(IntPtr L)
	{
		try
		{
			((PlayerUnitAdapter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).pause = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
