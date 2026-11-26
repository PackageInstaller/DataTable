using System;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleMountUtilWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MountUtil);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 16, 0, 0);
		Utils.RegisterFunc(L, -4, "TryGetMountType", _m_TryGetMountType_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckSceneCanMount", _m_CheckSceneCanMount_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckMountSystemOpen", _m_CheckMountSystemOpen_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCanMountSwitchToStatus", _m_CheckCanMountSwitchToStatus_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckMountCanFly", _m_CheckMountCanFly_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckMountContainMoveType", _m_CheckMountContainMoveType_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckWaterAreaCanMount", _m_CheckWaterAreaCanMount_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckSpaceAreaCanMount", _m_CheckSpaceAreaCanMount_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsMoveTypeInAir", _m_IsMoveTypeInAir_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMoveTypeByMountStatus", _m_GetMoveTypeByMountStatus_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckSlotCanPreload", _m_CheckSlotCanPreload_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckMountCanJump", _m_CheckMountCanJump_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCanOperateJump", _m_GetCanOperateJump_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsMountHasSkill", _m_IsMountHasSkill_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckFlightInNoFlyState", _m_CheckFlightInNoFlyState_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Azur.Gameplay.PlayerModule.MountUtil does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetMountType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)))
			{
				bool value = MountUtil.TryGetMountType(LuaRef.lua_touint64(L, 1), out var mountType);
				LuaRef.lua_pushboolean(L, value);
				objectTranslator.PushAzurGameplayPlayerModuleEMountType(L, mountType);
				return 2;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				bool value2 = MountUtil.TryGetMountType(LuaRef.xlua_tointeger(L, 1), out var mountType2);
				LuaRef.lua_pushboolean(L, value2);
				objectTranslator.PushAzurGameplayPlayerModuleEMountType(L, mountType2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MountUtil.TryGetMountType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSceneCanMount_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = MountUtil.CheckSceneCanMount();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMountSystemOpen_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = MountUtil.CheckMountSystemOpen();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanMountSwitchToStatus_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ulong mountId = LuaRef.lua_touint64(L, 1);
			objectTranslator.Get(L, 2, out WorldMapPlayerMountStatusType v);
			bool value = MountUtil.CheckCanMountSwitchToStatus(mountId, v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMountCanFly_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = MountUtil.CheckMountCanFly(LuaRef.lua_touint64(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMountContainMoveType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ulong mountId = LuaRef.lua_touint64(L, 1);
			objectTranslator.Get(L, 2, out WorldMapPlayerMountStatusType v);
			bool value = MountUtil.CheckMountContainMoveType(mountId, v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckWaterAreaCanMount_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ulong mountId = LuaRef.lua_touint64(L, 1);
			EntityHandle entityHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			bool value = MountUtil.CheckWaterAreaCanMount(mountId, entityHandle);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSpaceAreaCanMount_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && objectTranslator.Assignable<EntityHandle>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				ulong mountId = LuaRef.lua_touint64(L, 1);
				EntityHandle entityHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool inAir = LuaRef.lua_toboolean(L, 3);
				bool value = MountUtil.CheckSpaceAreaCanMount(mountId, entityHandle, inAir);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				ulong mountId2 = LuaRef.lua_touint64(L, 1);
				EntityHandle entityHandle2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				bool value2 = MountUtil.CheckSpaceAreaCanMount(mountId2, entityHandle2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MountUtil.CheckSpaceAreaCanMount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsMoveTypeInAir_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ControlProperty.EMoveType v);
			bool value = MountUtil.IsMoveTypeInAir(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMoveTypeByMountStatus_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out ControlProperty.EMoveType v);
			WorldMapPlayerMountStatusType moveTypeByMountStatus = MountUtil.GetMoveTypeByMountStatus(v);
			objectTranslator.Push(L, moveTypeByMountStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSlotCanPreload_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EMountPreloadSlot v);
			bool value = MountUtil.CheckSlotCanPreload(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMountCanJump_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<EntityHandle>(L, 1))
			{
				bool value = MountUtil.CheckMountCanJump((EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle)));
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 0)
			{
				bool value2 = MountUtil.CheckMountCanJump();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MountUtil.CheckMountCanJump!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCanOperateJump_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<EntityHandle>(L, 1))
			{
				bool canOperateJump = MountUtil.GetCanOperateJump((EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle)));
				LuaRef.lua_pushboolean(L, canOperateJump);
				return 1;
			}
			if (num == 0)
			{
				bool canOperateJump2 = MountUtil.GetCanOperateJump();
				LuaRef.lua_pushboolean(L, canOperateJump2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MountUtil.GetCanOperateJump!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsMountHasSkill_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = MountUtil.IsMountHasSkill(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckFlightInNoFlyState_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = MountUtil.CheckFlightInNoFlyState(LuaRef.lua_touint64(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
