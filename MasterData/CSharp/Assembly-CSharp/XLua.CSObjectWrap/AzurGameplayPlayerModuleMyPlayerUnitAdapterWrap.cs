using System;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleMyPlayerUnitAdapterWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MyPlayerUnitAdapter);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 0, 0);
		Utils.RegisterFunc(L, -3, "SwitchFormationMainControlIndex", _m_SwitchFormationMainControlIndex);
		Utils.RegisterFunc(L, -3, "ForceLeaveMount", _m_ForceLeaveMount);
		Utils.RegisterFunc(L, -3, "SwitchToKiBoTransformMainControl", _m_SwitchToKiBoTransformMainControl);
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
				MyPlayerUnitAdapter o = new MyPlayerUnitAdapter();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MyPlayerUnitAdapter constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchFormationMainControlIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerUnitAdapter myPlayerUnitAdapter = (MyPlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<ESwitchSource>(L, 6))
			{
				int posIndex = LuaRef.xlua_tointeger(L, 2);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				bool freezeEnterSkill = LuaRef.lua_toboolean(L, 4);
				bool freezeExitSkill = LuaRef.lua_toboolean(L, 5);
				objectTranslator.Get(L, 6, out ESwitchSource v);
				myPlayerUnitAdapter.SwitchFormationMainControlIndex(posIndex, isForce, freezeEnterSkill, freezeExitSkill, v);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int posIndex2 = LuaRef.xlua_tointeger(L, 2);
				bool isForce2 = LuaRef.lua_toboolean(L, 3);
				bool freezeEnterSkill2 = LuaRef.lua_toboolean(L, 4);
				bool freezeExitSkill2 = LuaRef.lua_toboolean(L, 5);
				myPlayerUnitAdapter.SwitchFormationMainControlIndex(posIndex2, isForce2, freezeEnterSkill2, freezeExitSkill2);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int posIndex3 = LuaRef.xlua_tointeger(L, 2);
				bool isForce3 = LuaRef.lua_toboolean(L, 3);
				bool freezeEnterSkill3 = LuaRef.lua_toboolean(L, 4);
				myPlayerUnitAdapter.SwitchFormationMainControlIndex(posIndex3, isForce3, freezeEnterSkill3);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int posIndex4 = LuaRef.xlua_tointeger(L, 2);
				bool isForce4 = LuaRef.lua_toboolean(L, 3);
				myPlayerUnitAdapter.SwitchFormationMainControlIndex(posIndex4, isForce4);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int posIndex5 = LuaRef.xlua_tointeger(L, 2);
				myPlayerUnitAdapter.SwitchFormationMainControlIndex(posIndex5);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MyPlayerUnitAdapter.SwitchFormationMainControlIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceLeaveMount(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerUnitAdapter myPlayerUnitAdapter = (MyPlayerUnitAdapter)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<OnNetMsgCallback>(L, 2))
			{
				OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 2);
				myPlayerUnitAdapter.ForceLeaveMount(callback);
				return 0;
			}
			if (num == 1)
			{
				myPlayerUnitAdapter.ForceLeaveMount();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MyPlayerUnitAdapter.ForceLeaveMount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchToKiBoTransformMainControl(IntPtr L)
	{
		try
		{
			MyPlayerUnitAdapter myPlayerUnitAdapter = (MyPlayerUnitAdapter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong guid = LuaRef.lua_touint64(L, 2);
			int configId = LuaRef.xlua_tointeger(L, 3);
			int level = LuaRef.xlua_tointeger(L, 4);
			myPlayerUnitAdapter.SwitchToKiBoTransformMainControl(guid, configId, level);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
