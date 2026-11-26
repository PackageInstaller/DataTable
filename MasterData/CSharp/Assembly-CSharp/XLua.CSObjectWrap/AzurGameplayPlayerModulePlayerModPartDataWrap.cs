using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModulePlayerModPartDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlayerModPartData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 9, 2, 0);
		Utils.RegisterFunc(L, -3, "GetColorFormulaIds", _m_GetColorFormulaIds);
		Utils.RegisterFunc(L, -3, "SetColorFormulaId", _m_SetColorFormulaId);
		Utils.RegisterFunc(L, -3, "GetColorIds", _m_GetColorIds);
		Utils.RegisterFunc(L, -3, "GetColorIdsToAvatar", _m_GetColorIdsToAvatar);
		Utils.RegisterFunc(L, -3, "RefreshPartData", _m_RefreshPartData);
		Utils.RegisterFunc(L, -3, "SetTypeAndColorFormulaId", _m_SetTypeAndColorFormulaId);
		Utils.RegisterFunc(L, -3, "SetWardrobeId", _m_SetWardrobeId);
		Utils.RegisterFunc(L, -3, "SetColorId", _m_SetColorId);
		Utils.RegisterFunc(L, -3, "Clone", _m_Clone);
		Utils.RegisterFunc(L, -2, "typeValue", _g_get_typeValue);
		Utils.RegisterFunc(L, -2, "id", _g_get_id);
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
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<PartInfo>(L, 2))
			{
				PlayerModPartData o = new PlayerModPartData((PartInfo)objectTranslator.GetObject(L, 2, typeof(PartInfo)));
				objectTranslator.Push(L, o);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 1)
			{
				PlayerModPartData o2 = new PlayerModPartData();
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<TDColorFormula>(L, 2))
			{
				objectTranslator.Get(L, 2, out TDColorFormula v);
				PlayerModPartData o3 = new PlayerModPartData(v);
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerModPartData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetColorFormulaIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IReadOnlyList<uint> colorFormulaIds = ((PlayerModPartData)objectTranslator.FastGetCSObj(L, 1)).GetColorFormulaIds();
			objectTranslator.PushAny(L, colorFormulaIds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetColorFormulaId(IntPtr L)
	{
		try
		{
			PlayerModPartData playerModPartData = (PlayerModPartData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int presetId = LuaRef.xlua_tointeger(L, 2);
				int offset = LuaRef.xlua_tointeger(L, 3);
				playerModPartData.SetColorFormulaId(presetId, offset);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int presetId2 = LuaRef.xlua_tointeger(L, 2);
				playerModPartData.SetColorFormulaId(presetId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerModPartData.SetColorFormulaId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetColorIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IReadOnlyList<int> colorIds = ((PlayerModPartData)objectTranslator.FastGetCSObj(L, 1)).GetColorIds();
			objectTranslator.PushAny(L, colorIds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetColorIdsToAvatar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IReadOnlyList<int> colorIdsToAvatar = ((PlayerModPartData)objectTranslator.FastGetCSObj(L, 1)).GetColorIdsToAvatar();
			objectTranslator.PushAny(L, colorIdsToAvatar);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshPartData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerModPartData playerModPartData = (PlayerModPartData)objectTranslator.FastGetCSObj(L, 1);
			PartInfo data = (PartInfo)objectTranslator.GetObject(L, 2, typeof(PartInfo));
			playerModPartData.RefreshPartData(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTypeAndColorFormulaId(IntPtr L)
	{
		try
		{
			PlayerModPartData playerModPartData = (PlayerModPartData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int type = LuaRef.xlua_tointeger(L, 2);
				int colorFormulaId = LuaRef.xlua_tointeger(L, 3);
				int eyeOffset = LuaRef.xlua_tointeger(L, 4);
				playerModPartData.SetTypeAndColorFormulaId(type, colorFormulaId, eyeOffset);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int type2 = LuaRef.xlua_tointeger(L, 2);
				int colorFormulaId2 = LuaRef.xlua_tointeger(L, 3);
				playerModPartData.SetTypeAndColorFormulaId(type2, colorFormulaId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerModPartData.SetTypeAndColorFormulaId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWardrobeId(IntPtr L)
	{
		try
		{
			PlayerModPartData playerModPartData = (PlayerModPartData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int wardrobeId = LuaRef.xlua_tointeger(L, 2);
			playerModPartData.SetWardrobeId(wardrobeId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetColorId(IntPtr L)
	{
		try
		{
			PlayerModPartData playerModPartData = (PlayerModPartData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int colorId = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			playerModPartData.SetColorId(colorId, index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clone(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerModPartData o = ((PlayerModPartData)objectTranslator.FastGetCSObj(L, 1)).Clone();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_typeValue(IntPtr L)
	{
		try
		{
			PlayerModPartData playerModPartData = (PlayerModPartData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, playerModPartData.typeValue);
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
			PlayerModPartData playerModPartData = (PlayerModPartData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, playerModPartData.id);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
