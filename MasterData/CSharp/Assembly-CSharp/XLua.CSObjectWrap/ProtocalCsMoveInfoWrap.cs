using System;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class ProtocalCsMoveInfoWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MoveInfo);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 34, 13, 13);
		Utils.RegisterFunc(L, -3, "SetMoveStatus", _m_SetMoveStatus);
		Utils.RegisterFunc(L, -3, "ShouldSerializeMoveStatus", _m_ShouldSerializeMoveStatus);
		Utils.RegisterFunc(L, -3, "ResetMoveStatus", _m_ResetMoveStatus);
		Utils.RegisterFunc(L, -3, "SetAngle", _m_SetAngle);
		Utils.RegisterFunc(L, -3, "ShouldSerializeAngle", _m_ShouldSerializeAngle);
		Utils.RegisterFunc(L, -3, "ResetAngle", _m_ResetAngle);
		Utils.RegisterFunc(L, -3, "SetAreaId", _m_SetAreaId);
		Utils.RegisterFunc(L, -3, "ShouldSerializeAreaId", _m_ShouldSerializeAreaId);
		Utils.RegisterFunc(L, -3, "ResetAreaId", _m_ResetAreaId);
		Utils.RegisterFunc(L, -3, "SetDirX", _m_SetDirX);
		Utils.RegisterFunc(L, -3, "ShouldSerializeDirX", _m_ShouldSerializeDirX);
		Utils.RegisterFunc(L, -3, "ResetDirX", _m_ResetDirX);
		Utils.RegisterFunc(L, -3, "SetDirY", _m_SetDirY);
		Utils.RegisterFunc(L, -3, "ShouldSerializeDirY", _m_ShouldSerializeDirY);
		Utils.RegisterFunc(L, -3, "ResetDirY", _m_ResetDirY);
		Utils.RegisterFunc(L, -3, "SetIsGround", _m_SetIsGround);
		Utils.RegisterFunc(L, -3, "ShouldSerializeIsGround", _m_ShouldSerializeIsGround);
		Utils.RegisterFunc(L, -3, "ResetIsGround", _m_ResetIsGround);
		Utils.RegisterFunc(L, -3, "SetTimestamp", _m_SetTimestamp);
		Utils.RegisterFunc(L, -3, "ShouldSerializeTimestamp", _m_ShouldSerializeTimestamp);
		Utils.RegisterFunc(L, -3, "ResetTimestamp", _m_ResetTimestamp);
		Utils.RegisterFunc(L, -3, "SetDirZ", _m_SetDirZ);
		Utils.RegisterFunc(L, -3, "ShouldSerializeDirZ", _m_ShouldSerializeDirZ);
		Utils.RegisterFunc(L, -3, "ResetDirZ", _m_ResetDirZ);
		Utils.RegisterFunc(L, -3, "SetPitch", _m_SetPitch);
		Utils.RegisterFunc(L, -3, "ShouldSerializePitch", _m_ShouldSerializePitch);
		Utils.RegisterFunc(L, -3, "ResetPitch", _m_ResetPitch);
		Utils.RegisterFunc(L, -3, "SetAxisX", _m_SetAxisX);
		Utils.RegisterFunc(L, -3, "ShouldSerializeAxisX", _m_ShouldSerializeAxisX);
		Utils.RegisterFunc(L, -3, "ResetAxisX", _m_ResetAxisX);
		Utils.RegisterFunc(L, -3, "SetAxisY", _m_SetAxisY);
		Utils.RegisterFunc(L, -3, "ShouldSerializeAxisY", _m_ShouldSerializeAxisY);
		Utils.RegisterFunc(L, -3, "ResetAxisY", _m_ResetAxisY);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "pos", _g_get_pos);
		Utils.RegisterFunc(L, -2, "moveStatus", _g_get_moveStatus);
		Utils.RegisterFunc(L, -2, "angle", _g_get_angle);
		Utils.RegisterFunc(L, -2, "areaId", _g_get_areaId);
		Utils.RegisterFunc(L, -2, "dirX", _g_get_dirX);
		Utils.RegisterFunc(L, -2, "dirY", _g_get_dirY);
		Utils.RegisterFunc(L, -2, "isGround", _g_get_isGround);
		Utils.RegisterFunc(L, -2, "velocity", _g_get_velocity);
		Utils.RegisterFunc(L, -2, "timestamp", _g_get_timestamp);
		Utils.RegisterFunc(L, -2, "dirZ", _g_get_dirZ);
		Utils.RegisterFunc(L, -2, "pitch", _g_get_pitch);
		Utils.RegisterFunc(L, -2, "axisX", _g_get_axisX);
		Utils.RegisterFunc(L, -2, "axisY", _g_get_axisY);
		Utils.RegisterFunc(L, -1, "pos", _s_set_pos);
		Utils.RegisterFunc(L, -1, "moveStatus", _s_set_moveStatus);
		Utils.RegisterFunc(L, -1, "angle", _s_set_angle);
		Utils.RegisterFunc(L, -1, "areaId", _s_set_areaId);
		Utils.RegisterFunc(L, -1, "dirX", _s_set_dirX);
		Utils.RegisterFunc(L, -1, "dirY", _s_set_dirY);
		Utils.RegisterFunc(L, -1, "isGround", _s_set_isGround);
		Utils.RegisterFunc(L, -1, "velocity", _s_set_velocity);
		Utils.RegisterFunc(L, -1, "timestamp", _s_set_timestamp);
		Utils.RegisterFunc(L, -1, "dirZ", _s_set_dirZ);
		Utils.RegisterFunc(L, -1, "pitch", _s_set_pitch);
		Utils.RegisterFunc(L, -1, "axisX", _s_set_axisX);
		Utils.RegisterFunc(L, -1, "axisY", _s_set_axisY);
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
				MoveInfo o = new MoveInfo();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Protocal.Cs.MoveInfo constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMoveStatus(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint moveStatus = LuaRef.xlua_touint(L, 2);
			moveInfo.SetMoveStatus(moveStatus);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeMoveStatus(IntPtr L)
	{
		try
		{
			bool value = ((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeMoveStatus();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetMoveStatus(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetMoveStatus();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAngle(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint angle = LuaRef.xlua_touint(L, 2);
			moveInfo.SetAngle(angle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeAngle(IntPtr L)
	{
		try
		{
			bool value = ((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeAngle();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAngle(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetAngle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAreaId(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint areaId = LuaRef.xlua_touint(L, 2);
			moveInfo.SetAreaId(areaId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeAreaId(IntPtr L)
	{
		try
		{
			bool value = ((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeAreaId();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAreaId(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetAreaId();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDirX(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int dirX = LuaRef.xlua_tointeger(L, 2);
			moveInfo.SetDirX(dirX);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeDirX(IntPtr L)
	{
		try
		{
			bool value = ((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeDirX();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetDirX(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetDirX();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDirY(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int dirY = LuaRef.xlua_tointeger(L, 2);
			moveInfo.SetDirY(dirY);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeDirY(IntPtr L)
	{
		try
		{
			bool value = ((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeDirY();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetDirY(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetDirY();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsGround(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint isGround = LuaRef.xlua_touint(L, 2);
			moveInfo.SetIsGround(isGround);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeIsGround(IntPtr L)
	{
		try
		{
			bool value = ((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeIsGround();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetIsGround(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetIsGround();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTimestamp(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong timestamp = LuaRef.lua_touint64(L, 2);
			moveInfo.SetTimestamp(timestamp);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeTimestamp(IntPtr L)
	{
		try
		{
			bool value = ((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeTimestamp();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetTimestamp(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetTimestamp();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDirZ(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int dirZ = LuaRef.xlua_tointeger(L, 2);
			moveInfo.SetDirZ(dirZ);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeDirZ(IntPtr L)
	{
		try
		{
			bool value = ((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeDirZ();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetDirZ(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetDirZ();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPitch(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint pitch = LuaRef.xlua_touint(L, 2);
			moveInfo.SetPitch(pitch);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializePitch(IntPtr L)
	{
		try
		{
			bool value = ((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializePitch();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetPitch(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetPitch();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAxisX(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int axisX = LuaRef.xlua_tointeger(L, 2);
			moveInfo.SetAxisX(axisX);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeAxisX(IntPtr L)
	{
		try
		{
			bool value = ((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeAxisX();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAxisX(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetAxisX();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAxisY(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int axisY = LuaRef.xlua_tointeger(L, 2);
			moveInfo.SetAxisY(axisY);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldSerializeAxisY(IntPtr L)
	{
		try
		{
			bool value = ((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldSerializeAxisY();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAxisY(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetAxisY();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MoveInfo moveInfo = (MoveInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, moveInfo.pos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moveStatus(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, moveInfo.moveStatus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_angle(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, moveInfo.angle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_areaId(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, moveInfo.areaId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dirX(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, moveInfo.dirX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dirY(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, moveInfo.dirY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isGround(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, moveInfo.isGround);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_velocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MoveInfo moveInfo = (MoveInfo)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, moveInfo.velocity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timestamp(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, moveInfo.timestamp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dirZ(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, moveInfo.dirZ);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pitch(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, moveInfo.pitch);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_axisX(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, moveInfo.axisX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_axisY(IntPtr L)
	{
		try
		{
			MoveInfo moveInfo = (MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, moveInfo.axisY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((MoveInfo)objectTranslator.FastGetCSObj(L, 1)).pos = (Position)objectTranslator.GetObject(L, 2, typeof(Position));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_moveStatus(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).moveStatus = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_angle(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).angle = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_areaId(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).areaId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dirX(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dirX = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dirY(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dirY = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isGround(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isGround = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_velocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((MoveInfo)objectTranslator.FastGetCSObj(L, 1)).velocity = (Position)objectTranslator.GetObject(L, 2, typeof(Position));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timestamp(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).timestamp = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dirZ(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dirZ = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pitch(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).pitch = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_axisX(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).axisX = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_axisY(IntPtr L)
	{
		try
		{
			((MoveInfo)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).axisY = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
